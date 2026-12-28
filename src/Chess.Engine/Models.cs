namespace Chess.Engine;

public enum PieceColor : byte
{
    White = 0,
    Black = 1
}

public static class PieceColorExtensions
{
    public static PieceColor Opposite(this PieceColor color) =>
        color == PieceColor.White ? PieceColor.Black : PieceColor.White;

    public static string ToLowerName(this PieceColor color) =>
        color == PieceColor.White ? "white" : "black";
}

public enum PieceType : byte
{
    None = 0,
    Pawn = 1,
    Knight = 2,
    Bishop = 3,
    Rook = 4,
    Queen = 5,
    King = 6
}

public readonly record struct Piece(PieceColor Color, PieceType Type)
{
    public static readonly Piece Empty = new(PieceColor.White, PieceType.None);
    public bool IsEmpty => Type == PieceType.None;

    public char ToFenChar()
    {
        if (IsEmpty) return '.';
        char c = Type switch
        {
            PieceType.Pawn => 'P',
            PieceType.Knight => 'N',
            PieceType.Bishop => 'B',
            PieceType.Rook => 'R',
            PieceType.Queen => 'Q',
            PieceType.King => 'K',
            _ => '.'
        };
        return Color == PieceColor.White ? c : char.ToLowerInvariant(c);
    }

    public static bool TryFromFenChar(char c, out Piece piece)
    {
        var color = char.IsUpper(c) ? PieceColor.White : PieceColor.Black;
        var type = char.ToUpperInvariant(c) switch
        {
            'P' => PieceType.Pawn,
            'N' => PieceType.Knight,
            'B' => PieceType.Bishop,
            'R' => PieceType.Rook,
            'Q' => PieceType.Queen,
            'K' => PieceType.King,
            _ => PieceType.None
        };
        if (type == PieceType.None)
        {
            piece = Empty;
            return false;
        }
        piece = new Piece(color, type);
        return true;
    }
}

[Flags]
public enum CastlingRights : byte
{
    None = 0,
    WhiteKingside = 1 << 0,
    WhiteQueenside = 1 << 1,
    BlackKingside = 1 << 2,
    BlackQueenside = 1 << 3,
    All = WhiteKingside | WhiteQueenside | BlackKingside | BlackQueenside
}

public static class Square
{
    public static int FromCoords(int file, int rank) => rank * 8 + file;
    public static int FileOf(int sq) => sq & 7;
    public static int RankOf(int sq) => sq >> 3;
    public static bool IsValid(int sq) => (uint)sq < 64u;

    public static string ToAlgebraic(int sq)
    {
        if (!IsValid(sq)) return "-";
        return $"{(char)('a' + FileOf(sq))}{(char)('1' + RankOf(sq))}";
    }

    public static bool TryParse(string? s, out int sq)
    {
        if (string.IsNullOrEmpty(s) || s.Length != 2)
        {
            sq = -1;
            return false;
        }
        int file = char.ToLowerInvariant(s[0]) - 'a';
        int rank = s[1] - '1';
        if ((uint)file >= 8u || (uint)rank >= 8u)
        {
            sq = -1;
            return false;
        }
        sq = FromCoords(file, rank);
        return true;
    }
}

public readonly record struct Move(
    int From,
    int To,
    PieceType Promotion = PieceType.None,
    bool IsEnPassant = false,
    bool IsCastle = false)
{
    public string ToUci()
    {
        string promo = Promotion switch
        {
            PieceType.Queen => "q",
            PieceType.Rook => "r",
            PieceType.Bishop => "b",
            PieceType.Knight => "n",
            _ => ""
        };
        return $"{Square.ToAlgebraic(From)}{Square.ToAlgebraic(To)}{promo}";
    }

    public static PieceType ParsePromotion(string? promo) =>
        promo?.Trim().ToLowerInvariant() switch
        {
            "q" or "queen" => PieceType.Queen,
            "r" or "rook" => PieceType.Rook,
            "b" or "bishop" => PieceType.Bishop,
            "n" or "knight" => PieceType.Knight,
            _ => PieceType.None
        };
}

public enum GameOutcome
{
    Ongoing = 0,
    WhiteWinsByCheckmate = 1,
    BlackWinsByCheckmate = 2,
    DrawByStalemate = 3,
    DrawByFiftyMoveRule = 4,
    DrawByThreefoldRepetition = 5,
    DrawByInsufficientMaterial = 6,
    WhiteWinsByResignation = 7,
    BlackWinsByResignation = 8,
    WhiteWinsByTimeout = 9,
    BlackWinsByTimeout = 10,
    DrawByAgreement = 11
}

public static class GameOutcomeExtensions
{
    public static bool IsFinished(this GameOutcome outcome) => outcome != GameOutcome.Ongoing;

    public static string? Winner(this GameOutcome outcome) => outcome switch
    {
        GameOutcome.WhiteWinsByCheckmate or
        GameOutcome.WhiteWinsByResignation or
        GameOutcome.WhiteWinsByTimeout => "white",
        GameOutcome.BlackWinsByCheckmate or
        GameOutcome.BlackWinsByResignation or
        GameOutcome.BlackWinsByTimeout => "black",
        _ => null
    };

    public static string Description(this GameOutcome outcome) => outcome switch
    {
        GameOutcome.Ongoing => "In progress",
        GameOutcome.WhiteWinsByCheckmate => "White wins by checkmate",
        GameOutcome.BlackWinsByCheckmate => "Black wins by checkmate",
        GameOutcome.DrawByStalemate => "Draw by stalemate",
        GameOutcome.DrawByFiftyMoveRule => "Draw by 50-move rule",
        GameOutcome.DrawByThreefoldRepetition => "Draw by threefold repetition",
        GameOutcome.DrawByInsufficientMaterial => "Draw by insufficient material",
        GameOutcome.WhiteWinsByResignation => "White wins by resignation",
        GameOutcome.BlackWinsByResignation => "Black wins by resignation",
        GameOutcome.WhiteWinsByTimeout => "White wins on time",
        GameOutcome.BlackWinsByTimeout => "Black wins on time",
        GameOutcome.DrawByAgreement => "Draw by agreement",
        _ => "Finished"
    };
}

public readonly record struct MoveResult(
    bool Success,
    string? Error,
    Move AppliedMove,
    string San,
    string NewFen,
    bool IsCheck,
    GameOutcome Outcome);
