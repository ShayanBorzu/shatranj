using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Chess.Web.Models;

namespace Chess.Web.Infrastructure;

/// <summary>
/// Minimal, zero-dependency Redis RESP2 protocol encoder/decoder and pooled command client.
/// Enables horizontal multi-node scaling with Redis (Lua atomic CAS + Pub/Sub) without
/// requiring external NuGet packages.
/// </summary>
public static class RespProtocol
{
    public static byte[] EncodeCommand(params string[] args)
    {
        using var ms = new MemoryStream(128);
        WriteAscii(ms, $"*{args.Length}\r\n");
        foreach (var arg in args)
        {
            var bytes = Encoding.UTF8.GetBytes(arg);
            WriteAscii(ms, $"${bytes.Length}\r\n");
            ms.Write(bytes, 0, bytes.Length);
            ms.Write("\r\n"u8);
        }
        return ms.ToArray();
    }

    public static async Task<object?> ReadValueAsync(Stream stream, CancellationToken ct)
    {
        int prefix = await ReadByteAsync(stream, ct);
        if (prefix == -1) throw new EndOfStreamException("Redis connection closed.");

        switch ((char)prefix)
        {
            case '+':
                return await ReadLineAsync(stream, ct);
            case '-':
                var err = await ReadLineAsync(stream, ct);
                throw new InvalidOperationException($"Redis error: {err}");
            case ':':
                var numStr = await ReadLineAsync(stream, ct);
                return long.Parse(numStr);
            case '$':
                int len = int.Parse(await ReadLineAsync(stream, ct));
                if (len < 0) return null;
                var buf = new byte[len];
                await ReadExactAsync(stream, buf, ct);
                await ReadExactAsync(stream, new byte[2], ct); // trailing \r\n
                return Encoding.UTF8.GetString(buf);
            case '*':
                int count = int.Parse(await ReadLineAsync(stream, ct));
                if (count < 0) return null;
                var arr = new object?[count];
                for (int i = 0; i < count; i++)
                    arr[i] = await ReadValueAsync(stream, ct);
                return arr;
            default:
                throw new InvalidDataException($"Unexpected RESP prefix: {(char)prefix}");
        }
    }

    private static void WriteAscii(Stream s, string text)
    {
        var bytes = Encoding.ASCII.GetBytes(text);
        s.Write(bytes, 0, bytes.Length);
    }

    private static async Task<int> ReadByteAsync(Stream stream, CancellationToken ct)
    {
        var single = new byte[1];
        int n = await stream.ReadAsync(single, ct);
        return n == 0 ? -1 : single[0];
    }

    private static async Task<string> ReadLineAsync(Stream stream, CancellationToken ct)
    {
        var bytes = new List<byte>(64);
        while (true)
        {
            int b = await ReadByteAsync(stream, ct);
            if (b == -1) throw new EndOfStreamException("Unexpected EOF reading RESP line.");
            if (b == '\r')
            {
                int next = await ReadByteAsync(stream, ct);
                if (next != '\n') throw new InvalidDataException("Expected LF after CR in RESP.");
                break;
            }
            bytes.Add((byte)b);
        }
        return Encoding.UTF8.GetString(bytes.ToArray());
    }

    private static async Task ReadExactAsync(Stream stream, byte[] buffer, CancellationToken ct)
    {
        int offset = 0;
        while (offset < buffer.Length)
        {
            int n = await stream.ReadAsync(buffer.AsMemory(offset), ct);
            if (n == 0) throw new EndOfStreamException("Unexpected EOF reading RESP bulk payload.");
            offset += n;
        }
    }
}

public sealed class RedisClient : IDisposable
{
    private readonly string _host;
    private readonly int _port;
    private readonly string? _password;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private TcpClient? _tcp;
    private BufferedStream? _stream;

    public RedisClient(string host, int port = 6379, string? password = null)
    {
        _host = host;
        _port = port;
        _password = password;
    }

    public async Task<object?> ExecuteAsync(CancellationToken ct, params string[] args)
    {
        await _gate.WaitAsync(ct);
        try
        {
            await EnsureConnectedAsync(ct);
            try
            {
                var payload = RespProtocol.EncodeCommand(args);
                await _stream!.WriteAsync(payload, ct);
                await _stream.FlushAsync(ct);
                return await RespProtocol.ReadValueAsync(_stream, ct);
            }
            catch
            {
                ResetConnection();
                throw;
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<(TcpClient tcp, BufferedStream stream)> OpenDedicatedConnectionAsync(CancellationToken ct)
    {
        var tcp = new TcpClient { NoDelay = true };
        await tcp.ConnectAsync(_host, _port, ct);
        var stream = new BufferedStream(tcp.GetStream(), 8192);
        if (!string.IsNullOrEmpty(_password))
        {
            var auth = RespProtocol.EncodeCommand("AUTH", _password);
            await stream.WriteAsync(auth, ct);
            await stream.FlushAsync(ct);
            await RespProtocol.ReadValueAsync(stream, ct);
        }
        return (tcp, stream);
    }

    private async Task EnsureConnectedAsync(CancellationToken ct)
    {
        if (_tcp is { Connected: true } && _stream is not null)
            return;

        ResetConnection();
        (_tcp, _stream) = await OpenDedicatedConnectionAsync(ct);
    }

    private void ResetConnection()
    {
        try { _stream?.Dispose(); } catch { }
        try { _tcp?.Dispose(); } catch { }
        _stream = null;
        _tcp = null;
    }

    public void Dispose()
    {
        ResetConnection();
        _gate.Dispose();
    }
}

public sealed class RedisGameStore(RedisClient redis) : IGameStore
{
    private const string GameTtlSeconds = "86400"; // 24 hours
    private const string PublicIndexKey = "chess:games:public";

    private const string CreateLua = """
        if redis.call('EXISTS', KEYS[1]) == 1 then return 0 end
        redis.call('SET', KEYS[1], ARGV[1], 'EX', ARGV[3])
        redis.call('SET', KEYS[2], ARGV[2], 'EX', ARGV[3])
        if ARGV[4] == '1' then
            redis.call('ZADD', KEYS[3], ARGV[5], ARGV[6])
        end
        return 1
        """;

    private const string UpdateCasLua = """
        local cur = redis.call('GET', KEYS[1])
        if cur ~= ARGV[1] then return 0 end
        redis.call('SET', KEYS[1], ARGV[2], 'EX', ARGV[4])
        redis.call('SET', KEYS[2], ARGV[3], 'EX', ARGV[4])
        if ARGV[5] == '1' then
            redis.call('ZADD', KEYS[3], ARGV[6], ARGV[7])
        end
        return 1
        """;

    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public string ProviderName => "Redis";

    public async Task<GameRecord?> GetAsync(string gameId, CancellationToken ct = default)
    {
        var raw = await redis.ExecuteAsync(ct, "GET", DataKey(gameId)) as string;
        return string.IsNullOrEmpty(raw) ? null : JsonSerializer.Deserialize<GameRecord>(raw, JsonOpts);
    }

    public async Task<bool> TryCreateAsync(GameRecord game, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(game, JsonOpts);
        var score = game.UpdatedUtc.ToUnixTimeMilliseconds().ToString();
        var res = await redis.ExecuteAsync(
            ct,
            "EVAL", CreateLua, "3",
            VersionKey(game.Id), DataKey(game.Id), PublicIndexKey,
            game.Version.ToString(), json, GameTtlSeconds,
            game.IsPublic ? "1" : "0", score, game.Id);

        return res is long l && l == 1;
    }

    public async Task<bool> TryUpdateAsync(GameRecord updated, long expectedVersion, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(updated, JsonOpts);
        var score = updated.UpdatedUtc.ToUnixTimeMilliseconds().ToString();
        var res = await redis.ExecuteAsync(
            ct,
            "EVAL", UpdateCasLua, "3",
            VersionKey(updated.Id), DataKey(updated.Id), PublicIndexKey,
            expectedVersion.ToString(), updated.Version.ToString(), json, GameTtlSeconds,
            updated.IsPublic ? "1" : "0", score, updated.Id);

        return res is long l && l == 1;
    }

    public async Task<IReadOnlyList<GameSummaryDto>> ListPublicAsync(int limit = 25, CancellationToken ct = default)
    {
        int capped = Math.Clamp(limit, 1, 100);
        var idsObj = await redis.ExecuteAsync(ct, "ZREVRANGE", PublicIndexKey, "0", (capped - 1).ToString()) as object?[];
        if (idsObj is null || idsObj.Length == 0)
            return [];

        var result = new List<GameSummaryDto>(idsObj.Length);
        foreach (var item in idsObj)
        {
            if (item is not string id) continue;
            var g = await GetAsync(id, ct);
            if (g is null) continue;
            result.Add(new GameSummaryDto(
                g.Id,
                g.WhiteName ?? "Open seat",
                g.BlackName ?? (g.IsBotGame ? $"Bot (Lvl {g.BotDifficulty})" : "Open seat"),
                g.IsWaitingForOpponent,
                g.IsBotGame,
                $"{g.InitialTimeSeconds / 60}+{g.IncrementSeconds}",
                g.Moves.Count,
                g.Outcome.ToString(),
                g.UpdatedUtc));
        }
        return result;
    }

    private static string VersionKey(string id) => $"chess:game:{id.ToLowerInvariant()}:ver";
    private static string DataKey(string id) => $"chess:game:{id.ToLowerInvariant()}:data";
}

/// <summary>
/// Single multiplexed PSUBSCRIBE connection fans out events across all local WebSocket clients.
/// </summary>
public sealed class RedisGameEventBus : IGameEventBus, IDisposable
{
    private const string ChannelPrefix = "chess:events:";
    private readonly RedisClient _redis;
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<Guid, Func<string, Task>>> _subs =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _listenerTask;

    public string ProviderName => "Redis";

    public RedisGameEventBus(RedisClient redis)
    {
        _redis = redis;
        _listenerTask = Task.Run(() => RunSubscriberLoopAsync(_cts.Token));
    }

    public async Task PublishAsync(string gameId, string payloadJson, CancellationToken ct = default)
    {
        await _redis.ExecuteAsync(ct, "PUBLISH", ChannelPrefix + gameId.ToLowerInvariant(), payloadJson);
    }

    public IDisposable Subscribe(string gameId, Func<string, Task> handler)
    {
        var id = Guid.NewGuid();
        var map = _subs.GetOrAdd(gameId, _ => new ConcurrentDictionary<Guid, Func<string, Task>>());
        map[id] = handler;

        return new Unsubscriber(() =>
        {
            if (_subs.TryGetValue(gameId, out var existing))
            {
                existing.TryRemove(id, out _);
                if (existing.IsEmpty) _subs.TryRemove(gameId, out _);
            }
        });
    }

    private async Task RunSubscriberLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var (tcp, stream) = await _redis.OpenDedicatedConnectionAsync(ct);
                using (tcp)
                using (stream)
                {
                    var cmd = RespProtocol.EncodeCommand("PSUBSCRIBE", ChannelPrefix + "*");
                    await stream.WriteAsync(cmd, ct);
                    await stream.FlushAsync(ct);

                    while (!ct.IsCancellationRequested)
                    {
                        var msg = await RespProtocol.ReadValueAsync(stream, ct) as object?[];
                        if (msg is { Length: 4 } && msg[0] as string == "pmessage")
                        {
                            var channel = msg[2] as string;
                            var payload = msg[3] as string;
                            if (channel is not null && payload is not null &&
                                channel.StartsWith(ChannelPrefix, StringComparison.OrdinalIgnoreCase))
                            {
                                var gameId = channel[ChannelPrefix.Length..];
                                DispatchLocal(gameId, payload);
                            }
                        }
                    }
                }
            }
            catch when (!ct.IsCancellationRequested)
            {
                await Task.Delay(1000, ct);
            }
        }
    }

    private void DispatchLocal(string gameId, string payload)
    {
        if (!_subs.TryGetValue(gameId, out var handlers)) return;
        foreach (var handler in handlers.Values)
        {
            _ = Task.Run(async () =>
            {
                try { await handler(payload); }
                catch { /* Isolated per client */ }
            });
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        try { _listenerTask.Wait(TimeSpan.FromSeconds(1)); } catch { }
        _cts.Dispose();
    }

    private sealed class Unsubscriber(Action dispose) : IDisposable
    {
        private int _disposed;
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0) dispose();
        }
    }
}

public sealed class RedisMatchmakingStore(RedisClient redis) : IMatchmakingStore
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public async Task<MatchTicket?> TryPopWaitingAsync(string bucketKey, CancellationToken ct = default)
    {
        var expiry = DateTimeOffset.UtcNow.AddMinutes(-5);
        while (true)
        {
            var raw = await redis.ExecuteAsync(ct, "RPOP", $"chess:mm:q:{bucketKey}") as string;
            if (string.IsNullOrEmpty(raw)) return null;
            var ticket = JsonSerializer.Deserialize<MatchTicket>(raw, JsonOpts);
            if (ticket is not null && ticket.EnqueuedUtc >= expiry)
                return ticket;
        }
    }

    public async Task PushWaitingAsync(string bucketKey, MatchTicket ticket, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(ticket, JsonOpts);
        await redis.ExecuteAsync(ct, "LPUSH", $"chess:mm:q:{bucketKey}", json);
    }

    public async Task SaveTicketResultAsync(string ticketId, MatchResult result, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(result, JsonOpts);
        await redis.ExecuteAsync(ct, "SET", $"chess:mm:t:{ticketId}", json, "EX", "300");
    }

    public async Task<MatchResult?> GetTicketResultAsync(string ticketId, CancellationToken ct = default)
    {
        var raw = await redis.ExecuteAsync(ct, "GET", $"chess:mm:t:{ticketId}") as string;
        return string.IsNullOrEmpty(raw) ? null : JsonSerializer.Deserialize<MatchResult>(raw, JsonOpts);
    }
}
