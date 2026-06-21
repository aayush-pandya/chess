using System;
using Chess;

using static Chess.Bot.SquareTables;
using static Chess.Square;
using static Chess.Piece;
using static Chess.LegalityChecker;

namespace Chess.Bot;


public class Evaluation {
    Board boardClass;
    public long numPositionsEvaluated;

    public Evaluation(Board boardClass_) {
        boardClass = boardClass_;
        numPositionsEvaluated = 0;
    }

    public long GetNumPositionsLastEvaluated() {
        return numPositionsEvaluated;
    }

    public void ResetNumPositionsEvaluated() {
        numPositionsEvaluated = 0;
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

    public int EvaluateBoard() {
        numPositionsEvaluated++;

        int whiteOpening = 0;
        int whiteEndgame = 0;
        int blackOpening = 0;
        int blackEndgame = 0;

        int whiteKingPos = -1;
        int blackKingPos = -1;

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
                        whiteOpening += wkStartingTable[i]; whiteEndgame += wkEndgameTable[i]; 
                        whiteKingPos = i;
                        break;
                }

                whiteOpening += (2 * pieceValue);
                whiteEndgame += (2 * pieceValue);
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
                        blackOpening += bkStartingTable[i]; blackEndgame += bkEndgameTable[i];
                        blackKingPos = i;
                        break;
                }

                blackOpening += (2 * pieceValue);
                blackEndgame += (2 * pieceValue);
            }
        }

        int endgameDifference = whiteEndgame - blackEndgame;
        if (endgameDifference >= 250) whiteEndgame += GetKingPosScore(whiteKingPos, blackKingPos);
        if (endgameDifference <= -250) blackEndgame += GetKingPosScore(blackKingPos, whiteKingPos);

        if (gameProgression > 24) gameProgression = 24;

        int totalEval = (int)((
                ((whiteOpening - blackOpening) * gameProgression)
                + ((whiteEndgame - blackEndgame) * (24 - gameProgression))
                ) / 24.0);

        return Board.nextTurn == White ? totalEval : -totalEval;
    }

    public int GetKingPosScore(int selfPos, int oppPos) {
        int oppFile = GetFileIndex(oppPos); // x
        int oppRank = GetRankIndex(oppPos); // y

        int kingDistance = GetManhattanDistance(selfPos, oppPos); // test to see if chebyshev is better
        int oppDistToCenter = Math.Max(3 - oppFile, oppFile - 4) + Math.Max(3 - oppRank, oppRank - 4);

        return (oppDistToCenter * 100) + ((14 - kingDistance) * 75);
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

