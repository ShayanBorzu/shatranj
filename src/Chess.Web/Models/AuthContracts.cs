namespace Chess.Web.Models;

public enum UserRole
{
    Guest = 0,
    Player = 1,
    Moderator = 2,
    Admin = 3
}

public sealed record RankInfo(
    string Id,
    string NameEn,
    string NameFa,
    int MinElo,
    string ColorHex,
    string Icon);

public static class RankSystem
{
    public static readonly IReadOnlyList<RankInfo> Tiers =
    [
        new("wood",        "Wood",        "چوبی",      0,    "#a16207", "♟"),
        new("bronze",      "Bronze",      "برنزی",     800,  "#cd7f32", "♞"),
        new("silver",      "Silver",      "نقره‌ای",    1100, "#94a3b8", "♝"),
        new("gold",        "Gold",        "طلایی",     1400, "#eab308", "♜"),
        new("platinum",    "Platinum",    "پلاتینی",   1700, "#06b6d4", "♛"),
        new("diamond",     "Diamond",     "الماسی",    2000, "#3b82f6", "💎"),
        new("master",      "Master",      "استاد",     2300, "#a855f7", "👑"),
        new("grandmaster", "Grandmaster", "استادبزرگ", 2500, "#ef4444", "🏆")
    ];

    public static RankInfo FromElo(int elo)
    {
        for (int i = Tiers.Count - 1; i >= 0; i--)
        {
            if (elo >= Tiers[i].MinElo)
                return Tiers[i];
        }
        return Tiers[0];
    }
}

public static class EloCalculator
{
    public const int DefaultElo = 1200;
    public const int DefaultPuzzleElo = 600;
    public const int MinElo = 100;
    public const int MaxElo = 3500;

    public static int BotElo(int difficulty) => Math.Clamp(difficulty, 1, 3) switch
    {
        1 => 800,
        2 => 1300,
        _ => 1800
    };

    public static int KFactor(int elo, int gamesPlayed)
    {
        if (gamesPlayed < 30) return 40;
        if (elo >= 2400) return 10;
        return 20;
    }

    public static double ExpectedScore(int ratingA, int ratingB) =>
        1.0 / (1.0 + Math.Pow(10.0, (ratingB - ratingA) / 400.0));

    /// <summary>
    /// Computes updated Elo ratings for White and Black.
    /// whiteScore: 1.0 = White win, 0.5 = Draw, 0.0 = Black win.
    /// </summary>
    public static (int NewWhiteElo, int NewBlackElo, int WhiteDelta, int BlackDelta) Compute(
        int whiteElo,
        int whiteGames,
        int blackElo,
        int blackGames,
        double whiteScore)
    {
        double expectedWhite = ExpectedScore(whiteElo, blackElo);
        double expectedBlack = 1.0 - expectedWhite;

        int kw = KFactor(whiteElo, whiteGames);
        int kb = KFactor(blackElo, blackGames);

        int dw = (int)Math.Round(kw * (whiteScore - expectedWhite));
        int db = (int)Math.Round(kb * ((1.0 - whiteScore) - expectedBlack));

        int newWhite = Math.Clamp(whiteElo + dw, MinElo, MaxElo);
        int newBlack = Math.Clamp(blackElo + db, MinElo, MaxElo);

        return (newWhite, newBlack, newWhite - whiteElo, newBlack - blackElo);
    }

    /// <summary>
    /// Gently updates Puzzle Elo when a registered user solves a puzzle.
    /// </summary>
    public static int ComputePuzzleSolve(int currentPuzzleElo, int puzzleRating)
    {
        double expected = ExpectedScore(currentPuzzleElo, puzzleRating);
        int delta = Math.Max(4, (int)Math.Round(32 * (1.0 - expected)));
        return Math.Clamp(currentPuzzleElo + delta, MinElo, MaxElo);
    }
}

public sealed record UserAccount
{
    public required string Id { get; init; }
    public required string Username { get; init; }
    public required string PasswordHash { get; init; }
    public required string PasswordSalt { get; init; }
    public UserRole Role { get; init; } = UserRole.Player;

    public int GameElo { get; init; } = EloCalculator.DefaultElo;
    public int PuzzleElo { get; init; } = EloCalculator.DefaultPuzzleElo;
    public int Wins { get; init; }
    public int Losses { get; init; }
    public int Draws { get; init; }
    public int GamesPlayed => Wins + Losses + Draws;

    public int PuzzlesSolved { get; init; }
    public HashSet<string> SolvedPuzzleIds { get; init; } = [];
    public int DailyStreak { get; init; }
    public string? LastDailyDateUtc { get; init; }

    public DateTimeOffset CreatedUtc { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record UserProfileDto(
    string Id,
    string Username,
    string Role,
    int GameElo,
    int PuzzleElo,
    RankInfo Rank,
    int Wins,
    int Losses,
    int Draws,
    int GamesPlayed,
    int PuzzlesSolved,
    int DailyStreak,
    DateTimeOffset CreatedUtc)
{
    public static UserProfileDto From(UserAccount u) => new(
        u.Id,
        u.Username,
        u.Role.ToString(),
        u.GameElo,
        u.PuzzleElo,
        RankSystem.FromElo(u.GameElo),
        u.Wins,
        u.Losses,
        u.Draws,
        u.GamesPlayed,
        u.PuzzlesSolved,
        u.DailyStreak,
        u.CreatedUtc);
}

public sealed record RegisterRequest(string Username, string Password);
public sealed record LoginRequest(string Username, string Password);
public sealed record AuthResponse(string Token, UserProfileDto User);
public sealed record UpdateRoleRequest(string Role);
public sealed record UpdateEloRequest(int? GameElo, int? PuzzleElo);
