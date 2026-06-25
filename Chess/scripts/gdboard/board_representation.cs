// frontend only. do not optimize

using System;
using System.Collections.Generic;
using GDChess;

using static GDChess.Piece;
using static GDChess.Square;

namespace GDChess;

public partial class Board {
    public static int[] board;

    public static Stack<int[]> boardHistory = new Stack<int[]>();
    public static Stack<ushort> clockHistory = new Stack<ushort>();
    public static Stack<byte> castlingAvailabilityHistory = new Stack<byte>();
    public static Stack<Move> moveHistory = new Stack<Move>();

    // first 8 bits for halfmove clock
    // second 8 bits for fullmove clock
    public static ushort clocks = 0x1;

    // white, 16 is black
    public static byte nextTurn = White;

    // wk, wq, bk, bq (1 for yes 0 for no)
    public static byte castlingAvailability = 0b0000;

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
