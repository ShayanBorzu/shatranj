using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Chess.Web.Infrastructure;
using Chess.Web.Models;

namespace Chess.Web.Services;

/// <summary>
/// Manages local WebSocket connections on this web node and bridges them to IGameEventBus
/// so updates broadcast seamlessly across all horizontally scaled nodes.
/// </summary>
public sealed class WebSocketHub(IGameEventBus eventBus, GameService gameService)
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);
    private int _activeConnections;

    public int ActiveConnections => Volatile.Read(ref _activeConnections);

    public async Task HandleConnectionAsync(
        HttpContext context,
        string gameId,
        string? playerToken)
    {
        var initial = await gameService.GetSnapshotAsync(gameId, playerToken, context.RequestAborted);
        if (initial is null)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        using var ws = await context.WebSockets.AcceptWebSocketAsync();
        Interlocked.Increment(ref _activeConnections);

        var sendLock = new SemaphoreSlim(1, 1);

        async Task SendTextAsync(string json)
        {
            if (ws.State != WebSocketState.Open) return;
            await sendLock.WaitAsync(context.RequestAborted);
            try
            {
                if (ws.State != WebSocketState.Open) return;
                var bytes = Encoding.UTF8.GetBytes(json);
                await ws.SendAsync(bytes, WebSocketMessageType.Text, true, context.RequestAborted);
            }
            catch { /* Client disconnected */ }
            finally
            {
                sendLock.Release();
            }
        }

        var subscription = eventBus.Subscribe(gameId, SendTextAsync);

        try
        {
            // Send immediate state snapshot tailored to this client's seat
            var hello = JsonSerializer.Serialize(new { type = "state", game = initial }, JsonOpts);
            await SendTextAsync(hello);

            var buffer = new byte[4096];
            while (ws.State == WebSocketState.Open && !context.RequestAborted.IsCancellationRequested)
            {
                var result = await ws.ReceiveAsync(buffer, context.RequestAborted);
                if (result.MessageType == WebSocketMessageType.Close)
                    break;

                if (result.MessageType != WebSocketMessageType.Text)
                    continue;

                if (!result.EndOfMessage)
                {
                    // Drain remaining fragments of oversized message so the next receive starts cleanly
                    while (!result.EndOfMessage && ws.State == WebSocketState.Open)
                    {
                        result = await ws.ReceiveAsync(buffer, context.RequestAborted);
                        if (result.MessageType == WebSocketMessageType.Close) break;
                    }
                    await SendTextAsync("""{"type":"error","error":"Message too large."}""");
                    continue;
                }

                var text = Encoding.UTF8.GetString(buffer, 0, result.Count);
                await HandleClientMessageAsync(gameId, playerToken, text, SendTextAsync, context.RequestAborted);
            }
        }
        catch (OperationCanceledException) { }
        catch (WebSocketException) { }
        finally
        {
            // Unsubscribe before disposing sendLock to avoid concurrent WaitAsync on a disposed semaphore
            subscription.Dispose();
            Interlocked.Decrement(ref _activeConnections);
            sendLock.Dispose();
            if (ws.State is WebSocketState.Open or WebSocketState.CloseReceived)
            {
                try
                {
                    await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", CancellationToken.None);
                }
                catch { }
            }
        }
    }

    private async Task HandleClientMessageAsync(
        string gameId,
        string? playerToken,
        string rawJson,
        Func<string, Task> sendAsync,
        CancellationToken ct)
    {
        try
        {
            using var doc = JsonDocument.Parse(rawJson);
            var root = doc.RootElement;
            if (!root.TryGetProperty("type", out var typeProp)) return;
            var type = typeProp.GetString();

            switch (type)
            {
                case "ping":
                    await sendAsync("""{"type":"pong"}""");
                    break;
                case "move":
                {
                    string from = root.GetProperty("from").GetString() ?? "";
                    string to = root.GetProperty("to").GetString() ?? "";
                    string? promo = root.TryGetProperty("promotion", out var p) ? p.GetString() : null;
                    var (_, error) = await gameService.MakeMoveAsync(gameId, playerToken, new SubmitMoveRequest(from, to, promo), ct);
                    if (error is not null)
                    {
                        await sendAsync(JsonSerializer.Serialize(new { type = "error", error }, JsonOpts));
                    }
                    break;
                }
                case "flag":
                    await gameService.ClaimTimeoutAsync(gameId, playerToken, ct);
                    break;
            }
        }
        catch
        {
            await sendAsync("""{"type":"error","error":"Malformed WebSocket message."}""");
        }
    }
}
