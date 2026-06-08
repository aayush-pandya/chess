using System;
using Chess;

using static Chess.Piece;

namespace Chess;

public class Board
{
	public static int[] board;
    public static int halfmoveClock = 0;
    public static int fullmoveClock = 1;
    public static int? enpassantSquare = null;

    public Board()
    {
        board = new int[64];
    }

    public void ClearBoard()
    {
        board = new int[64];
    }

    public int[] GetBoard() // not a copy
    {
        return board;
    }

    // ignores whether or not its legal
    public void MakeMove(int StartingSquare, int EndingSquare, int? promotionPieceType)
    {
        int pieceType;
        if (promotionPieceType != null) pieceType = (int)promotionPieceType;
        else pieceType = board[StartingSquare];

        board[EndingSquare] = pieceType;
        board[StartingSquare] = emptySquare;
    }

    public void AddPiece(int targetSquare, int pieceType)
    {
        board[targetSquare] = pieceType;
    }

    public void RemovePiece(int targetSquare)
    {
        board[targetSquare] = emptySquare;
    }
}
