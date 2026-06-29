using System;

using Chess.Base;

using static Chess.Bot.SquareTables;
using static Chess.Base.Square;
using static Chess.Base.Piece;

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

    public int GetValueOpening(int pieceType) {
        switch (pieceType) {
            case Pawn: return 100;
            case Knight: return 300;
            case Bishop: return 315;
            case Rook: return 500;
            case Queen: return 900;
            default: return 0;
        }
    }

    public int GetValueEndgame(int pieceType) {
        switch (pieceType) {
            case Pawn: return 175;
            case Knight: return 325;
            case Bishop: return 340;
            case Rook: return 700;
            case Queen: return 1000;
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

        int numWhiteBishops = 0;
        int numBlackBishops = 0;
        int numWhiteRooks = 0;
        int numBlackRooks = 0;

        int gameProgression = 0;

        for (int i = 0; i < 64; i++) {
            int piece = boardClass.GetPiece(i);
            if (GetPieceType(piece) == emptySquare) continue;

            int pieceType = GetPieceType(piece);
            int pieceColor = GetPieceColor(piece);
            int pieceValueOpening = GetValueOpening(pieceType);
            int pieceValueEndgame = GetValueOpening(pieceType);

            switch (pieceType) {
                case Knight: case Bishop: gameProgression += 1; break;
                case Rook: gameProgression += 2; break;
                case Queen: gameProgression += 4; break;
            }

            if (pieceColor == White) {
                switch (pieceType) {
                    case Pawn:
                        whiteOpening += wpStartingTable[i]; 
                        whiteEndgame += wpEndgameTable[i]; 
                        // if (GetRankIndex(i) > 1 && GetPieceType(boardClass.GetPiece(i - 8)) == Pawn) {
                        //     pieceValueOpening -= 50;
                        //     pieceValueEndgame -= 50;
                        // }
                        // else if (GetRankIndex(i) > 2 && GetPieceType(boardClass.GetPiece(i - 16)) == Pawn) {
                        //     pieceValueOpening -= 80;
                        //     pieceValueEndgame -= 80;
                        // }
                        break;
                    case Knight:
                        whiteOpening += wnStartingTable[i];
                        whiteEndgame += nEndgameTable[i];
                        break;
                    case Bishop:
                        whiteOpening += wbStartingTable[i];
                        whiteEndgame += bEndgameTable[i];
                        numWhiteBishops++;
                        break;
                    case Rook:
                        whiteOpening += wrStartingTable[i];
                        whiteEndgame += rEndgameTable[i];
                        numWhiteRooks++;
                        break;
                    case Queen:
                        whiteOpening += wqStartingTable[i];
                        whiteEndgame += qEndgameTable[i];
                        break;
                    case King:
                        whiteOpening += wkStartingTable[i];
                        whiteEndgame += wkEndgameTable[i];
                        whiteKingPos = i;
                        break;
                }

                whiteOpening += 2 * pieceValueOpening;
                whiteEndgame += 2 * pieceValueEndgame;
            }
            else {
                switch (pieceType) {
                    case Pawn:
                        blackOpening += bpStartingTable[i];
                        blackEndgame += bpEndgameTable[i];
                        // if (GetRankIndex(i) < 6 && GetPieceType(boardClass.GetPiece(i + 8)) == Pawn) {
                        //     pieceValueOpening -= 50;
                        //     pieceValueEndgame -= 50;
                        // }
                        // else if (GetRankIndex(i) < 5 && GetPieceType(boardClass.GetPiece(i + 16)) == Pawn) {
                        //     pieceValueOpening -= 75;
                        //     pieceValueEndgame -= 75;
                        // }
                        break;
                    case Knight:
                        blackOpening += bnStartingTable[i];
                        blackEndgame += nEndgameTable[i];
                        break;
                    case Bishop:
                        blackOpening += bbStartingTable[i];
                        blackEndgame += bEndgameTable[i];
                        numBlackBishops++;
                        break;
                    case Rook:
                        blackOpening += brStartingTable[i];
                        blackEndgame += rEndgameTable[i];
                        numBlackRooks++;
                        break;
                    case Queen:
                        blackOpening += bqStartingTable[i];
                        blackEndgame += qEndgameTable[i];
                        break;
                    case King:
                        blackOpening += bkStartingTable[i];
                        blackEndgame += bkEndgameTable[i];
                        blackKingPos = i;
                        break;
                }

                blackOpening += 2 * pieceValueOpening;
                blackEndgame += 2 * pieceValueEndgame;
            }
        }

        // // bishop pairs
        // if (numWhiteBishops == 2) whiteEndgame += 35;
        // if (numBlackBishops == 2) blackEndgame += 35;

        // // rook pairs
        // if (numWhiteBishops == 2) whiteEndgame += 50;
        // if (numBlackBishops == 2) blackEndgame += 50;

        int endgameDifference = whiteEndgame - blackEndgame;
        if (endgameDifference >= 300) whiteEndgame += GetKingPosScore(whiteKingPos, blackKingPos);
        if (endgameDifference <= -300) blackEndgame += GetKingPosScore(blackKingPos, whiteKingPos);

        if (gameProgression > 24) gameProgression = 24;

        int totalEval = (int)((
            ((whiteOpening - blackOpening) * gameProgression)
            + ((whiteEndgame - blackEndgame) * (24 - gameProgression))
            ) / 24.0
        );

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
