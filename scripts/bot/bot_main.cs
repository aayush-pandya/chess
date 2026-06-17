using System;
using System.Collections.Generic;
using Chess;

using static Chess.LegalityChecker;
using static Chess.Piece;
using static Chess.GameEnd;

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
        int bestEval = pieceColor == White ? -999999 : 999999;

        int alpha = -999999;
        int beta = 999999;


        foreach (Move move in legalMoves)
        {
            boardClass.MakeMove(move);
            int eval = Minimax(3, alpha, beta);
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

    public int EvaluateBoard()
    {
        int whiteTotal = 
            (1 * boardClass.GetNumPiece(Pawn, White)) + 
            (3 * boardClass.GetNumPiece(Knight, White)) + 
            (3 * boardClass.GetNumPiece(Bishop, White)) + 
            (5 * boardClass.GetNumPiece(Rook, White)) + 
            (9 * boardClass.GetNumPiece(Queen, White));
        
        int blackTotal = 
            (1 * boardClass.GetNumPiece(Pawn, Black)) + 
            (3 * boardClass.GetNumPiece(Knight, Black)) + 
            (3 * boardClass.GetNumPiece(Bishop, Black)) + 
            (5 * boardClass.GetNumPiece(Rook, Black)) + 
            (9 * boardClass.GetNumPiece(Queen, Black));

        // GameEnd whiteOutcome = DetermineOutcome(boardClass, White);
        // GameEnd blackOutcome = DetermineOutcome(boardClass, Black);

        // if (whiteOutcome == Checkmate) return -999999;
        // else if (blackOutcome == Checkmate) return 999999;
        // else if (whiteOutcome == Stalemate || blackOutcome == Stalemate) return 0;

        int eval = whiteTotal - blackTotal;
        return eval;
    }

    public int Minimax(int depth, int alpha, int beta)
    {
        if (depth == 0 || IsGameOver(boardClass))
        {
            return EvaluateBoard();
        }

        if (Board.nextTurn == White)
        {
            int maxEval = -999999;
            foreach (Move move in GenerateAllLegalMoves(boardClass, White))
            {
                boardClass.MakeMove(move);
                int eval = Minimax(depth - 1, alpha, beta);
                boardClass.UndoMove();
                maxEval = Math.Max(maxEval, eval);
                alpha = Math.Max(alpha, eval);
                if (beta <= alpha) break;
            }
            return maxEval;
        }
        else
        {
            int minEval = 999999;
            foreach (Move move in GenerateAllLegalMoves(boardClass, Black))
            {
                boardClass.MakeMove(move);
                int eval = Minimax(depth - 1, alpha, beta);
                boardClass.UndoMove();
                minEval = Math.Min(minEval, eval);
                beta = Math.Min(beta, eval);
                if (beta <= alpha) break;
            }
            return minEval;
        }
    }
}
