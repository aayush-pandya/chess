using System;
using Chess;
using System.Collections.Generic;

using static Chess.Piece;
using static Chess.Square;

namespace Chess;

public class Board
{
	public static int[] board;

	public static List<int[]> boardHistory = new List<int[]>();
	public static List<ushort> clockHistory = new List<ushort>();

	// first 8 bits for halfmove clock
	// second 8 bits for fullmove clock
	public static ushort clocks = 0b0000000000000001;

    public Board()
    {
        board = new int[64];
    }

    public void ClearBoard()
    {
        board = new int[64];
    }

    public int[] GetBoard()
    {
        return board; // not a copy
    }

    // ignores whether or not its legal
    public void MakeMove(Move move)
    {
		int[] newBoard = (int[])board.Clone();
		boardHistory.Add(newBoard);
		clockHistory.Add(clocks);

        int pieceType;
        if (move.promotionPieceType == null) pieceType = board[move.startingSquare];
        else pieceType = move.promotionPieceType;

        board[move.targetSquare] = pieceType;
        board[move.startingSquare] = emptySquare;

		// update clocks
    }

	public void UndoMove()
	{
		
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
