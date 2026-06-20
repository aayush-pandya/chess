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
    public long cutoffs;
    public long numPositionsEvaluated;

    public double captureDifferenceMultiplier;
    public int recaptureBonus;
    public int checkBonus;

	public ChessBot(Board boardClass_, int pieceColor_ = Black)
	{
		pieceColor = pieceColor_;
        boardClass = boardClass_;

        numPositionsEvaluated = 0;

        // tuning values
        captureDifferenceMultiplier = 1.25;
        recaptureBonus = 30;
        checkBonus = 75;
	}

    public double GetValue(int pieceType)
    {
        switch (pieceType)
        {
            case Pawn: return 1;
            case Knight: return 3;
            case Bishop: return 3.15;
            case Rook: return 5;
            case Queen: return 9;
            default: return 0;
        }
    }

    public long GetNumPositionsLastEvaluated()
    {
        return numPositionsEvaluated;
    }

    ////////////////////////////////////////////////

	public Move SelectMove()
	{
        numPositionsEvaluated = 0;
		List<Move> legalMoves = GenerateAllLegalMoves(boardClass, pieceColor);
        legalMoves = OrderMoves(legalMoves);

        Move bestMove = legalMoves[0];
        double bestEval = pieceColor == White ? -999999 : 999999;

        double alpha = -999999;
        double beta = 999999;

        foreach (Move move in legalMoves)
        {
            boardClass.MakeMove(move);
            double eval = Minimax(5, alpha, beta);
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
            else
            {
                if (eval < bestEval)
                {
                    bestMove = move;
                    bestEval = eval;
                }
                beta = Math.Min(beta, bestEval);
            }

            if (beta <= alpha) {
                cutoffs++;
                break;
            }
        }
        
		return bestMove;
	}

    public double EvaluateBoard()
    {
        numPositionsEvaluated++;

        double whiteOpening = 0;
        double whiteEndgame = 0;
        double blackOpening = 0;
        double blackEndgame = 0;

        int gameProgression = 0;

        for (int i = 0; i < 64; i++)
        {
            int piece = boardClass.GetPiece(i);
            if (GetPieceType(piece) == emptySquare) continue;

            int pieceType = GetPieceType(piece);
            int pieceColor = GetPieceColor(piece);
            double pieceValue = GetValue(pieceType);

            switch (pieceType)
            {
                case Knight: case Bishop: gameProgression += 1; break;
                case Rook: gameProgression += 2; break;
                case Queen: gameProgression += 4; break;
            }

            if (pieceColor == White)
            {
                switch (pieceType)
                {
                    case Pawn: 
                        whiteOpening += wpStartingTable[i] / 100.0; whiteEndgame += wpEndgameTable[i] / 100.0; break;
                    case Knight: 
                        whiteOpening += wnStartingTable[i] / 100.0; whiteEndgame += nEndgameTable[i] / 100.0; break;
                    case Bishop: 
                        whiteOpening += wbStartingTable[i] / 100.0; whiteEndgame += bEndgameTable[i] / 100.0; break;
                    case Rook: 
                        whiteOpening += wrStartingTable[i] / 100.0; whiteEndgame += rEndgameTable[i] / 100.0; break;
                    case Queen: 
                        whiteOpening += wqStartingTable[i] / 100.0; whiteEndgame += qEndgameTable[i] / 100.0; break;
                    case King: 
                        whiteOpening += wkStartingTable[i] / 100.0; whiteEndgame += wkEndgameTable[i] / 100.0; break;
                }

                whiteOpening += pieceValue;
                whiteEndgame += pieceValue;
            }
            else
            {
                switch (pieceType)
                {
                    case Pawn: 
                        blackOpening += bpStartingTable[i] / 100.0; blackEndgame += bpEndgameTable[i] / 100.0; break;
                    case Knight: 
                        blackOpening += bnStartingTable[i] / 100.0; blackEndgame += nEndgameTable[i] / 100.0; break;
                    case Bishop: 
                        blackOpening += bbStartingTable[i] / 100.0; blackEndgame += bEndgameTable[i] / 100.0; break;
                    case Rook: 
                        blackOpening += brStartingTable[i] / 100.0; blackEndgame += rEndgameTable[i] / 100.0; break;
                    case Queen: 
                        blackOpening += bqStartingTable[i] / 100.0; blackEndgame += qEndgameTable[i] / 100.0; break;
                    case King: 
                        blackOpening += bkStartingTable[i] / 100.0; blackEndgame += bkEndgameTable[i] / 100.0; break;
                }

                blackOpening += pieceValue;
                blackEndgame += pieceValue;
            }
        }

        if (gameProgression > 24) gameProgression = 24;

        return (((whiteOpening - blackOpening) * gameProgression) 
            + ((whiteEndgame - blackEndgame) * (24 - gameProgression))) / 24.0;
    }

    public List<Move> OrderMoves(List<Move> moves)
    {
        var moveScores = new double[moves.Count];

        for (int i = 0; i < moveScores.Length; i++)
        {
            double moveScore = 0;
            int piece = boardClass.GetPiece(moves[i].startingSquare);
            int pieceType = GetPieceType(piece);
            int pieceColor = GetPieceColor(piece);
            int captureType = GetPieceType(piece);

            // captures
            if (captureType != emptySquare || (piece & 32) == isEnpassantSquare)
            {
                moveScore = (10 * GetValue(captureType) - GetValue(pieceType)) * captureDifferenceMultiplier;
            }

            // recpatures
            if (moves[i].targetSquare == Board.moveHistory.Peek().targetSquare)
            {
                moveScore += recaptureBonus;
            }

            // // checks
            // boardClass.MakeMove(moves[i]);
            // if (IsInCheck(boardClass, pieceColor ^ 24))
            // {
            //     moveScore += checkBonus;
            // }
            // boardClass.UndoMove();
            
            // promotions
            if (pieceType == Pawn)
            {
                if (moves[i].promotionPieceType != 0)
                {
                    moveScore += GetValue(moves[i].promotionPieceType);
                }
            }

            // moving to a spot with a pawn on it
            var neighbors = GetSurroundingIndicies(moves[i].targetSquare);
            if (pieceColor == White)
            {
                if ((neighbors[0] != -1) 
                    && GetPieceType(boardClass.GetPiece(neighbors[0])) == Pawn 
                    && GetPieceColor(boardClass.GetPiece(neighbors[0])) != pieceColor)
                    moveScore -= GetValue(pieceType);
                else if ((neighbors[2] != -1) 
                    && GetPieceType(boardClass.GetPiece(neighbors[2])) == Pawn 
                    && GetPieceColor(boardClass.GetPiece(neighbors[2])) != pieceColor)
                    moveScore -= GetValue(pieceType);
            }
            else
            {
                if ((neighbors[6] != -1) 
                    && GetPieceType(boardClass.GetPiece(neighbors[6])) == Pawn 
                    && GetPieceColor(boardClass.GetPiece(neighbors[6])) != pieceColor)
                    moveScore -= GetValue(pieceType);
                else if ((neighbors[8] != -1) 
                    && GetPieceType(boardClass.GetPiece(neighbors[8])) == Pawn 
                    && GetPieceColor(boardClass.GetPiece(neighbors[8])) != pieceColor)
                    moveScore -= GetValue(pieceType);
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
        if (depth == 0) {return EvaluateBoard();}

        int nextTurn = Board.nextTurn;

        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, nextTurn);

        if (legalMoves.Count == 0)
        {
            GameEnd outcome = DetermineOutcome(boardClass, nextTurn);

            if (outcome == Checkmate)
            {
                if (nextTurn == White)
                    return -999999 - depth;
                
                return 999999 + depth;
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
                if (beta <= alpha) 
                {
                    cutoffs++;
                    break;
                }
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
                if (beta <= alpha) 
                {
                    cutoffs++;
                    break;
                }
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
