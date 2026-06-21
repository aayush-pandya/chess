using System;
using System.Collections.Generic;
using Chess;

using static Chess.LegalityChecker;
using static Chess.Piece;
using static Chess.GameEnd;
using static Chess.Bot.SquareTables;
using static Chess.Square;

namespace Chess.Bot;

public class ChessBot {
    public int pieceColor;
    public Board boardClass;
    public long numPositionsEvaluated;

    public int captureDifferenceMultiplier;
    public int recaptureBonus;
    public int checkBonus;

    public static int posInf = 999999;
    public static int negInf = -999999;

    public int maxDepth;

    public ChessBot(Board boardClass_, int pieceColor_ = Black) {
        pieceColor = pieceColor_;
        boardClass = boardClass_;

        numPositionsEvaluated = 0;

        // tuning values
        captureDifferenceMultiplier = 2;
        recaptureBonus = 30;
        checkBonus = 75;
    }

    public int GetValue(int pieceType) {
        switch (pieceType) {
            case Pawn: return 100;
            case Knight: return 300;
            case Bishop: return 315;
            case Rook: return 500;
            case Queen: return 900;
            default: return 0;
        }
    }

    public long GetNumPositionsLastEvaluated() {
        return numPositionsEvaluated;
    }

    ////////////////////////////////////////////////

    public Move SelectMove() {
        numPositionsEvaluated = 0;
        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, pieceColor);
        legalMoves = OrderMoves(legalMoves);

        Move bestMove = legalMoves[0];
        int bestEval = pieceColor == White ? negInf : posInf;

        int alpha = negInf;
        int beta = posInf;

        foreach (Move move in legalMoves) {
            boardClass.MakeMove(move);
            int eval = Minimax(4, alpha, beta);
            boardClass.UndoMove();

            if (pieceColor == White) {
                if (eval > bestEval) {
                    bestMove = move;
                    bestEval = eval;
                }
                alpha = Math.Max(alpha, bestEval);
            }
            else {
                if (eval < bestEval) {
                    bestMove = move;
                    bestEval = eval;
                }
                beta = Math.Min(beta, bestEval);
            }

            if (beta <= alpha) {
                break;
            }
        }

        return bestMove;
    }

    public int EvaluateBoard() {
        numPositionsEvaluated++;

        int whiteOpening = 0;
        int whiteEndgame = 0;
        int blackOpening = 0;
        int blackEndgame = 0;

        int gameProgression = 0;

        for (int i = 0; i < 64; i++) {
            int piece = boardClass.GetPiece(i);
            if (GetPieceType(piece) == emptySquare) continue;

            int pieceType = GetPieceType(piece);
            int pieceColor = GetPieceColor(piece);
            int pieceValue = GetValue(pieceType);

            switch (pieceType) {
                case Knight: case Bishop: gameProgression += 1; break;
                case Rook: gameProgression += 2; break;
                case Queen: gameProgression += 4; break;
            }

            if (pieceColor == White) {
                switch (pieceType) {
                    case Pawn:
                        whiteOpening += wpStartingTable[i]; whiteEndgame += wpEndgameTable[i]; break;
                    case Knight:
                        whiteOpening += wnStartingTable[i]; whiteEndgame += nEndgameTable[i]; break;
                    case Bishop:
                        whiteOpening += wbStartingTable[i]; whiteEndgame += bEndgameTable[i]; break;
                    case Rook:
                        whiteOpening += wrStartingTable[i]; whiteEndgame += rEndgameTable[i]; break;
                    case Queen:
                        whiteOpening += wqStartingTable[i]; whiteEndgame += qEndgameTable[i]; break;
                    case King:
                        whiteOpening += wkStartingTable[i]; whiteEndgame += wkEndgameTable[i]; break;
                }

                whiteOpening += pieceValue;
                whiteEndgame += pieceValue;
            }
            else {
                switch (pieceType) {
                    case Pawn:
                        blackOpening += bpStartingTable[i]; blackEndgame += bpEndgameTable[i]; break;
                    case Knight:
                        blackOpening += bnStartingTable[i]; blackEndgame += nEndgameTable[i]; break;
                    case Bishop:
                        blackOpening += bbStartingTable[i]; blackEndgame += bEndgameTable[i]; break;
                    case Rook:
                        blackOpening += brStartingTable[i]; blackEndgame += rEndgameTable[i]; break;
                    case Queen:
                        blackOpening += bqStartingTable[i]; blackEndgame += qEndgameTable[i]; break;
                    case King:
                        blackOpening += bkStartingTable[i]; blackEndgame += bkEndgameTable[i]; break;
                }

                blackOpening += pieceValue;
                blackEndgame += pieceValue;
            }
        }

        if (gameProgression > 24) gameProgression = 24;

        return (int)((((whiteOpening - blackOpening) * gameProgression)
            + ((whiteEndgame - blackEndgame) * (24 - gameProgression))) / 24.0);
    }

    public List<Move> OrderMoves(List<Move> moves) {
        var moveScores = new int[moves.Count];

        for (int i = 0; i < moveScores.Length; i++) {
            int moveScore = 0;
            int piece = boardClass.GetPiece(moves[i].startingSquare);
            int pieceType = GetPieceType(piece);
            int pieceColor = GetPieceColor(piece);
            int captureType = GetPieceType(boardClass.GetPiece(moves[i].targetSquare));

            // captures
            if (captureType != emptySquare || (piece & 32) == isEnpassantSquare) {
                moveScore = ((10 * GetValue(captureType)) - GetValue(pieceType)) * captureDifferenceMultiplier;
            }

            // recpatures
            if (moves[i].targetSquare == Board.moveHistory.Peek().targetSquare) {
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
            if (pieceType == Pawn) {
                if (moves[i].promotionPieceType != 0) {
                    moveScore += GetValue(moves[i].promotionPieceType);
                }
            }

            // moving to a spot with a pawn on it
            var neighbors = GetSurroundingIndicies(moves[i].targetSquare);
            if (pieceColor == White) {
                if ((neighbors[0] != -1)
                    && GetPieceType(boardClass.GetPiece(neighbors[0])) == Pawn
                    && GetPieceColor(boardClass.GetPiece(neighbors[0])) != pieceColor)
                    moveScore -= GetValue(pieceType);
                else if ((neighbors[2] != -1)
                    && GetPieceType(boardClass.GetPiece(neighbors[2])) == Pawn
                    && GetPieceColor(boardClass.GetPiece(neighbors[2])) != pieceColor)
                    moveScore -= GetValue(pieceType);
            }
            else {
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
        for (int i = 0; i < moves.Count - 1; i++) {
            for (int j = i + 1; j > 0; j--) {
                if (moveScores[j - 1] < moveScores[j]) {
                    (moves[j], moves[j - 1]) = (moves[j - 1], moves[j]);
                    (moveScores[j], moveScores[j - 1]) = (moveScores[j - 1], moveScores[j]);
                }
            }
        }

        return moves;
    }

    public int Minimax(int depth, int alpha, int beta) {
        int nextTurn = Board.nextTurn;
        if (depth == 0) return QuiescenceSearch(alpha, beta);

        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, nextTurn);

        //Console.WriteLine("\n\nnum legal moves: " + legalMoves.Count + " depth: " + depth);
        //Console.WriteLine("starting square: " )

        if (legalMoves.Count == 0) {
            GameEnd outcome = DetermineOutcome(boardClass, nextTurn);
            //Console.WriteLine("0 legal moves for");
            //Console.WriteLine(nextTurn == White ? "White" : "Black");

            if (outcome == Checkmate) {
                //Console.WriteLine("it is checkmate");
                if (nextTurn == White)
                    return -500000 + depth;

                return 500000 - depth;
            }

            return 0; // stalemated
        }

        legalMoves = OrderMoves(legalMoves);

        if (nextTurn == White) {
            int maxEval = negInf;
            foreach (Move move in legalMoves) {
                boardClass.MakeMove(move);
                int eval = Minimax(depth - 1, alpha, beta);
                boardClass.UndoMove();

                maxEval = Math.Max(maxEval, eval);
                alpha = Math.Max(alpha, eval);
                if (beta <= alpha) {
                    break;
                }
            }
            return maxEval;
        }
        else {
            int minEval = posInf;
            foreach (Move move in legalMoves) {
                boardClass.MakeMove(move);
                int eval = Minimax(depth - 1, alpha, beta);
                boardClass.UndoMove();
                minEval = Math.Min(minEval, eval);
                beta = Math.Min(beta, eval);
                if (beta <= alpha) {
                    break;
                }
            }
            return minEval;
        }
    }

    public int QuiescenceSearch(int alpha, int beta) {
        int currentEvaluation = EvaluateBoard();

        // too good of a position, opponent would not go here
        if (currentEvaluation >= beta) return beta;
        // can force a better position, so update best possible position to force
        alpha = Math.Max(alpha, currentEvaluation);

        var legalCaptures = OrderMoves(GenerateAllLegalMoves(boardClass, Board.nextTurn, onlyCaptures: true));
        foreach (Move move in legalCaptures) {
            boardClass.MakeMove(move);
            currentEvaluation = -QuiescenceSearch(-beta, -alpha);
            boardClass.UndoMove();

            // exact same as a few lines above
            if (currentEvaluation >= beta) return beta;
            alpha = Math.Max(alpha, currentEvaluation);
        }

        return alpha; // best possible eval to force
    }
}

public static class SquareTables {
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
