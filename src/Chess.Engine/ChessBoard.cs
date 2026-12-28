using System.Text;

namespace Chess.Engine;

/// <summary>
/// Full FIDE-compliant chess rules engine with FEN serialization, SAN formatting,
/// legal move generation, and fast make/unmake support for stateless horizontal scaling.
/// </summary>
public sealed class ChessBoard
{
    public const string InitialFen = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

    private readonly Piece[] _squares = new Piece[64];

    public PieceColor SideToMove { get; private set; } = PieceColor.White;
    public CastlingRights Castling { get; private set; } = CastlingRights.All;
    public int EnPassantSquare { get; private set; } = -1;
    public int HalfMoveClock { get; private set; }
    public int FullMoveNumber { get; private set; } = 1;

    private static readonly (int df, int dr)[] KnightOffsets =
    [
        (-2, -1), (-2, 1), (-1, -2), (-1, 2),
        (1, -2), (1, 2), (2, -1), (2, 1)
    ];

    private static readonly (int df, int dr)[] KingOffsets =
    [
        (-1, -1), (-1, 0), (-1, 1),
        (0, -1),           (0, 1),
        (1, -1),  (1, 0),  (1, 1)
    ];

    private static readonly (int df, int dr)[] BishopDirs = [(-1, -1), (-1, 1), (1, -1), (1, 1)];
    private static readonly (int df, int dr)[] RookDirs = [(-1, 0), (1, 0), (0, -1), (0, 1)];
    private static readonly (int df, int dr)[] QueenDirs =
    [
        (-1, -1), (-1, 1), (1, -1), (1, 1),
        (-1, 0), (1, 0), (0, -1), (0, 1)
    ];

    public ChessBoard()
    {
        LoadFen(InitialFen);
    }

    public static ChessBoard FromFen(string fen)
    {
        var board = new ChessBoard();
        board.LoadFen(fen);
        return board;
    }

    public Piece this[int square] => _squares[square];

    public ChessBoard Clone()
    {
        var copy = new ChessBoard();
        Array.Copy(_squares, copy._squares, 64);
        copy.SideToMove = SideToMove;
        copy.Castling = Castling;
        copy.EnPassantSquare = EnPassantSquare;
        copy.HalfMoveClock = HalfMoveClock;
        copy.FullMoveNumber = FullMoveNumber;
        return copy;
    }

    public void LoadFen(string fen)
    {
        if (string.IsNullOrWhiteSpace(fen))
            throw new ArgumentException("FEN cannot be empty.", nameof(fen));

        var parts = fen.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 4)
            throw new ArgumentException($"Invalid FEN: '{fen}'", nameof(fen));

        Array.Fill(_squares, Piece.Empty);

        var ranks = parts[0].Split('/');
        if (ranks.Length != 8)
            throw new ArgumentException("FEN must have 8 ranks.", nameof(fen));

        for (int r = 0; r < 8; r++)
        {
            int boardRank = 7 - r;
            int file = 0;
            foreach (char c in ranks[r])
            {
                if (char.IsDigit(c))
                {
                    file += c - '0';
                }
                else
                {
                    if (file >= 8 || !Piece.TryFromFenChar(c, out var piece))
                        throw new ArgumentException($"Invalid FEN piece '{c}' in rank {r}.", nameof(fen));
                    _squares[Square.FromCoords(file, boardRank)] = piece;
                    file++;
                }
            }
            if (file != 8)
                throw new ArgumentException($"Rank {8 - r} does not have 8 squares.", nameof(fen));
        }

        SideToMove = parts[1] switch
        {
            "w" => PieceColor.White,
            "b" => PieceColor.Black,
            _ => throw new ArgumentException($"Invalid active color '{parts[1]}'.", nameof(fen))
        };

        Castling = CastlingRights.None;
        if (parts[2] != "-")
        {
            foreach (char c in parts[2])
            {
                Castling |= c switch
                {
                    'K' => CastlingRights.WhiteKingside,
                    'Q' => CastlingRights.WhiteQueenside,
                    'k' => CastlingRights.BlackKingside,
                    'q' => CastlingRights.BlackQueenside,
                    _ => throw new ArgumentException($"Invalid castling right '{c}'.", nameof(fen))
                };
            }
        }

        if (parts[3] == "-")
        {
            EnPassantSquare = -1;
        }
        else if (Square.TryParse(parts[3], out int ep))
        {
            EnPassantSquare = ep;
        }
        else
        {
            throw new ArgumentException($"Invalid en passant square '{parts[3]}'.", nameof(fen));
        }

        HalfMoveClock = parts.Length > 4 && int.TryParse(parts[4], out int hm) ? Math.Max(0, hm) : 0;
        FullMoveNumber = parts.Length > 5 && int.TryParse(parts[5], out int fm) ? Math.Max(1, fm) : 1;
    }

    public string ToFen()
    {
        var sb = new StringBuilder(90);
        AppendPositionKey(sb, normalizeEnPassant: false);
        sb.Append(' ').Append(HalfMoveClock).Append(' ').Append(FullMoveNumber);
        return sb.ToString();
    }

    /// <summary>
    /// Returns a FIDE-accurate repetition key (piece placement, side to move, castling rights,
    /// and en passant target only if an enemy pawn can actually capture on it).
    /// </summary>
    public string GetRepetitionKey()
    {
        var sb = new StringBuilder(80);
        AppendPositionKey(sb, normalizeEnPassant: true);
        return sb.ToString();
    }

    private void AppendPositionKey(StringBuilder sb, bool normalizeEnPassant)
    {
        for (int rank = 7; rank >= 0; rank--)
        {
            int emptyCount = 0;
            for (int file = 0; file < 8; file++)
            {
                var piece = _squares[Square.FromCoords(file, rank)];
                if (piece.IsEmpty)
                {
                    emptyCount++;
                }
                else
                {
                    if (emptyCount > 0)
                    {
                        sb.Append(emptyCount);
                        emptyCount = 0;
                    }
                    sb.Append(piece.ToFenChar());
                }
            }
            if (emptyCount > 0) sb.Append(emptyCount);
            if (rank > 0) sb.Append('/');
        }

        sb.Append(' ').Append(SideToMove == PieceColor.White ? 'w' : 'b').Append(' ');

        if (Castling == CastlingRights.None)
        {
            sb.Append('-');
        }
        else
        {
            if (Castling.HasFlag(CastlingRights.WhiteKingside)) sb.Append('K');
            if (Castling.HasFlag(CastlingRights.WhiteQueenside)) sb.Append('Q');
            if (Castling.HasFlag(CastlingRights.BlackKingside)) sb.Append('k');
            if (Castling.HasFlag(CastlingRights.BlackQueenside)) sb.Append('q');
        }

        sb.Append(' ');
        if (EnPassantSquare >= 0 && (!normalizeEnPassant || CanSideCaptureEnPassant()))
        {
            sb.Append(Square.ToAlgebraic(EnPassantSquare));
        }
        else
        {
            sb.Append('-');
        }
    }

    private bool CanSideCaptureEnPassant()
    {
        if (EnPassantSquare < 0) return false;
        int epFile = Square.FileOf(EnPassantSquare);
        int epRank = Square.RankOf(EnPassantSquare);
        int pawnRank = SideToMove == PieceColor.White ? epRank - 1 : epRank + 1;
        if ((uint)pawnRank >= 8u) return false;

        foreach (int df in new[] { -1, 1 })
        {
            int pf = epFile + df;
            if ((uint)pf >= 8u) continue;
            int fromSq = Square.FromCoords(pf, pawnRank);
            var p = _squares[fromSq];
            if (p.Type == PieceType.Pawn && p.Color == SideToMove)
            {
                var move = new Move(fromSq, EnPassantSquare, IsEnPassant: true);
                var undo = MakeMoveUnchecked(move);
                bool legal = !IsKingInCheck(SideToMove.Opposite());
                UnmakeMove(move, undo);
                if (legal) return true;
            }
        }
        return false;
    }

    public int FindKing(PieceColor color)
    {
        for (int i = 0; i < 64; i++)
        {
            var p = _squares[i];
            if (p.Type == PieceType.King && p.Color == color)
                return i;
        }
        return -1;
    }

    public bool IsKingInCheck(PieceColor color)
    {
        int kingSq = FindKing(color);
        return kingSq >= 0 && IsSquareAttacked(kingSq, color.Opposite());
    }

    public bool IsSquareAttacked(int sq, PieceColor byColor)
    {
        int file = Square.FileOf(sq);
        int rank = Square.RankOf(sq);

        // Pawn attacks
        int pawnRank = byColor == PieceColor.White ? rank - 1 : rank + 1;
        if ((uint)pawnRank < 8u)
        {
            if (file > 0)
            {
                var p = _squares[Square.FromCoords(file - 1, pawnRank)];
                if (p.Type == PieceType.Pawn && p.Color == byColor) return true;
            }
            if (file < 7)
            {
                var p = _squares[Square.FromCoords(file + 1, pawnRank)];
                if (p.Type == PieceType.Pawn && p.Color == byColor) return true;
            }
        }

        // Knight attacks
        foreach (var (df, dr) in KnightOffsets)
        {
            int nf = file + df, nr = rank + dr;
            if ((uint)nf < 8u && (uint)nr < 8u)
            {
                var p = _squares[Square.FromCoords(nf, nr)];
                if (p.Type == PieceType.Knight && p.Color == byColor) return true;
            }
        }

        // King attacks
        foreach (var (df, dr) in KingOffsets)
        {
            int nf = file + df, nr = rank + dr;
            if ((uint)nf < 8u && (uint)nr < 8u)
            {
                var p = _squares[Square.FromCoords(nf, nr)];
                if (p.Type == PieceType.King && p.Color == byColor) return true;
            }
        }

        // Diagonal rays (Bishop / Queen)
        foreach (var (df, dr) in BishopDirs)
        {
            int nf = file + df, nr = rank + dr;
            while ((uint)nf < 8u && (uint)nr < 8u)
            {
                var p = _squares[Square.FromCoords(nf, nr)];
                if (!p.IsEmpty)
                {
                    if (p.Color == byColor && (p.Type == PieceType.Bishop || p.Type == PieceType.Queen))
                        return true;
                    break;
                }
                nf += df;
                nr += dr;
            }
        }

        // Orthogonal rays (Rook / Queen)
        foreach (var (df, dr) in RookDirs)
        {
            int nf = file + df, nr = rank + dr;
            while ((uint)nf < 8u && (uint)nr < 8u)
            {
                var p = _squares[Square.FromCoords(nf, nr)];
                if (!p.IsEmpty)
                {
                    if (p.Color == byColor && (p.Type == PieceType.Rook || p.Type == PieceType.Queen))
                        return true;
                    break;
                }
                nf += df;
                nr += dr;
            }
        }

        return false;
    }

    public List<Move> GenerateLegalMoves()
    {
        var pseudo = GeneratePseudoLegalMoves();
        var legal = new List<Move>(pseudo.Count);
        var movingSide = SideToMove;

        foreach (var move in pseudo)
        {
            var undo = MakeMoveUnchecked(move);
            if (!IsKingInCheck(movingSide))
            {
                legal.Add(move);
            }
            UnmakeMove(move, undo);
        }

        return legal;
    }

    private List<Move> GeneratePseudoLegalMoves()
    {
        var moves = new List<Move>(48);
        var us = SideToMove;
        var them = us.Opposite();

        for (int sq = 0; sq < 64; sq++)
        {
            var piece = _squares[sq];
            if (piece.IsEmpty || piece.Color != us) continue;

            int file = Square.FileOf(sq);
            int rank = Square.RankOf(sq);

            switch (piece.Type)
            {
                case PieceType.Pawn:
                    GeneratePawnMoves(moves, sq, file, rank, us, them);
                    break;
                case PieceType.Knight:
                    foreach (var (df, dr) in KnightOffsets)
                    {
                        int nf = file + df, nr = rank + dr;
                        if ((uint)nf < 8u && (uint)nr < 8u)
                        {
                            int to = Square.FromCoords(nf, nr);
                            if (_squares[to].IsEmpty || _squares[to].Color == them)
                                moves.Add(new Move(sq, to));
                        }
                    }
                    break;
                case PieceType.Bishop:
                    GenerateRayMoves(moves, sq, file, rank, BishopDirs, them);
                    break;
                case PieceType.Rook:
                    GenerateRayMoves(moves, sq, file, rank, RookDirs, them);
                    break;
                case PieceType.Queen:
                    GenerateRayMoves(moves, sq, file, rank, QueenDirs, them);
                    break;
                case PieceType.King:
                    foreach (var (df, dr) in KingOffsets)
                    {
                        int nf = file + df, nr = rank + dr;
                        if ((uint)nf < 8u && (uint)nr < 8u)
                        {
                            int to = Square.FromCoords(nf, nr);
                            if (_squares[to].IsEmpty || _squares[to].Color == them)
                                moves.Add(new Move(sq, to));
                        }
                    }
                    GenerateCastlingMoves(moves, sq, us, them);
                    break;
            }
        }

        return moves;
    }

    private void GeneratePawnMoves(List<Move> moves, int sq, int file, int rank, PieceColor us, PieceColor them)
    {
        int dir = us == PieceColor.White ? 1 : -1;
        int startRank = us == PieceColor.White ? 1 : 6;
        int promoRank = us == PieceColor.White ? 7 : 0;

        int oneRank = rank + dir;
        if ((uint)oneRank < 8u)
        {
            int oneSq = Square.FromCoords(file, oneRank);
            if (_squares[oneSq].IsEmpty)
            {
                AddPawnMoveWithPromotions(moves, sq, oneSq, oneRank == promoRank);

                if (rank == startRank)
                {
                    int twoSq = Square.FromCoords(file, rank + 2 * dir);
                    if (_squares[twoSq].IsEmpty)
                        moves.Add(new Move(sq, twoSq));
                }
            }

            // Captures + En Passant
            foreach (int df in new[] { -1, 1 })
            {
                int nf = file + df;
                if ((uint)nf >= 8u) continue;
                int capSq = Square.FromCoords(nf, oneRank);
                if (!_squares[capSq].IsEmpty && _squares[capSq].Color == them)
                {
                    AddPawnMoveWithPromotions(moves, sq, capSq, oneRank == promoRank);
                }
                else if (capSq == EnPassantSquare)
                {
                    moves.Add(new Move(sq, capSq, IsEnPassant: true));
                }
            }
        }
    }

    private static void AddPawnMoveWithPromotions(List<Move> moves, int from, int to, bool isPromotion)
    {
        if (!isPromotion)
        {
            moves.Add(new Move(from, to));
            return;
        }
        moves.Add(new Move(from, to, PieceType.Queen));
        moves.Add(new Move(from, to, PieceType.Rook));
        moves.Add(new Move(from, to, PieceType.Bishop));
        moves.Add(new Move(from, to, PieceType.Knight));
    }

    private void GenerateRayMoves(List<Move> moves, int sq, int file, int rank, (int df, int dr)[] dirs, PieceColor them)
    {
        foreach (var (df, dr) in dirs)
        {
            int nf = file + df, nr = rank + dr;
            while ((uint)nf < 8u && (uint)nr < 8u)
            {
                int to = Square.FromCoords(nf, nr);
                var target = _squares[to];
                if (target.IsEmpty)
                {
                    moves.Add(new Move(sq, to));
                }
                else
                {
                    if (target.Color == them)
                        moves.Add(new Move(sq, to));
                    break;
                }
                nf += df;
                nr += dr;
            }
        }
    }

    private void GenerateCastlingMoves(List<Move> moves, int kingSq, PieceColor us, PieceColor them)
    {
        if (us == PieceColor.White && kingSq == 4) // e1
        {
            if (Castling.HasFlag(CastlingRights.WhiteKingside)
                && _squares[5].IsEmpty && _squares[6].IsEmpty
                && _squares[7] == new Piece(PieceColor.White, PieceType.Rook)
                && !IsSquareAttacked(4, them)
                && !IsSquareAttacked(5, them)
                && !IsSquareAttacked(6, them))
            {
                moves.Add(new Move(4, 6, IsCastle: true));
            }
            if (Castling.HasFlag(CastlingRights.WhiteQueenside)
                && _squares[1].IsEmpty && _squares[2].IsEmpty && _squares[3].IsEmpty
                && _squares[0] == new Piece(PieceColor.White, PieceType.Rook)
                && !IsSquareAttacked(4, them)
                && !IsSquareAttacked(3, them)
                && !IsSquareAttacked(2, them))
            {
                moves.Add(new Move(4, 2, IsCastle: true));
            }
        }
        else if (us == PieceColor.Black && kingSq == 60) // e8
        {
            if (Castling.HasFlag(CastlingRights.BlackKingside)
                && _squares[61].IsEmpty && _squares[62].IsEmpty
                && _squares[63] == new Piece(PieceColor.Black, PieceType.Rook)
                && !IsSquareAttacked(60, them)
                && !IsSquareAttacked(61, them)
                && !IsSquareAttacked(62, them))
            {
                moves.Add(new Move(60, 62, IsCastle: true));
            }
            if (Castling.HasFlag(CastlingRights.BlackQueenside)
                && _squares[57].IsEmpty && _squares[58].IsEmpty && _squares[59].IsEmpty
                && _squares[56] == new Piece(PieceColor.Black, PieceType.Rook)
                && !IsSquareAttacked(60, them)
                && !IsSquareAttacked(59, them)
                && !IsSquareAttacked(58, them))
            {
                moves.Add(new Move(60, 58, IsCastle: true));
            }
        }
    }

    public readonly record struct UndoState(
        Piece CapturedPiece,
        int CapturedSquare,
        CastlingRights PreviousCastling,
        int PreviousEnPassant,
        int PreviousHalfMoveClock,
        int PreviousFullMoveNumber);

    public UndoState MakeMoveUnchecked(Move move)
    {
        var moving = _squares[move.From];
        var captured = _squares[move.To];
        int capturedSq = move.To;

        var undo = new UndoState(
            captured,
            capturedSq,
            Castling,
            EnPassantSquare,
            HalfMoveClock,
            FullMoveNumber);

        _squares[move.From] = Piece.Empty;

        if (move.IsEnPassant)
        {
            capturedSq = SideToMove == PieceColor.White ? move.To - 8 : move.To + 8;
            captured = _squares[capturedSq];
            _squares[capturedSq] = Piece.Empty;
            undo = undo with { CapturedPiece = captured, CapturedSquare = capturedSq };
        }

        _squares[move.To] = move.Promotion != PieceType.None
            ? new Piece(moving.Color, move.Promotion)
            : moving;

        if (move.IsCastle)
        {
            switch (move.To)
            {
                case 6:  _squares[5] = _squares[7];  _squares[7] = Piece.Empty;  break; // White O-O
                case 2:  _squares[3] = _squares[0];  _squares[0] = Piece.Empty;  break; // White O-O-O
                case 62: _squares[61] = _squares[63]; _squares[63] = Piece.Empty; break; // Black O-O
                case 58: _squares[59] = _squares[56]; _squares[56] = Piece.Empty; break; // Black O-O-O
            }
        }

        // Update castling rights when king or rook moves or corner rook is captured
        if (moving.Type == PieceType.King)
        {
            Castling &= moving.Color == PieceColor.White
                ? ~(CastlingRights.WhiteKingside | CastlingRights.WhiteQueenside)
                : ~(CastlingRights.BlackKingside | CastlingRights.BlackQueenside);
        }
        ClearRookCastlingIfTouched(move.From);
        ClearRookCastlingIfTouched(move.To);

        // En passant square
        if (moving.Type == PieceType.Pawn && Math.Abs(move.To - move.From) == 16)
        {
            EnPassantSquare = (move.From + move.To) / 2;
        }
        else
        {
            EnPassantSquare = -1;
        }

        // Halfmove clock & fullmove counter
        if (moving.Type == PieceType.Pawn || !captured.IsEmpty)
            HalfMoveClock = 0;
        else
            HalfMoveClock++;

        if (SideToMove == PieceColor.Black)
            FullMoveNumber++;

        SideToMove = SideToMove.Opposite();
        return undo;
    }

    public void UnmakeMove(Move move, UndoState undo)
    {
        SideToMove = SideToMove.Opposite();
        Castling = undo.PreviousCastling;
        EnPassantSquare = undo.PreviousEnPassant;
        HalfMoveClock = undo.PreviousHalfMoveClock;
        FullMoveNumber = undo.PreviousFullMoveNumber;

        var movedPiece = move.Promotion != PieceType.None
            ? new Piece(SideToMove, PieceType.Pawn)
            : _squares[move.To];

        _squares[move.From] = movedPiece;
        _squares[move.To] = Piece.Empty;

        if (!undo.CapturedPiece.IsEmpty)
        {
            _squares[undo.CapturedSquare] = undo.CapturedPiece;
        }

        if (move.IsCastle)
        {
            switch (move.To)
            {
                case 6:  _squares[7] = _squares[5];  _squares[5] = Piece.Empty;  break;
                case 2:  _squares[0] = _squares[3];  _squares[3] = Piece.Empty;  break;
                case 62: _squares[63] = _squares[61]; _squares[61] = Piece.Empty; break;
                case 58: _squares[56] = _squares[59]; _squares[59] = Piece.Empty; break;
            }
        }
    }

    private void ClearRookCastlingIfTouched(int sq)
    {
        switch (sq)
        {
            case 0:  Castling &= ~CastlingRights.WhiteQueenside; break;
            case 7:  Castling &= ~CastlingRights.WhiteKingside;  break;
            case 56: Castling &= ~CastlingRights.BlackQueenside; break;
            case 63: Castling &= ~CastlingRights.BlackKingside;  break;
        }
    }

    public MoveResult TryMakeMove(
        string fromAlg,
        string toAlg,
        string? promotion = null,
        IReadOnlyDictionary<string, int>? positionHistoryCounts = null)
    {
        if (!Square.TryParse(fromAlg, out int from) || !Square.TryParse(toAlg, out int to))
            return new MoveResult(false, "Invalid square coordinates.", default, "", ToFen(), false, GameOutcome.Ongoing);

        var requestedPromo = Move.ParsePromotion(promotion);
        var legalMoves = GenerateLegalMoves();

        Move? matched = null;
        foreach (var m in legalMoves)
        {
            if (m.From != from || m.To != to) continue;
            if (m.Promotion == PieceType.None)
            {
                matched = m;
                break;
            }
            if (requestedPromo == PieceType.None && m.Promotion == PieceType.Queen)
            {
                matched = m; // Default promotion to Queen if client omitted promo piece
            }
            else if (m.Promotion == requestedPromo)
            {
                matched = m;
                break;
            }
        }

        if (matched is null)
            return new MoveResult(false, "Illegal move.", default, "", ToFen(), false, GameOutcome.Ongoing);

        var move = matched.Value;
        string sanBase = FormatSanBeforeMove(move, legalMoves);

        MakeMoveUnchecked(move);

        bool inCheck = IsKingInCheck(SideToMove);
        var outcome = EvaluateOutcome(positionHistoryCounts);
        string sanSuffix = outcome is GameOutcome.WhiteWinsByCheckmate or GameOutcome.BlackWinsByCheckmate
            ? "#"
            : (inCheck ? "+" : "");

        return new MoveResult(true, null, move, sanBase + sanSuffix, ToFen(), inCheck, outcome);
    }

    public GameOutcome EvaluateOutcome(IReadOnlyDictionary<string, int>? positionHistoryCounts = null)
    {
        var legalMoves = GenerateLegalMoves();
        if (legalMoves.Count == 0)
        {
            if (IsKingInCheck(SideToMove))
            {
                return SideToMove == PieceColor.White
                    ? GameOutcome.BlackWinsByCheckmate
                    : GameOutcome.WhiteWinsByCheckmate;
            }
            return GameOutcome.DrawByStalemate;
        }

        if (HalfMoveClock >= 100)
            return GameOutcome.DrawByFiftyMoveRule;

        if (IsInsufficientMaterial())
            return GameOutcome.DrawByInsufficientMaterial;

        if (positionHistoryCounts is not null)
        {
            var key = GetRepetitionKey();
            if (positionHistoryCounts.TryGetValue(key, out int priorCount) && priorCount + 1 >= 3)
                return GameOutcome.DrawByThreefoldRepetition;
        }

        return GameOutcome.Ongoing;
    }

    public bool IsInsufficientMaterial()
    {
        int knights = 0;
        int bishops = 0;
        int bishopSquareColor = -1;

        for (int sq = 0; sq < 64; sq++)
        {
            var p = _squares[sq];
            if (p.IsEmpty || p.Type == PieceType.King) continue;

            if (p.Type is PieceType.Pawn or PieceType.Rook or PieceType.Queen)
                return false;

            if (p.Type == PieceType.Knight)
            {
                knights++;
            }
            else if (p.Type == PieceType.Bishop)
            {
                bishops++;
                int sqColor = (Square.FileOf(sq) + Square.RankOf(sq)) & 1;
                if (bishopSquareColor == -1) bishopSquareColor = sqColor;
                else if (bishopSquareColor != sqColor) return false; // Opposite-colored bishops can mate
            }
        }

        // K vs K, K+N vs K, K+B vs K, K+B... vs K+B... all on same color
        if (knights == 0 && bishops == 0) return true;
        if (knights == 1 && bishops == 0) return true;
        if (knights == 0 && bishops >= 1) return true; // all bishops on same square color
        return false;
    }

    private string FormatSanBeforeMove(Move move, List<Move> legalMoves)
    {
        if (move.IsCastle)
            return Square.FileOf(move.To) == 6 ? "O-O" : "O-O-O";

        var piece = _squares[move.From];
        bool isCapture = move.IsEnPassant || !_squares[move.To].IsEmpty;
        var sb = new StringBuilder(8);

        if (piece.Type == PieceType.Pawn)
        {
            if (isCapture)
                sb.Append((char)('a' + Square.FileOf(move.From))).Append('x');
            sb.Append(Square.ToAlgebraic(move.To));
            if (move.Promotion != PieceType.None)
            {
                sb.Append('=').Append(PieceLetter(move.Promotion));
            }
            return sb.ToString();
        }

        sb.Append(PieceLetter(piece.Type));

        // Disambiguation
        bool needFile = false;
        bool needRank = false;
        bool anyAmbiguous = false;
        int fromFile = Square.FileOf(move.From);
        int fromRank = Square.RankOf(move.From);

        foreach (var other in legalMoves)
        {
            if (other.From == move.From || other.To != move.To) continue;
            if (_squares[other.From].Type != piece.Type) continue;
            anyAmbiguous = true;
            if (Square.FileOf(other.From) == fromFile) needRank = true;
            else needFile = true;
        }

        if (anyAmbiguous)
        {
            if (!needFile && !needRank) needFile = true;
            if (needFile) sb.Append((char)('a' + fromFile));
            if (needRank) sb.Append((char)('1' + fromRank));
        }

        if (isCapture) sb.Append('x');
        sb.Append(Square.ToAlgebraic(move.To));
        return sb.ToString();
    }

    private static char PieceLetter(PieceType type) => type switch
    {
        PieceType.Knight => 'N',
        PieceType.Bishop => 'B',
        PieceType.Rook => 'R',
        PieceType.Queen => 'Q',
        PieceType.King => 'K',
        _ => '?'
    };

    /// <summary>
    /// Standard Perft count used to verify move generation accuracy.
    /// </summary>
    public long Perft(int depth)
    {
        if (depth == 0) return 1;
        var moves = GenerateLegalMoves();
        if (depth == 1) return moves.Count;
        long total = 0;
        foreach (var move in moves)
        {
            var undo = MakeMoveUnchecked(move);
            total += Perft(depth - 1);
            UnmakeMove(move, undo);
        }
        return total;
    }
}
