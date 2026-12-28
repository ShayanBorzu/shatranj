using System.Collections.Concurrent;
using Chess.Web.Models;

namespace Chess.Web.Infrastructure;

/// <summary>
/// Thread-safe, zero-dependency in-memory store with optimistic concurrency and automatic
/// capacity eviction so a single node stays fast and bounded in RAM.
/// </summary>
public sealed class InMemoryGameStore : IGameStore
{
    private const int MaxStoredGames = 10_000;
    private readonly ConcurrentDictionary<string, GameRecord> _games = new(StringComparer.OrdinalIgnoreCase);

    public string ProviderName => "InMemory";

    public Task<GameRecord?> GetAsync(string gameId, CancellationToken ct = default)
    {
        _games.TryGetValue(gameId, out var record);
        return Task.FromResult(record);
    }

    public Task<bool> TryCreateAsync(GameRecord game, CancellationToken ct = default)
    {
        if (_games.Count >= MaxStoredGames)
            EvictOldestFinished();

        return Task.FromResult(_games.TryAdd(game.Id, game));
    }

    public Task<bool> TryUpdateAsync(GameRecord updated, long expectedVersion, CancellationToken ct = default)
    {
        while (true)
        {
            if (!_games.TryGetValue(updated.Id, out var current))
                return Task.FromResult(false);

            if (current.Version != expectedVersion)
                return Task.FromResult(false);

            if (_games.TryUpdate(updated.Id, updated, current))
                return Task.FromResult(true);
        }
    }

    public Task<IReadOnlyList<GameSummaryDto>> ListPublicAsync(int limit = 25, CancellationToken ct = default)
    {
        var list = _games.Values
            .Where(g => g.IsPublic)
            .OrderByDescending(g => g.IsWaitingForOpponent)
            .ThenByDescending(g => g.UpdatedUtc)
            .Take(Math.Clamp(limit, 1, 100))
            .Select(g => new GameSummaryDto(
                g.Id,
                g.WhiteName ?? "Open seat",
                g.BlackName ?? (g.IsBotGame ? $"Bot (Lvl {g.BotDifficulty})" : "Open seat"),
                g.IsWaitingForOpponent,
                g.IsBotGame,
                $"{g.InitialTimeSeconds / 60}+{g.IncrementSeconds}",
                g.Moves.Count,
                g.Outcome.ToString(),
                g.UpdatedUtc))
            .ToList();

        return Task.FromResult<IReadOnlyList<GameSummaryDto>>(list);
    }

    private void EvictOldestFinished()
    {
        var finishedCutoff = DateTimeOffset.UtcNow.AddHours(-2);
        var staleCutoff = DateTimeOffset.UtcNow.AddHours(-24);
        foreach (var kv in _games)
        {
            var g = kv.Value;
            if ((g.Outcome != Chess.Engine.GameOutcome.Ongoing && g.UpdatedUtc < finishedCutoff) || g.UpdatedUtc < staleCutoff)
                _games.TryRemove(kv.Key, out _);
        }
    }
}

public sealed class InMemoryGameEventBus : IGameEventBus
{
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<Guid, Func<string, Task>>> _subs =
        new(StringComparer.OrdinalIgnoreCase);

    public string ProviderName => "InMemory";

    public async Task PublishAsync(string gameId, string payloadJson, CancellationToken ct = default)
    {
        if (!_subs.TryGetValue(gameId, out var handlers) || handlers.IsEmpty)
            return;

        var tasks = new List<Task>(handlers.Count);
        foreach (var handler in handlers.Values)
        {
            tasks.Add(SafeInvoke(handler, payloadJson));
        }
        await Task.WhenAll(tasks);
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
                if (existing.IsEmpty)
                    _subs.TryRemove(gameId, out _);
            }
        });
    }

    private static async Task SafeInvoke(Func<string, Task> handler, string payload)
    {
        try { await handler(payload); }
        catch { /* Isolated per subscriber */ }
    }

    private sealed class Unsubscriber(Action dispose) : IDisposable
    {
        private int _disposed;
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
                dispose();
        }
    }
}

public sealed class InMemoryMatchmakingStore : IMatchmakingStore
{
    private readonly ConcurrentDictionary<string, ConcurrentQueue<MatchTicket>> _queues = new();
    private readonly ConcurrentDictionary<string, MatchResult> _results = new();

    public Task<MatchTicket?> TryPopWaitingAsync(string bucketKey, CancellationToken ct = default)
    {
        if (!_queues.TryGetValue(bucketKey, out var queue))
            return Task.FromResult<MatchTicket?>(null);

        var expiry = DateTimeOffset.UtcNow.AddMinutes(-5);
        while (queue.TryDequeue(out var ticket))
        {
            if (ticket.EnqueuedUtc >= expiry)
                return Task.FromResult<MatchTicket?>(ticket);
        }

        return Task.FromResult<MatchTicket?>(null);
    }

    public Task PushWaitingAsync(string bucketKey, MatchTicket ticket, CancellationToken ct = default)
    {
        var queue = _queues.GetOrAdd(bucketKey, _ => new ConcurrentQueue<MatchTicket>());
        queue.Enqueue(ticket);
        return Task.CompletedTask;
    }

    public Task SaveTicketResultAsync(string ticketId, MatchResult result, CancellationToken ct = default)
    {
        _results[ticketId] = result;
        return Task.CompletedTask;
    }

    public Task<MatchResult?> GetTicketResultAsync(string ticketId, CancellationToken ct = default)
    {
        _results.TryGetValue(ticketId, out var result);
        return Task.FromResult(result);
    }
}
