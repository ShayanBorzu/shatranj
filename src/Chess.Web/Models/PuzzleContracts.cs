namespace Chess.Web.Models;

public sealed record PuzzleDefinition(
    string Id,
    string TierId,
    int Rating,
    string Theme,
    string TitleEn,
    string TitleFa,
    string HintEn,
    string HintFa,
    string Fen,
    string[] SolutionUci);

public sealed record PuzzleSummaryDto(
    string Id,
    string TierId,
    int Rating,
    string Theme,
    string TitleEn,
    string TitleFa);

public sealed record PuzzleTierDto(
    string Id,
    int MinElo,
    int MaxElo,
    string NameEn,
    string NameFa,
    string DescriptionEn,
    string DescriptionFa,
    IReadOnlyList<PuzzleSummaryDto> Puzzles);

public sealed record PuzzleDetailDto(
    string Id,
    string TierId,
    int Rating,
    string Theme,
    string TitleEn,
    string TitleFa,
    string Fen,
    string SideToMove,
    int PlayerMovesTotal,
    IReadOnlyDictionary<string, List<string>> LegalMoves,
    string? DateUtc = null,
    bool IsDaily = false);

public sealed record PuzzleMoveRequest(
    int MoveIndex,
    string From,
    string To,
    string? Promotion = null);

public sealed record PuzzleMoveResponse(
    bool Correct,
    bool Solved,
    int NextMoveIndex,
    string? PlayedFrom,
    string? PlayedTo,
    string? PlayedSan,
    string? ReplyFrom,
    string? ReplyTo,
    string? ReplySan,
    string Fen,
    string SideToMove,
    bool InCheck,
    IReadOnlyDictionary<string, List<string>> LegalMoves,
    string? Error = null);

public sealed record PuzzleHintResponse(
    string Id,
    int MoveIndex,
    string FromSquare,
    string HintEn,
    string HintFa);

public sealed record PuzzleSolutionResponse(
    string Id,
    string FinalFen,
    string SideToMove,
    bool InCheck,
    string? LastFrom,
    string? LastTo,
    IReadOnlyList<string> SanLine);
