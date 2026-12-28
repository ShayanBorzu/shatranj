using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Chess.Engine;
using Chess.Web.Models;

namespace Chess.Web.Services;

/// <summary>
/// Stateless puzzle catalog & verifier powering the Daily Puzzle and the 0 Elo → GM Roadmap.
/// Loads 240+ engine-verified puzzles embedded in Data/puzzles.json (zero DB or external deps).
/// </summary>
public sealed class PuzzleService
{
    private readonly Dictionary<string, PuzzleDefinition> _byId;

    public static readonly IReadOnlyList<(string Id, int MinElo, int MaxElo, string NameEn, string NameFa, string DescEn, string DescFa)> TierMeta =
    [
        ("beginner",     0,    800,  "Beginner",     "مبتدی",          "Mate in 1 & simple promotions",     "مات در ۱ حرکت و ترفیع‌های ساده"),
        ("novice",       800,  1200, "Novice",       "تازه‌کار",       "Forks, skewers & mating patterns",  "چنگال، سیخ و الگوهای مات"),
        ("intermediate", 1200, 1600, "Intermediate", "متوسط",          "Forcing Mate in 2 patterns",        "الگوهای مات اجباری در ۲ حرکت"),
        ("club",         1600, 2000, "Club Player",  "بازیکن باشگاهی", "Sacrifices, checks & deflections",  "قربانی، کیش دوبل و انحراف"),
        ("master",       2000, 2400, "Master",       "استاد",          "Attacking nets & classic tactics",  "شبکه‌های مات و تاکتیک‌های کلاسیک"),
        ("grandmaster",  2400, 2800, "Grandmaster",  "استادبزرگ",      "Deep forcing Mate in 3 lines",      "دنباله‌های عمیق مات در ۳ حرکت")
    ];

    public static readonly IReadOnlyList<PuzzleDefinition> AllPuzzles = LoadEmbeddedPuzzles();

    private static IReadOnlyList<PuzzleDefinition> LoadEmbeddedPuzzles()
    {
        var asm = Assembly.GetExecutingAssembly();
        var resourceName = asm.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith("puzzles.json", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("Embedded resource Data/puzzles.json not found.");

        using var stream = asm.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Could not open resource stream '{resourceName}'.");

        var list = JsonSerializer.Deserialize<List<PuzzleDefinition>>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        if (list is null || list.Count == 0)
            throw new InvalidOperationException("Embedded puzzles.json is empty.");

        return list;
    }

    public PuzzleService()
    {
        _byId = AllPuzzles.ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<PuzzleTierDto> GetRoadmap()
    {
        var result = new List<PuzzleTierDto>(TierMeta.Count);
        foreach (var tier in TierMeta)
        {
            var puzzles = AllPuzzles
                .Where(p => p.TierId == tier.Id)
                .OrderBy(p => p.Rating)
                .Select(p => new PuzzleSummaryDto(p.Id, p.TierId, p.Rating, p.Theme, p.TitleEn, p.TitleFa))
                .ToList();

            result.Add(new PuzzleTierDto(
                tier.Id,
                tier.MinElo,
                tier.MaxElo,
                tier.NameEn,
                tier.NameFa,
                tier.DescEn,
                tier.DescFa,
                puzzles));
        }
        return result;
    }

    public PuzzleDetailDto GetDailyPuzzle(DateOnly? dateUtc = null)
    {
        var date = dateUtc ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var dateStr = date.ToString("yyyy-MM-dd");
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"scalechess-daily:{dateStr}"));
        int idx = BitConverter.ToInt32(hash, 0) & int.MaxValue;
        var puzzle = AllPuzzles[idx % AllPuzzles.Count];
        return BuildDetail(puzzle, dateStr, isDaily: true);
    }

    public PuzzleDetailDto? GetPuzzle(string id)
    {
        if (!_byId.TryGetValue(id, out var puzzle)) return null;
        return BuildDetail(puzzle);
    }

    public PuzzleHintResponse? GetHint(string id, int moveIndex)
    {
        if (!_byId.TryGetValue(id, out var puzzle)) return null;
        if (moveIndex < 0 || moveIndex >= puzzle.SolutionUci.Length)
            return null;

        string expected = puzzle.SolutionUci[moveIndex];
        return new PuzzleHintResponse(
            puzzle.Id,
            moveIndex,
            expected[..2],
            puzzle.HintEn,
            puzzle.HintFa);
    }

    public PuzzleSolutionResponse? RevealSolution(string id)
    {
        if (!_byId.TryGetValue(id, out var puzzle)) return null;

        var board = ChessBoard.FromFen(puzzle.Fen);
        var sanLine = new List<string>(puzzle.SolutionUci.Length);
        string? lastFrom = null;
        string? lastTo = null;

        foreach (var uci in puzzle.SolutionUci)
        {
            var res = ApplyUci(board, uci);
            if (!res.Success) break;
            sanLine.Add(res.San);
            lastFrom = Square.ToAlgebraic(res.AppliedMove.From);
            lastTo = Square.ToAlgebraic(res.AppliedMove.To);
        }

        return new PuzzleSolutionResponse(
            puzzle.Id,
            board.ToFen(),
            board.SideToMove.ToLowerName(),
            board.IsKingInCheck(board.SideToMove),
            lastFrom,
            lastTo,
            sanLine);
    }

    public PuzzleMoveResponse? ValidateStep(string id, PuzzleMoveRequest req)
    {
        if (!_byId.TryGetValue(id, out var puzzle)) return null;

        var board = ChessBoard.FromFen(puzzle.Fen);
        int safeIdx = Math.Clamp(req.MoveIndex, 0, puzzle.SolutionUci.Length);
        for (int i = 0; i < safeIdx; i++)
        {
            ApplyUci(board, puzzle.SolutionUci[i]);
        }

        if (safeIdx >= puzzle.SolutionUci.Length)
        {
            return new PuzzleMoveResponse(
                true, true, safeIdx, null, null, null, null, null, null,
                board.ToFen(), board.SideToMove.ToLowerName(), board.IsKingInCheck(board.SideToMove),
                BuildLegalMovesMap(board));
        }

        string promoSuffix = req.Promotion?.Trim().ToLowerInvariant() switch
        {
            "queen" or "q" => "q",
            "rook" or "r" => "r",
            "bishop" or "b" => "b",
            "knight" or "n" => "n",
            _ => ""
        };
        string attemptedUci = $"{req.From.Trim().ToLowerInvariant()}{req.To.Trim().ToLowerInvariant()}{promoSuffix}";
        string expectedUci = puzzle.SolutionUci[safeIdx].ToLowerInvariant();

        var checkBoard = board.Clone();
        var userResult = checkBoard.TryMakeMove(req.From, req.To, req.Promotion);
        if (!userResult.Success)
        {
            return new PuzzleMoveResponse(
                false, false, safeIdx, null, null, null, null, null, null,
                board.ToFen(), board.SideToMove.ToLowerName(), board.IsKingInCheck(board.SideToMove),
                BuildLegalMovesMap(board), "Illegal move.");
        }

        bool isExactMatch = attemptedUci == expectedUci
            || (expectedUci.Length == 5 && attemptedUci == expectedUci && userResult.AppliedMove.ToUci() == expectedUci);
        bool isImmediateMate = userResult.Outcome is GameOutcome.WhiteWinsByCheckmate or GameOutcome.BlackWinsByCheckmate;

        if (!isExactMatch && !isImmediateMate)
        {
            return new PuzzleMoveResponse(
                false, false, safeIdx, null, null, null, null, null, null,
                board.ToFen(), board.SideToMove.ToLowerName(), board.IsKingInCheck(board.SideToMove),
                BuildLegalMovesMap(board), "Not the best move. Try again!");
        }

        board = checkBoard;
        int nextIdx = safeIdx + 1;
        string playedFrom = Square.ToAlgebraic(userResult.AppliedMove.From);
        string playedTo = Square.ToAlgebraic(userResult.AppliedMove.To);

        if (isImmediateMate || nextIdx >= puzzle.SolutionUci.Length)
        {
            return new PuzzleMoveResponse(
                true, true, nextIdx,
                playedFrom, playedTo, userResult.San,
                null, null, null,
                board.ToFen(), board.SideToMove.ToLowerName(), board.IsKingInCheck(board.SideToMove),
                new Dictionary<string, List<string>>());
        }

        var replyUci = puzzle.SolutionUci[nextIdx];
        var replyResult = ApplyUci(board, replyUci);
        nextIdx++;

        bool solvedAfterReply = nextIdx >= puzzle.SolutionUci.Length;
        return new PuzzleMoveResponse(
            true, solvedAfterReply, nextIdx,
            playedFrom, playedTo, userResult.San,
            Square.ToAlgebraic(replyResult.AppliedMove.From),
            Square.ToAlgebraic(replyResult.AppliedMove.To),
            replyResult.San,
            board.ToFen(),
            board.SideToMove.ToLowerName(),
            board.IsKingInCheck(board.SideToMove),
            solvedAfterReply ? new Dictionary<string, List<string>>() : BuildLegalMovesMap(board));
    }

    private static MoveResult ApplyUci(ChessBoard board, string uci)
    {
        string from = uci[..2];
        string to = uci.Substring(2, 2);
        string? promo = uci.Length > 4 ? uci[4..5] : null;
        return board.TryMakeMove(from, to, promo);
    }

    private static PuzzleDetailDto BuildDetail(PuzzleDefinition puzzle, string? dateUtc = null, bool isDaily = false)
    {
        var board = ChessBoard.FromFen(puzzle.Fen);
        int playerMoves = (puzzle.SolutionUci.Length + 1) / 2;
        return new PuzzleDetailDto(
            puzzle.Id,
            puzzle.TierId,
            puzzle.Rating,
            puzzle.Theme,
            puzzle.TitleEn,
            puzzle.TitleFa,
            puzzle.Fen,
            board.SideToMove.ToLowerName(),
            playerMoves,
            BuildLegalMovesMap(board),
            dateUtc,
            isDaily);
    }

    private static Dictionary<string, List<string>> BuildLegalMovesMap(ChessBoard board)
    {
        var legalMap = new Dictionary<string, List<string>>();
        foreach (var move in board.GenerateLegalMoves())
        {
            string from = Square.ToAlgebraic(move.From);
            string to = Square.ToAlgebraic(move.To);
            if (!legalMap.TryGetValue(from, out var list))
            {
                list = [];
                legalMap[from] = list;
            }
            if (!list.Contains(to)) list.Add(to);
        }
        return legalMap;
    }
}
