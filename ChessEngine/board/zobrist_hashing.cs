using System;

using Chess;

using static Chess.Base.Piece;
using static Chess.Base.Square;

namespace Chess.Base;

public static class ZobristHash {
    public static ulong[,,] squareHashes = new ulong[64, 6, 2];
    public static ulong[] castlingAvailabilityHashes = new ulong[4];
    public static ulong[] enpassantFileHashes = new ulong[8]; // just dont xor if no enpassant
    public static ulong nextTurnHash;

    static ZobristHash() {
        GenerateHashNumbers();
    }

    private static ulong GenerateRandomUlong() {
        return (ulong)Random.Shared.NextInt64();
    }

    public static void GenerateHashNumbers() {
        for (int x = 0; x < squareHashes.GetLength(0); x++) {
            for (int y = 0; y < squareHashes.GetLength(1); y++) {
                for (int z = 0; z < squareHashes.GetLength(2); z++) {
                    squareHashes[x, y, z] = GenerateRandomUlong();
                }
            }
        }
        for (int i = 0; i < 4; i++) castlingAvailabilityHashes[i] = GenerateRandomUlong();
        for (int i = 0; i < 8; i++) enpassantFileHashes[i] = GenerateRandomUlong();
        nextTurnHash = GenerateRandomUlong();
    }

    public static ulong GetZobristHash(Board boardClass) {
        ulong boardHash = 0;
        int piece;
        int pieceType;
        int pieceColor;
        int enpassantSquare = -1;

        for (int i = 0; i < 64; i++) {
            piece = boardClass.GetPiece(i);
            pieceType = GetPieceType(piece);
            pieceColor = GetPieceColor(piece);

            if (pieceType != emptySquare) {
                boardHash ^= squareHashes[i, pieceType - 1, (pieceColor == White) ? 0 : 1];
            }

            if ((enpassantSquare == -1) && (piece & 32) == isEnpassantSquare) {
                enpassantSquare = i;
            }
        }

        if (Board.nextTurn == Black) {
            boardHash ^= nextTurnHash;
        }

        if ((Board.castlingAvailability & 0b1000) != 0) boardHash ^= castlingAvailabilityHashes[0];
        if ((Board.castlingAvailability & 0b0100) != 0) boardHash ^= castlingAvailabilityHashes[1];
        if ((Board.castlingAvailability & 0b0010) != 0) boardHash ^= castlingAvailabilityHashes[2];
        if ((Board.castlingAvailability & 0b0001) != 0) boardHash ^= castlingAvailabilityHashes[3];

        if (enpassantSquare != -1) {
            boardHash ^= enpassantFileHashes[GetFileIndex(enpassantSquare)];
        }

        return boardHash;
    }

    public static ulong GetPieceStateHash(int index, int piece) {
        return squareHashes[index, GetPieceType(piece) - 1, (GetPieceColor(piece) == White) ? 0 : 1];
    }
}
