using System;
using System.Collections.Generic;
using Chess;

using static Chess.LegalityChecker;
using static Chess.Piece;
using static Chess.GameEnd;
using static Chess.Bot.SquareTables;

namespace Chess.Bot;

public class ChessBot
{
	public int pieceColor;
    public Board boardClass;
    public int endgameState = 24;

    public int captureDifferenceMultiplier;

	public ChessBot(Board boardClass_, int pieceColor_ = Black)
	{
		pieceColor = pieceColor_;
        boardClass = boardClass_;

        // tuning values
        captureDifferenceMultiplier = 1;
	}

    public double GetValue(int pieceType)
    {
        switch (pieceType)
        {
            case Pawn: return 1;
            case Knight: return 3;
            case Bishop: return 3.1;
            case Rook: return 5;
            case Queen: return 9;
            default: return 0;
        }
    }

	public Move SelectMove()
	{
		List<Move> legalMoves = GenerateAllLegalMoves(boardClass, pieceColor);

        Move bestMove = legalMoves[Random.Shared.Next(0, legalMoves.Count)];
        double bestEval = pieceColor == White ? -999999 : 999999;

        double alpha = -999999;
        double beta = 999999;

        foreach (Move move in legalMoves)
        {
            boardClass.MakeMove(move);
            double eval = Minimax(4, alpha, beta);
            boardClass.UndoMove();
            
            if (pieceColor == White)
            {
                if (eval > bestEval)
                {
                    bestMove = move;
                    bestEval = eval;
                }
                alpha = Math.Max(alpha, bestEval);
            }
            
            if (pieceColor == Black)
            {
                if (eval < bestEval)
                {
                    bestMove = move;
                    bestEval = eval;
                }
                beta = Math.Min(beta, bestEval);
            }
        }
        
		return bestMove;
	}

    public int CalculateGameProgression()
    {
        int total = 0;

        for (int i = 0; i < 64; i++)
        {
            int piece = boardClass.GetPiece(i);

            switch (GetPieceType(piece))
            {
                case Knight: case Bishop: total += 1; break;
                case Rook: total += 2; break;
                case Queen: total += 4; break;
            }
        }

        return total;
    }

    public double CalculatePieceTable(int index, int gameProgression)
    {
        int piece = boardClass.GetPiece(index);
        double total = 0;

        if (GetPieceColor(piece) == White)
        {
            switch (GetPieceType(piece))
            {
                case Pawn: 
                    return ((wpStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (wpEndgameTable[index] / 100.0 * gameProgression)) / 24;
                case Knight:
                    return ((wnStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (nEndgameTable[index] / 100.0 * gameProgression)) / 24;
                case Bishop:
                    return ((wbStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (bEndgameTable[index] / 100.0 * gameProgression)) / 24;
                case Rook:
                    return ((wrStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (rEndgameTable[index] / 100.0 * gameProgression)) / 24;
                case Queen:
                    return ((wqStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (qEndgameTable[index] / 100.0 * gameProgression)) / 24;
                case King:
                    return ((wkStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (wkEndgameTable[index] / 100.0 * gameProgression)) / 24;
            }
        }
        else
        {
            switch (GetPieceType(piece))
            {
                case Pawn: 
                    return ((bpStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (bpEndgameTable[index] / 100.0 * gameProgression)) / 24;
                case Knight:
                    return ((bnStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (nEndgameTable[index] / 100.0 * gameProgression)) / 24;
                case Bishop:
                    return ((bbStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (bEndgameTable[index] / 100.0 * gameProgression)) / 24;
                case Rook:
                    return ((brStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (rEndgameTable[index] / 100.0 * gameProgression)) / 24;
                case Queen:
                    return ((bqStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (qEndgameTable[index] / 100.0 * gameProgression)) / 24;
                case King:
                    return ((bkStartingTable[index] / 100.0 * (24 - gameProgression)) + 
                        (bkEndgameTable[index] / 100.0 * gameProgression)) / 24;
            }
        }

        return total;
    }

    public double EvaluateBoard()
    {
        
        double whiteTotal = 0;
        double blackTotal = 0;

        int gameProgression = CalculateGameProgression();

        for (int i = 0; i < 64; i++)
        {
            int piece = boardClass.GetPiece(i);

            if (GetPieceType(piece) == emptySquare) continue;

            if (GetPieceColor(piece) == White)
            {
                whiteTotal = GetValue(GetPieceType(piece)) + CalculatePieceTable(i, gameProgression);
            }
            else
            {
                blackTotal = GetValue(GetPieceType(piece)) + CalculatePieceTable(i, gameProgression);
            }
        }

        return whiteTotal - blackTotal;
    }

    public List<Move> OrderMoves(List<Move> moves)
    {
        var moveScores = new double[moves.Count];

        for (int i = 0; i < moveScores.Length; i++)
        {
            double moveScore = 0;
            int pieceType = GetPieceType(boardClass.GetPiece(moves[i].startingSquare));
            int captureType = GetPieceType(boardClass.GetPiece(moves[i].targetSquare));

            if (captureType != emptySquare || (boardClass.GetPiece(moves[i].targetSquare) & 32) == isEnpassantSquare)
            {
                moveScore = (captureType - pieceType) * captureDifferenceMultiplier;
            }
            
            if (pieceType == Pawn)
            {
                if (moves[i].promotionPieceType != 0)
                {
                    moveScore += GetValue(moves[i].promotionPieceType);
                }
            }

            moveScores[i] = moveScore;
        }

        // order moves 
        for (int i = 0; i < moves.Count - 1; i++)
        {
            for (int j = i + 1; j > 0; j--)
            {
                if (moveScores[j - 1] < moveScores[j])
                {
                    (moves[j], moves[j - 1]) = (moves[j - 1], moves[j]);
                    (moveScores[j], moveScores[j - 1]) = (moveScores[j - 1], moveScores[j]);
                }
            }
        }

        return moves;
    }

    public double Minimax(int depth, double alpha, double beta)
    {
        if (depth == 0) return EvaluateBoard();

        int nextTurn = Board.nextTurn;

        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, nextTurn);

        if (legalMoves.Count == 0)
        {
            GameEnd outcome = DetermineOutcome(boardClass, nextTurn);

            if (outcome == Checkmate)
            {
                return (999999 + depth) * (pieceColor == White ? 1 : -1);
            }

            return 0; // stalemated
        }

        legalMoves = OrderMoves(legalMoves);

        if (Board.nextTurn == White)
        {
            double maxEval = -999999;
            foreach (Move move in legalMoves)
            {
                boardClass.MakeMove(move);
                double eval = Minimax(depth - 1, alpha, beta);
                boardClass.UndoMove();
                maxEval = Math.Max(maxEval, eval);
                alpha = Math.Max(alpha, eval);
                if (beta <= alpha) break;
            }
            return maxEval;
        }
        else
        {
            double minEval = 999999;
            foreach (Move move in legalMoves)
            {
                boardClass.MakeMove(move);
                double eval = Minimax(depth - 1, alpha, beta);
                boardClass.UndoMove();
                minEval = Math.Min(minEval, eval);
                beta = Math.Min(beta, eval);
                if (beta <= alpha) break;
            }
            return minEval;
        }
    }
}

public static class SquareTables
{
    public static readonly int[] wpStartingTable =
    {
          0,   0,   0,   0,   0,   0,   0,   0,
         50,  50,  50,  50,  50,  50,  50,  50,
         10,  10,  20,  30,  30,  20,  10,  10,
          5,   5,  10,  25,  25,  10,   5,   5,
          0,   0,   0,  20,  20,   0,   0,   0,
          5,  -5, -10,   0,   0, -10,  -5,   5,
          5,  10,  10, -20, -20,  10,  10,   5,
          0,   0,   0,   0,   0,   0,   0,   0,
    };

    public static readonly int[] wpEndgameTable =
    {
        0,  0,  0,  0,  0,  0,  0,  0,
        80, 80, 80, 80, 80, 80, 80, 80,
        50, 50, 50, 50, 50, 50, 50, 50,
        30, 30, 30, 40, 40, 30, 30, 30,
        20, 20, 20, 30, 30, 20, 20, 20,
        10, 10, 10, 20, 20, 10, 10, 10,
        10, 10, 10,  0,  0, 10, 10, 10,
        0,  0,  0,  0,  0,  0,  0,  0
    };

    public static readonly int[] bpStartingTable =
    {
          0,   0,   0,   0,   0,   0,   0,   0,
          5,  10,  10, -20, -20,  10,  10,   5,
          5,  -5, -10,   0,   0, -10,  -5,   5,
          0,   0,   0,  20,  20,   0,   0,   0,
          5,   5,  10,  25,  25,  10,   5,   5,
         10,  10,  20,  30,  30,  20,  10,  10,
         50,  50,  50,  50,  50,  50,  50,  50,
          0,   0,   0,   0,   0,   0,   0,   0,
    };

    public static readonly int[] bpEndgameTable =
    {
        0,  0,  0,  0,  0,  0,  0,  0,
        10, 10, 10,  0,  0, 10, 10, 10,
        10, 10, 10,  0,  0, 10, 10, 10,
        10, 10, 10, 20, 20, 10, 10, 10,
        20, 20, 20, 30, 30, 20, 20, 20,
        30, 30, 30, 40, 40, 30, 30, 30,
        50, 50, 50, 50, 50, 50, 50, 50,
        80, 80, 80, 80, 80, 80, 80, 80,
        0,  0,  0,  0,  0,  0,  0,  0,
    };

    public static readonly int[] wnStartingTable =
    {
        -50,-40,-30,-30,-30,-30,-40,-50,
        -40,-20,  0,  0,  0,  0,-20,-40,
        -30,  0, 10, 15, 15, 10,  0,-30,
        -30,  5, 15, 20, 20, 15,  5,-30,
        -30,  0, 15, 20, 20, 15,  0,-30,
        -30,  5, 10, 15, 15, 10,  5,-30,
        -40,-20,  0,  5,  5,  0,-20,-40,
        -50,-40,-30,-30,-30,-30,-40,-50
    };

    public static readonly int[] bnStartingTable =
    {
        -50,-40,-30,-30,-30,-30,-40,-50,
        -40,-20,  0,  5,  5,  0,-20,-40,
        -30,  5, 10, 15, 15, 10,  5,-30,
        -30,  0, 15, 20, 20, 15,  0,-30,
        -30,  5, 15, 20, 20, 15,  5,-30,
        -30,  0, 10, 15, 15, 10,  0,-30,
        -40,-20,  0,  0,  0,  0,-20,-40,
        -50,-40,-30,-30,-30,-30,-40,-50
    };

    public static readonly int[] nEndgameTable =
    {
        -50,-40,-30,-30,-30,-30,-40,-50,
        -40,-20,-10,  0,  0,-10,-20,-40,
        -30,-10, 10, 15, 15, 10,-10,-30,
        -30,  0, 15, 20, 20, 15,  0,-30,
        -30,  0, 15, 20, 20, 15,  0,-30,
        -30,-10, 10, 15, 15, 10,-10,-30,
        -40,-20,-10,  0,  0,-10,-20,-40,
        -50,-40,-30,-30,-30,-30,-40,-50
    };

    public static readonly int[] wbStartingTable =
    {
        -20,-10,-10,-10,-10,-10,-10,-20,
        -10,  0,  0,  0,  0,  0,  0,-10,
        -10,  0,  5, 10, 10,  5,  0,-10,
        -10,  5,  5, 10, 10,  5,  5,-10,
        -10,  0, 10, 10, 10, 10,  0,-10,
        -10, 10, 10, 10, 10, 10, 10,-10,
        -10,  5,  0,  0,  0,  0,  5,-10,
        -20,-10,-10,-10,-10,-10,-10,-20
    };

    public static readonly int[] bbStartingTable =
    {
        -20,-10,-10,-10,-10,-10,-10,-20,
        -10,  5,  0,  0,  0,  0,  5,-10,
        -10, 10, 10, 10, 10, 10, 10,-10,
        -10,  0, 10, 10, 10, 10,  0,-10,
        -10,  5,  5, 10, 10,  5,  5,-10,
        -10,  0,  5, 10, 10,  5,  0,-10,
        -10,  0,  0,  0,  0,  0,  0,-10,
        -20,-10,-10,-10,-10,-10,-10,-20,
    };

    public static readonly int[] bEndgameTable =
    {
        -10, -5, -5, -5, -5, -5, -5,-10,
        -5,  0,  5,  5,  5,  5,  0, -5,
        -5,  5, 10, 10, 10, 10,  5, -5,
        -5,  5, 10, 15, 15, 10,  5, -5,
        -5,  5, 10, 15, 15, 10,  5, -5,
        -5,  5, 10, 10, 10, 10,  5, -5,
        -5,  0,  5,  5,  5,  5,  0, -5,
        -10, -5, -5, -5, -5, -5, -5,-10
    };

    public static readonly int[] wrStartingTable =
    {
          0,  0,  0,  0,  0,  0,  0,  0,
        5, 10, 10, 10, 10, 10, 10,  5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        0,  0,  0,  5,  5,  0,  0,  0
    };

    public static readonly int[] brStartingTable =
    {
        0,  0,  0,  5,  5,  0,  0,  0,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        5, 10, 10, 10, 10, 10, 10,  5,
          0,  0,  0,  0,  0,  0,  0,  0,
    };

    public static readonly int[] rEndgameTable =
    {
        0,  5, 10, 15, 15, 10,  5,  0,
        5, 10, 15, 20, 20, 15, 10,  5,
        10, 15, 20, 25, 25, 20, 15, 10,
        10, 15, 20, 25, 25, 20, 15, 10,
        10, 15, 20, 25, 25, 20, 15, 10,
        10, 15, 20, 25, 25, 20, 15, 10,
        5, 10, 15, 20, 20, 15, 10,  5,
        0,  5, 10, 15, 15, 10,  5,  0
    };

    public static readonly int[] wqStartingTable =
    {
        -20,-10,-10, -5, -5,-10,-10,-20,
        -10,  0,  5,  0,  0,  5,  0,-10,
        -10,  5,  5,  5,  5,  5,  5,-10,
        0,  0,  5,  5,  5,  5,  0,  0,
        -5,  0,  5,  5,  5,  5,  0, -5,
        -10,  0,  5,  5,  5,  5,  0,-10,
        -10,  0,  0,  0,  0,  0,  0,-10,
        -20,-10,-10, -5, -5,-10,-10,-20,
    };

    public static readonly int[] bqStartingTable =
    {
        -20,-10,-10, -5, -5,-10,-10,-20,
        -10,  0,  0,  0,  0,  0,  0,-10,
        -10,  0,  5,  5,  5,  5,  0,-10,
        -5,  0,  5,  5,  5,  5,  0, -5,
        0,  0,  5,  5,  5,  5,  0,  0,
        -10,  5,  5,  5,  5,  5,  5,-10,
        -10,  0,  5,  0,  0,  5,  0,-10,
        -20,-10,-10, -5, -5,-10,-10,-20
    };

    public static readonly int[] qEndgameTable =
    {
        -20,-10,-10, -5, -5,-10,-10,-20,
        -10,  0,  0,  0,  0,  0,  0,-10,
        -10,  0,  5,  5,  5,  5,  0,-10,
        -5,  0,  5,  5,  5,  5,  0, -5,
        -5,  0,  5,  5,  5,  5,  0, -5,
        -10,  0,  5,  5,  5,  5,  0,-10,
        -10,  0,  0,  0,  0,  0,  0,-10,
        -20,-10,-10, -5, -5,-10,-10,-20
    };

    public static readonly int[] wkStartingTable =
    {
        -30,-40,-40,-50,-50,-40,-40,-30,
        -30,-40,-40,-50,-50,-40,-40,-30,
        -30,-40,-40,-50,-50,-40,-40,-30,
        -30,-40,-40,-50,-50,-40,-40,-30,
        -20,-30,-30,-40,-40,-30,-30,-20,
        -10,-20,-20,-20,-20,-20,-20,-10,
        20, 20,  0,  0,  0,  0, 20, 20,
        20, 30, 10,  0,  0, 10, 30, 20
    };

    public static readonly int[] wkEndgameTable =
    {
        -50,-40,-30,-20,-20,-30,-40,-50,
        -30,-20,-10,  0,  0,-10,-20,-30,
        -30,-10, 20, 30, 30, 20,-10,-30,
        -30,-10, 30, 40, 40, 30,-10,-30,
        -30,-10, 30, 40, 40, 30,-10,-30,
        -30,-10, 20, 30, 30, 20,-10,-30,
        -30,-30,  0,  0,  0,  0,-30,-30,
        -50,-30,-30,-30,-30,-30,-30,-50
    };

    public static readonly int[] bkStartingTable =
    {
        20, 30, 10,  0,  0, 10, 30, 20,
        20, 20,  0,  0,  0,  0, 20, 20,
        -10,-20,-20,-20,-20,-20,-20,-10,
        -20,-30,-30,-40,-40,-30,-30,-20,
        -30,-40,-40,-50,-50,-40,-40,-30,
        -30,-40,-40,-50,-50,-40,-40,-30,
        -30,-40,-40,-50,-50,-40,-40,-30,
        -30,-40,-40,-50,-50,-40,-40,-30,
    };

    public static readonly int[] bkEndgameTable =
    {
        -50,-30,-30,-30,-30,-30,-30,-50,
        -30,-30,  0,  0,  0,  0,-30,-30,
        -30,-10, 20, 30, 30, 20,-10,-30,
        -30,-10, 30, 40, 40, 30,-10,-30,
        -30,-10, 30, 40, 40, 30,-10,-30,
        -30,-10, 20, 30, 30, 20,-10,-30,
        -30,-20,-10,  0,  0,-10,-20,-30,
        -50,-40,-30,-20,-20,-30,-40,-50,
    };
}
