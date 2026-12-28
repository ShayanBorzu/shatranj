using Chess.Web.Models;

namespace Chess.Web.Infrastructure;

/// <summary>
/// Stateless persistence abstraction with optimistic concurrency (Compare-And-Swap on Version).
/// Swap InMemoryGameStore for RedisGameStore (or PostgreSQL) to scale horizontally across N nodes.
/// </summary>
public interface IGameStore
{
    string ProviderName { get; }
    Task<GameRecord?> GetAsync(string gameId, CancellationToken ct = default);
    Task<bool> TryCreateAsync(GameRecord game, CancellationToken ct = default);
    Task<bool> TryUpdateAsync(GameRecord updated, long expectedVersion, CancellationToken ct = default);
    Task<IReadOnlyList<GameSummaryDto>> ListPublicAsync(int limit = 25, CancellationToken ct = default);
}

/// <summary>
/// Cross-node pub/sub event bus so WebSocket clients connected to any web node receive
/// live moves regardless of which node processed the HTTP/WS move request.
/// </summary>
public interface IGameEventBus
{
    string ProviderName { get; }
    Task PublishAsync(string gameId, string payloadJson, CancellationToken ct = default);
    IDisposable Subscribe(string gameId, Func<string, Task> handler);
}

/// <summary>
/// Shared matchmaking queue abstraction for pairing players across any cluster node.
/// </summary>
public interface IMatchmakingStore
{
    Task<MatchTicket?> TryPopWaitingAsync(string bucketKey, CancellationToken ct = default);
    Task PushWaitingAsync(string bucketKey, MatchTicket ticket, CancellationToken ct = default);
    Task SaveTicketResultAsync(string ticketId, MatchResult result, CancellationToken ct = default);
    Task<MatchResult?> GetTicketResultAsync(string ticketId, CancellationToken ct = default);
}
