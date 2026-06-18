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

	public ChessBot(Board boardClass_, int pieceColor_ = Black)
	{
		pieceColor = pieceColor_;
        boardClass = boardClass_;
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
            double eval = Minimax(3, alpha, beta);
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

    public double EvaluateBoard()
    {
        double whiteTotal = 
            (1 * boardClass.GetNumPiece(Pawn, White)) + 
            (3 * boardClass.GetNumPiece(Knight, White)) + 
            (3 * boardClass.GetNumPiece(Bishop, White)) + 
            (5 * boardClass.GetNumPiece(Rook, White)) + 
            (9 * boardClass.GetNumPiece(Queen, White));
        
        double blackTotal = 
            (1 * boardClass.GetNumPiece(Pawn, Black)) + 
            (3 * boardClass.GetNumPiece(Knight, Black)) + 
            (3 * boardClass.GetNumPiece(Bishop, Black)) + 
            (5 * boardClass.GetNumPiece(Rook, Black)) + 
            (9 * boardClass.GetNumPiece(Queen, Black));

        for (int i = 0; i < 64; i++)
        {
            int piece = boardClass.GetPiece(i);

            if (GetPieceColor(piece) == White)
            {
                switch (GetPieceType(piece))
                {
                    case Pawn: whiteTotal += wpStartingTable[i] / 100.0; break;
                    case Knight: whiteTotal += wnStartingTable[i] / 100.0; break;
                    case Bishop: whiteTotal += wbStartingTable[i] / 100.0; break;
                    case Rook: whiteTotal += wrStartingTable[i] / 100.0; break;
                    case Queen: whiteTotal += wqStartingTable[i] / 100.0; break;
                    case King: whiteTotal += wkStartingTable[i] / 100.0; break;
                }
            }
            else
            {
                switch (GetPieceType(piece))
                {
                    case Pawn: blackTotal += bpStartingTable[i] / 100.0; break;
                    case Knight: blackTotal += bnStartingTable[i] / 100.0; break;
                    case Bishop: blackTotal += bbStartingTable[i] / 100.0; break;
                    case Rook: blackTotal += brStartingTable[i] / 100.0; break;
                    case Queen: blackTotal += bqStartingTable[i] / 100.0; break;
                    case King: blackTotal += bkStartingTable[i] / 100.0; break;
                }
            }
        }

        GameEnd whiteOutcome = DetermineOutcome(boardClass, White);
        if (whiteOutcome == Checkmate) return -999999;
        if (whiteOutcome == Stalemate) return 0;

        GameEnd blackOutcome = DetermineOutcome(boardClass, Black);
        if (blackOutcome == Checkmate) return 999999;
        if (blackOutcome == Stalemate) return 0;

        return whiteTotal - blackTotal;
    }

    public List<Move> OrderMoves(int pieceColor)
    {
        var unorderedMoves = GenerateAllLegalMoves(boardClass, pieceColor);
        var moves = new List<Move>();

        foreach (Move move in unorderedMoves)
        {
            //if ()
        }

        return moves;
    }

    public double Minimax(int depth, double alpha, double beta)
    {
        if (depth == 0 || IsGameOver(boardClass))
        {
            return EvaluateBoard();
        }

        if (Board.nextTurn == White)
        {
            double maxEval = -999999;
            foreach (Move move in GenerateAllLegalMoves(boardClass, White))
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
            foreach (Move move in GenerateAllLegalMoves(boardClass, Black))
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
}
