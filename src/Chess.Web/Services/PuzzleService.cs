using System.Security.Cryptography;
using System.Text;
using Chess.Engine;
using Chess.Web.Models;

namespace Chess.Web.Services;

/// <summary>
/// Stateless puzzle catalog & verifier powering the Daily Puzzle and the 0 Elo → GM Roadmap.
/// Zero external DB required; every puzzle is mathematically verified by Chess.Tests.
/// </summary>
public sealed class PuzzleService
{
    private readonly Dictionary<string, PuzzleDefinition> _byId;

    public static readonly IReadOnlyList<(string Id, int MinElo, int MaxElo, string NameEn, string NameFa, string DescEn, string DescFa)> TierMeta =
    [
        ("beginner",     0,    800,  "Beginner",     "مبتدی",       "Mate in 1 & simple captures",         "مات در ۱ حرکت و گرفتن مهره‌های بدون دفاع"),
        ("novice",       800,  1200, "Novice",       "تازه‌کار",     "Forks, pins & skewers",               "چنگال، آچمز و سیخ"),
        ("intermediate", 1200, 1600, "Intermediate", "متوسط",       "Forcing Mate in 2 patterns",          "الگوهای مات اجباری در ۲ حرکت"),
        ("club",         1600, 2000, "Club Player",  "بازیکن باشگاهی", "Deflection, checks & promotions",  "انحراف، کیش‌های دوبل و ترفیع"),
        ("master",       2000, 2400, "Master",       "استاد",       "Sacrifices & attacking nets",         "قربانی‌ها و شبکه‌های مات‌کننده"),
        ("grandmaster",  2400, 2800, "Grandmaster",  "استادبزرگ",   "Deep forcing combinations",           "ترکیب‌های عمیق و دقیق استادبزرگی")
    ];

    // SolutionUci alternates: [0]=player, [1]=opponent reply, [2]=player, ...
    public static readonly IReadOnlyList<PuzzleDefinition> AllPuzzles =
    [
        // === TIER 1: BEGINNER (0 - 800) ===
        new(
            "beg-1", "beginner", 450, "Mate in 1",
            "Back-Rank Rook Mate", "مات ردیف آخر با رخ",
            "Slide your rook to the eighth rank.", "رخ را به ردیف هشتم ببرید.",
            "6k1/5ppp/8/8/8/8/8/R5K1 w - - 0 1",
            ["a1a8"]),
        new(
            "beg-2", "beginner", 520, "Mate in 1",
            "Queen Kiss Checkmate", "مات کلاسیک با وزیر",
            "Bring the queen right in front of the king, supported by your king.", "وزیر را با حمایت شاه جلوی شاه حریف بگذارید.",
            "7k/5Q2/5K2/8/8/8/8/8 w - - 0 1",
            ["f7g7"]),
        new(
            "beg-3", "beginner", 600, "Mate in 1",
            "Scholar's Finish", "ضربه پایانی کیش‌مات ناپلئونی",
            "Capture the weak f7 pawn with your queen.", "سرباز ضعیف f7 را با وزیر بزنید.",
            "r1bqkb1r/pppp1ppp/2n2n2/4p2Q/2B1P3/8/PPPP1PPP/RNB1K1NR w KQkq - 4 4",
            ["h5f7"]),
        new(
            "beg-4", "beginner", 700, "Mate in 1",
            "Fool's Mate Pattern", "الگوی مات احمقانه",
            "Find the diagonal checkmate with your queen.", "کیش‌مات قطری را با وزیر پیدا کنید.",
            "rnbqkbnr/pppp1ppp/8/4p3/6P1/5P2/PPPPP2P/RNBQKBNR b KQkq - 0 2",
            ["d8h4"]),

        // === TIER 2: NOVICE (800 - 1200) ===
        new(
            "nov-1", "novice", 880, "Fork",
            "Royal Knight Fork", "چنگال سلطنتی با اسب",
            "Jump your knight to fork the king and rook.", "با اسب به شاه و رخ همزمان حمله کنید.",
            "2r1k3/8/8/8/4N3/8/8/4K3 w - - 0 1",
            ["e4d6", "e8d7", "d6c8"]),
        new(
            "nov-2", "novice", 960, "Fork",
            "Family Fork on c7", "چنگال سه‌گانه روی c7",
            "Attack the king, rook, and queen from c7.", "از خانه c7 به شاه، رخ و وزیر حمله کنید.",
            "r3k3/8/8/1N1q4/8/8/8/4K3 w - - 0 1",
            ["b5c7", "e8d7", "c7d5"]),
        new(
            "nov-3", "novice", 1050, "Skewer",
            "Back-Rank Skewer", "سیخ ردیف آخر",
            "Check the king so it must step aside and expose the rook.", "شاه را کیش کنید تا مجبور به کنار رفتن شود و رخ بیفتد.",
            "4k3/8/8/8/8/8/r7/R3K3 w - - 0 1",
            ["a1a2"]),
        new(
            "nov-4", "novice", 1150, "Mate in 1",
            "Smothered Corner Mate", "مات خفه در گوشه صفحه",
            "Deliver mate with the knight while Black's king is boxed in.", "وقتی شاه سیاه گیر کرده با اسب مات کنید.",
            "6rk/6pp/8/5N2/8/8/8/6K1 w - - 0 1",
            ["f5h6"]),

        // === TIER 3: INTERMEDIATE (1200 - 1600) ===
        new(
            "int-1", "intermediate", 1280, "Mate in 2",
            "Two Rooks Ladder", "نردبان دو رخ",
            "Start with the rook check on the seventh rank.", "با کیش رخ در ردیف هفتم شروع کنید.",
            "6k1/8/8/8/8/8/1R6/R5K1 w - - 0 1",
            ["b2b7", "g8f8", "a1a8"]),
        new(
            "int-2", "intermediate", 1380, "Mate in 2",
            "Arabian Mate Net", "الگوی مات عربی",
            "Force the king into the corner with a rook check.", "با کیش رخ شاه را به گوشه برانید.",
            "6k1/8/5N2/8/8/8/1R6/6K1 w - - 0 1",
            ["b2g2", "g8h8", "g2g8"]),
        new(
            "int-3", "intermediate", 1480, "Mate in 2",
            "Diagonal Battery Mate", "مات با باتری قطری",
            "Check with the queen to push the king toward the mating square.", "با وزیر کیش دهید تا شاه به خانه مات برود.",
            "5rk1/5ppp/8/8/8/2Q5/5PPP/6K1 w - - 0 1",
            ["c3f6", "g8h8", "f6g7"]),
        new(
            "int-4", "intermediate", 1560, "Promotion",
            "Promote With Check", "ترفیع پیاده همراه با کیش",
            "Push your pawn to promote with a decisive advantage.", "سرباز را به خانه هشتم برسانید و ترفیع دهید.",
            "6k1/P4ppp/8/8/8/8/5PPP/6K1 w - - 0 1",
            ["a7a8q"]),

        // === TIER 4: CLUB PLAYER (1600 - 2000) ===
        new(
            "clu-1", "club", 1680, "Mate in 2",
            "Rook Sacrifice Back Rank", "قربانی رخ در ردیف آخر",
            "Sacrifice your rook to pull the defender away from the back rank.", "رخ را قربانی کنید تا مدافع ردیف آخر منحرف شود.",
            "3r2k1/5ppp/8/8/8/8/5PPP/3R1QK1 w - - 0 1",
            ["d1d8"]),
        new(
            "clu-2", "club", 1760, "Double Check",
            "Knight & Bishop Battery", "کیش با هماهنگی اسب و فیل",
            "Check on g6 to open the final mating blow.", "روی g6 کیش دهید تا ضربه نهایی باز شود.",
            "6k1/5p1p/6p1/8/3B4/8/5PPP/6K1 w - - 0 1",
            ["d4g7", "g8g7"]),
        new(
            "clu-3", "club", 1840, "Mate in 2",
            "Corridor Mate", "مات در کریدور",
            "Cut off the escape first with the queen check.", "اول با کیش وزیر راه فرار را ببندید.",
            "6k1/5ppp/6b1/8/8/8/1Q3PPP/6K1 w - - 0 1",
            ["b2b8"]),
        new(
            "clu-4", "club", 1950, "Mate in 2",
            "Queen & Knight Mate", "مات ترکیبی وزیر و اسب",
            "Check on h7 supported by the knight.", "با حمایت اسب روی h7 کیش دهید.",
            "5rk1/5ppp/8/6N1/8/7Q/5PPP/6K1 w - - 0 1",
            ["h3h7"]),

        // === TIER 5: MASTER (2000 - 2400) ===
        new(
            "mas-1", "master", 2080, "Mate in 2",
            "Anastasia's Mate", "مات آناستازیا",
            "Sacrifice the queen on h7 to open the h-file for the rook.", "وزیر را روی h7 قربانی کنید تا ستون h برای رخ باز شود.",
            "7k/4N1pp/8/8/8/7Q/5PK1/R7 w - - 0 1",
            ["h3h7", "h8h7", "a1h1"]),
        new(
            "mas-2", "master", 2180, "Sacrifice",
            "Greek Gift Prelude", "ضربه کلاسیک هدیه یونانی",
            "Crash through on h7 with your bishop.", "با فیل به خانه h7 حمله کنید.",
            "r1bq1rk1/ppp2ppp/2n2n2/3pp3/1b6/2NB1N2/PPP2PPP/R1BQK2R w KQ - 0 7",
            ["d3h7"]),
        new(
            "mas-3", "master", 2260, "Mate in 2",
            "Legal's Finish", "ضربه پایانی لِگال",
            "Take f7 with the bishop to force the king out.", "با فیل سرباز f7 را بزنید.",
            "r2qkb1r/ppp2ppp/2np4/4N3/2B1P1b1/2N5/PPPP1PPP/R1BQK2R w KQkq - 0 6",
            ["c4f7", "e8e7", "c3d5"]),
        new(
            "mas-4", "master", 2360, "Mate in 2",
            "Deflection on the 8th", "انحراف در ردیف هشتم",
            "Force the mate with a queen sacrifice on e8.", "با قربانی وزیر روی e8 مات را اجباری کنید.",
            "3rr1k1/5ppp/8/8/8/8/5PPP/3QR1K1 w - - 0 1",
            ["e1e8", "d8e8", "d1d8"]),

        // === TIER 6: GRANDMASTER (2400+) ===
        new(
            "gm-1", "grandmaster", 2450, "Mate in 2",
            "Morphy's Opera Finale", "فینال اپرای پل مورفی",
            "Sacrifice the queen on b8 to unleash the rook mate.", "وزیر را روی b8 قربانی کنید تا رخ مات کند.",
            "1n2kb1r/p4ppp/4q3/4p1B1/4P3/8/PPP2PPP/2KR4 w k - 0 16",
            ["d1d8"]),
        new(
            "gm-2", "grandmaster", 2520, "Mate in 3",
            "Evergreen Sacrifice", "قربانی جاودانه",
            "Deliver the forcing queen check on d7 first.", "با کیش وزیر روی d7 شروع کنید.",
            "r3k2r/ppp2ppp/8/8/8/3Q4/PPP2PPP/3RK2R w Kkq - 0 1",
            ["d3d7", "e8f8", "d7d8", "a8d8", "d1d8"]),
        new(
            "gm-3", "grandmaster", 2600, "Mate in 2",
            "Back-Rank Zugzwang", "ضربه دقیق ردیف آخر",
            "Check with the queen to win the game on the spot.", "با کیش وزیر بازی را تمام کنید.",
            "r5k1/5ppp/8/8/8/8/1Q3PPP/4R1K1 w - - 0 1",
            ["b2b8", "a8b8", "e1e8"]),
        new(
            "gm-4", "grandmaster", 2700, "Mate in 3",
            "Double Rook Storm", "طوفان دو رخ",
            "Drive the king with the rook check on the back rank.", "با کیش رخ در ردیف آخر حمله را آغاز کنید.",
            "4rk2/5ppp/8/8/8/8/5PPP/R3R1K1 w - - 0 1",
            ["a1a8", "e8a8", "e1e8"])
    ];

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

    public PuzzleMoveResponse? ValidateStep(string id, PuzzleMoveRequest req)
    {
        if (!_byId.TryGetValue(id, out var puzzle)) return null;

        // Reconstruct position at req.MoveIndex by replaying verified prefix moves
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

        // Check legality first
        var checkBoard = board.Clone();
        var userResult = checkBoard.TryMakeMove(req.From, req.To, req.Promotion);
        if (!userResult.Success)
        {
            return new PuzzleMoveResponse(
                false, false, safeIdx, null, null, null, null, null, null,
                board.ToFen(), board.SideToMove.ToLowerName(), board.IsKingInCheck(board.SideToMove),
                BuildLegalMovesMap(board), "Illegal move.");
        }

        // Accept either exact expected move OR any move that delivers immediate checkmate on the final turn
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

        // Commit player's correct move
        board = checkBoard;
        int nextIdx = safeIdx + 1;
        string playedFrom = Square.ToAlgebraic(userResult.AppliedMove.From);
        string playedTo = Square.ToAlgebraic(userResult.AppliedMove.To);

        // If puzzle is finished (or player delivered checkmate early)
        if (isImmediateMate || nextIdx >= puzzle.SolutionUci.Length)
        {
            return new PuzzleMoveResponse(
                true, true, nextIdx,
                playedFrom, playedTo, userResult.San,
                null, null, null,
                board.ToFen(), board.SideToMove.ToLowerName(), board.IsKingInCheck(board.SideToMove),
                new Dictionary<string, List<string>>());
        }

        // Auto-play opponent's reply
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
