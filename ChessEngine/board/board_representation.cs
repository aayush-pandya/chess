using System;

using Chess;

using static Chess.Base.Piece;
using static Chess.Base.Square;

namespace Chess.Base;

public partial class Board {
    public static int[] board;

    public static Stack<int[]> boardHistory = new Stack<int[]>();
    public static Stack<uint> clockHistory = new Stack<uint>();
    public static Stack<byte> castlingAvailabilityHistory = new Stack<byte>();
    public static Stack<Move> moveHistory = new Stack<Move>();
    public static Stack<ulong> zHashHistory = new Stack<ulong>();
    //public static Stack<ulong> repetitionHistory = new Stack<ulong>();

    // first 16 bits for fullmove clock
    // second 16 bits for halfmove clock
    public static uint clocks = 0x1;

    // white, 16 is black
    public static byte nextTurn = White;

    // wk, wq, bk, bq (1 for yes 0 for no)
    public static byte castlingAvailability = 0b0000;

    public static ulong zobristHash = 0;

    public Board() {
        board = new int[64];
    }

    public void ClearBoard() {
        board = new int[64];
    }

    public void ResetData() {
        castlingAvailability = 0;
        nextTurn = White;
        clocks = 0x1;
    }

    public int[] GetBoard() {
        return board; // not a copy
    }

    public int GetPiece(int index) {
        return board[index];
    }

    public int GetNumPiece(int pieceType, int pieceColor) {
        int numPieces = 0;
        foreach (int sq in board) {
            if (GetPieceType(sq) == pieceType && GetPieceColor(sq) == pieceColor) numPieces++;
        }

        return numPieces;
    }

    public void AddPiece(int targetSquare, int pieceType) {
        board[targetSquare] = pieceType;
    }

    public void RemovePiece(int targetSquare) {
        board[targetSquare] = emptySquare;
    }

    public void SetFlag(int targetSquare, int flag) {
        board[targetSquare] |= flag;
    }

    public void RemoveFlag(int targetSquare, int flag) {
        board[targetSquare] &= ~flag;
    }

    public void ClearBoardFlags(int flag) {
        for (int i = 0; i < board.Length; i++) {
            board[i] &= ~flag;
        }
    }
}
