using Chess.Engine;

namespace Chess.Web.Models;

public sealed record MoveEntry(
    string From,
    string To,
    string? Promotion,
    string San,
    string Fen,
    DateTimeOffset PlayedAtUtc);

public sealed record GameRecord
{
    public required string Id { get; init; }
    public long Version { get; init; } = 1;
    public bool IsPublic { get; init; } = true;
    public string Fen { get; init; } = ChessBoard.InitialFen;
    public PieceColor SideToMove { get; init; } = PieceColor.White;
    public GameOutcome Outcome { get; init; } = GameOutcome.Ongoing;
    public bool InCheck { get; init; }

    public string? WhiteName { get; init; }
    public string? BlackName { get; init; }
    public string? WhiteUserId { get; init; }
    public string? BlackUserId { get; init; }
    public string? WhiteToken { get; init; }
    public string? BlackToken { get; init; }
    public bool EloApplied { get; init; }
    public int? WhiteEloDelta { get; init; }
    public int? BlackEloDelta { get; init; }

    public bool IsBotGame { get; init; }
    public PieceColor BotColor { get; init; } = PieceColor.Black;
    public int BotDifficulty { get; init; } = 2;

    public int InitialTimeSeconds { get; init; } = 300;
    public int IncrementSeconds { get; init; } = 2;
    public long WhiteTimeMs { get; init; } = 300_000;
    public long BlackTimeMs { get; init; } = 300_000;
    public DateTimeOffset? LastClockUpdateUtc { get; init; }

    public string? DrawOfferBy { get; init; }
    public string? LastMoveFrom { get; init; }
    public string? LastMoveTo { get; init; }

    public List<MoveEntry> Moves { get; init; } = [];
    public Dictionary<string, int> PositionCounts { get; init; } = [];

    public DateTimeOffset CreatedUtc { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedUtc { get; init; } = DateTimeOffset.UtcNow;

    public bool IsWaitingForOpponent =>
        !IsBotGame && (string.IsNullOrEmpty(WhiteToken) || string.IsNullOrEmpty(BlackToken));
}

public sealed record GameSummaryDto(
    string Id,
    string WhiteName,
    string BlackName,
    bool IsWaitingForOpponent,
    bool IsBotGame,
    string TimeControl,
    int MoveCount,
    string Outcome,
    DateTimeOffset UpdatedUtc);

public sealed record GameSnapshotDto(
    string Id,
    long Version,
    string Fen,
    string SideToMove,
    string Outcome,
    string OutcomeDescription,
    string? Winner,
    bool IsFinished,
    bool InCheck,
    bool IsWaitingForOpponent,
    bool IsBotGame,
    int BotDifficulty,
    string WhiteName,
    string BlackName,
    int? WhiteEloDelta,
    int? BlackEloDelta,
    string YourColor,
    int InitialTimeSeconds,
    int IncrementSeconds,
    long WhiteTimeMs,
    long BlackTimeMs,
    bool ClockRunning,
    string? DrawOfferBy,
    string? LastMoveFrom,
    string? LastMoveTo,
    IReadOnlyList<MoveEntry> Moves,
    IReadOnlyDictionary<string, List<string>> LegalMoves,
    string NodeId);

public sealed record CreateGameRequest(
    string? PlayerName,
    string? PreferredColor, // "white", "black", "random"
    int TimeSeconds = 300,
    int IncrementSeconds = 2,
    bool IsPublic = true,
    bool VsBot = false,
    int BotDifficulty = 2);

public sealed record CreateOrJoinResponse(
    string GameId,
    string PlayerToken,
    string Color,
    GameSnapshotDto Snapshot);

public sealed record JoinGameRequest(string? PlayerName);

public sealed record SubmitMoveRequest(string From, string To, string? Promotion = null);

public sealed record MatchmakingJoinRequest(
    string? PlayerName,
    int TimeSeconds = 300,
    int IncrementSeconds = 2);

public sealed record MatchTicket(
    string TicketId,
    string PlayerName,
    string PlayerToken,
    int TimeSeconds,
    int IncrementSeconds,
    DateTimeOffset EnqueuedUtc);

public sealed record MatchResult(
    string Status, // "waiting" or "matched"
    string TicketId,
    string? GameId = null,
    string? PlayerToken = null,
    string? Color = null);

public sealed record ApiError(string Error);
