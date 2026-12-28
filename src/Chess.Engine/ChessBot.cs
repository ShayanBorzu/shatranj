namespace Chess.Engine;

/// <summary>
/// Fast, stateless negamax + alpha-beta chess bot designed to run within a tight CPU budget
/// so it never starves web worker threads.
/// </summary>
public static class ChessBot
{
    private const int MateScore = 100_000;

    private static readonly int[] PieceValues = [0, 100, 320, 330, 500, 900, 20_000];

    // Piece-square tables indexed from White's perspective (rank 0 = rank 1, rank 7 = rank 8)
    private static readonly int[] PawnTable =
    [
         0,  0,  0,  0,  0,  0,  0,  0,
         5, 10, 10,-20,-20, 10, 10,  5,
         5, -5,-10,  0,  0,-10, -5,  5,
         0,  0,  0, 20, 20,  0,  0,  0,
         5,  5, 10, 25, 25, 10,  5,  5,
        10, 10, 20, 30, 30, 20, 10, 10,
        50, 50, 50, 50, 50, 50, 50, 50,
         0,  0,  0,  0,  0,  0,  0,  0
    ];

    private static readonly int[] KnightTable =
    [
        -50,-40,-30,-30,-30,-30,-40,-50,
        -40,-20,  0,  5,  5,  0,-20,-40,
        -30,  5, 10, 15, 15, 10,  5,-30,
        -30,  0, 15, 20, 20, 15,  0,-30,
        -30,  5, 15, 20, 20, 15,  5,-30,
        -30,  0, 10, 15, 15, 10,  0,-30,
        -40,-20,  0,  0,  0,  0,-20,-40,
        -50,-40,-30,-30,-30,-30,-40,-50
    ];

    private static readonly int[] BishopTable =
    [
        -20,-10,-10,-10,-10,-10,-10,-20,
        -10,  5,  0,  0,  0,  0,  5,-10,
        -10, 10, 10, 10, 10, 10, 10,-10,
        -10,  0, 10, 10, 10, 10,  0,-10,
        -10,  5,  5, 10, 10,  5,  5,-10,
        -10,  0,  5, 10, 10,  5,  0,-10,
        -10,  0,  0,  0,  0,  0,  0,-10,
        -20,-10,-10,-10,-10,-10,-10,-20
    ];

    private static readonly int[] RookTable =
    [
          0,  0,  0,  5,  5,  0,  0,  0,
         -5,  0,  0,  0,  0,  0,  0, -5,
         -5,  0,  0,  0,  0,  0,  0, -5,
         -5,  0,  0,  0,  0,  0,  0, -5,
         -5,  0,  0,  0,  0,  0,  0, -5,
         -5,  0,  0,  0,  0,  0,  0, -5,
          5, 10, 10, 10, 10, 10, 10,  5,
          0,  0,  0,  0,  0,  0,  0,  0
    ];

    private static readonly int[] QueenTable =
    [
        -20,-10,-10, -5, -5,-10,-10,-20,
        -10,  0,  5,  0,  0,  0,  0,-10,
        -10,  5,  5,  5,  5,  5,  0,-10,
          0,  0,  5,  5,  5,  5,  0, -5,
         -5,  0,  5,  5,  5,  5,  0, -5,
        -10,  0,  5,  5,  5,  5,  0,-10,
        -10,  0,  0,  0,  0,  0,  0,-10,
        -20,-10,-10, -5, -5,-10,-10,-20
    ];

    private static readonly int[] KingTable =
    [
         20, 30, 10,  0,  0, 10, 30, 20,
         20, 20,  0,  0,  0,  0, 20, 20,
        -10,-20,-20,-20,-20,-20,-20,-10,
        -20,-30,-30,-40,-40,-30,-30,-20,
        -30,-40,-40,-50,-50,-40,-40,-30,
        -30,-40,-40,-50,-50,-40,-40,-30,
        -30,-40,-40,-50,-50,-40,-40,-30,
        -30,-40,-40,-50,-50,-40,-40,-30
    ];

    public static Move? ChooseMove(ChessBoard sourceBoard, int difficulty = 2)
    {
        var board = sourceBoard.Clone();
        var moves = board.GenerateLegalMoves();
        if (moves.Count == 0) return null;
        if (moves.Count == 1) return moves[0];

        int depth = Math.Clamp(difficulty, 1, 3) switch
        {
            1 => 1,
            2 => 2,
            _ => 3
        };

        OrderMoves(board, moves);

        int bestScore = int.MinValue + 1;
        var bestMoves = new List<Move>(4);
        int nodeBudget = depth >= 3 ? 30_000 : 10_000;
        int nodes = 0;

        foreach (var move in moves)
        {
            var undo = board.MakeMoveUnchecked(move);
            int score = -Negamax(board, depth - 1, -MateScore, MateScore, ref nodes, nodeBudget);
            board.UnmakeMove(move, undo);

            if (score > bestScore)
            {
                bestScore = score;
                bestMoves.Clear();
                bestMoves.Add(move);
            }
            else if (score >= bestScore - (difficulty == 1 ? 35 : 5))
            {
                bestMoves.Add(move);
            }
        }

        return bestMoves[Random.Shared.Next(bestMoves.Count)];
    }

    private static int Negamax(ChessBoard board, int depth, int alpha, int beta, ref int nodes, int budget)
    {
        nodes++;
        if (depth == 0 || nodes >= budget)
            return Evaluate(board);

        var moves = board.GenerateLegalMoves();
        if (moves.Count == 0)
        {
            return board.IsKingInCheck(board.SideToMove)
                ? -(MateScore - (10 - depth))
                : 0;
        }

        OrderMoves(board, moves);

        int best = int.MinValue + 1;
        foreach (var move in moves)
        {
            var undo = board.MakeMoveUnchecked(move);
            int score = -Negamax(board, depth - 1, -beta, -alpha, ref nodes, budget);
            board.UnmakeMove(move, undo);

            if (score > best) best = score;
            if (score > alpha) alpha = score;
            if (alpha >= beta) break;
        }

        return best;
    }

    private static void OrderMoves(ChessBoard board, List<Move> moves)
    {
        moves.Sort((a, b) => MoveScore(board, b).CompareTo(MoveScore(board, a)));
    }

    private static int MoveScore(ChessBoard board, Move move)
    {
        int score = 0;
        var victim = board[move.To];
        if (!victim.IsEmpty)
        {
            var attacker = board[move.From];
            score += 10 * PieceValues[(int)victim.Type] - PieceValues[(int)attacker.Type];
        }
        if (move.Promotion != PieceType.None)
            score += PieceValues[(int)move.Promotion];
        if (move.IsCastle)
            score += 60;
        return score;
    }

    private static int Evaluate(ChessBoard board)
    {
        int whiteScore = 0;
        int blackScore = 0;

        for (int sq = 0; sq < 64; sq++)
        {
            var p = board[sq];
            if (p.IsEmpty) continue;

            int file = Square.FileOf(sq);
            int rank = Square.RankOf(sq);
            int pstIdx = p.Color == PieceColor.White ? sq : Square.FromCoords(file, 7 - rank);

            int val = PieceValues[(int)p.Type] + p.Type switch
            {
                PieceType.Pawn => PawnTable[pstIdx],
                PieceType.Knight => KnightTable[pstIdx],
                PieceType.Bishop => BishopTable[pstIdx],
                PieceType.Rook => RookTable[pstIdx],
                PieceType.Queen => QueenTable[pstIdx],
                PieceType.King => KingTable[pstIdx],
                _ => 0
            };

            if (p.Color == PieceColor.White) whiteScore += val;
            else blackScore += val;
        }

        int diff = whiteScore - blackScore;
        return board.SideToMove == PieceColor.White ? diff : -diff;
    }
}
