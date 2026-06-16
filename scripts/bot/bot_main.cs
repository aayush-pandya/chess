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

        int numLegalMoves = legalMoves.Count;
        Move bestMove = legalMoves[Random.Shared.Next(numLegalMoves)];

        int bestEval = pieceColor == White ? -999999 : 999999;

        foreach (Move move in legalMoves)
        {
            boardClass.MakeMove(move);
            int eval = Minimax(2);
            boardClass.UndoMove();
            
            if ((pieceColor == White && eval > bestEval) || (pieceColor == Black && eval < bestEval))
            {
                bestMove = move;
                bestEval = eval;
            }
        }
        
		return bestMove;
	}

    public int EvaluateBoard()
    {
        // GameEnd whiteOutcome = DetermineOutcome(boardClass, White);
        // GameEnd blackOutcome = DetermineOutcome(boardClass, Black);

        // if (whiteOutcome == Checkmate) return -999999;
        // else if (blackOutcome == Checkmate) return 999999;
        // else if (whiteOutcome == Stalemate || blackOutcome == Stalemate) return 0;
        
        int eval = 0;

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
        
        eval = whiteTotal - blackTotal;

        return eval;
    }

    public int Minimax(int depth)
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
                int eval = Minimax(depth - 1);
                boardClass.UndoMove();
                maxEval = Math.Max(maxEval, eval);
            }
            return maxEval;
        }
        else
        {
            int minEval = 999999;
            foreach (Move move in GenerateAllLegalMoves(boardClass, Black))
            {
                boardClass.MakeMove(move);
                int eval = Minimax(depth - 1);
                boardClass.UndoMove();
                minEval = Math.Min(minEval, eval);
            }
            return minEval;
        }
    }
}
