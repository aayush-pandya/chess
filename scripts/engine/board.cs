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
	public static ushort clocks = 0x1;
    public static byte nextTurn = 8; // white, 16 is black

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
        // save a copy of everything
		int[] newBoard = (int[])board.Clone();
		boardHistory.Add(newBoard);
		clockHistory.Add(clocks);

        // update clocks
        ushort fullmoveClock = (ushort)(clocks & 0xFFFF);
        ushort halfmoveClock = (ushort)(clocks >> 16);

        halfmoveClock++;
        if ((board[move.startingSquare] & 7) == Pawn || (board[move.targetSquare] & 7) != emptySquare) halfmoveClock = 0;
		if (nextTurn == Black) fullmoveClock++;

        clocks = (ushort)((halfmoveClock << 16) | fullmoveClock);

        // move
        int pieceType;
        if ((move.promotionPieceType & 7) == 0) pieceType = board[move.startingSquare];
        else pieceType = move.promotionPieceType;

        board[move.targetSquare] = pieceType;
        board[move.startingSquare] = emptySquare;

        nextTurn ^= 24; // xor
    }

	public void UndoMove()
	{
		board = boardHistory[^1];
		clocks = clockHistory[^1];
		boardHistory.RemoveAt(boardHistory.Count - 1);
		clockHistory.RemoveAt(clockHistory.Count - 1);
        nextTurn ^= 24; // toggles the turn
	}

    public void AddPiece(int targetSquare, int pieceType)
    {
        board[targetSquare] = pieceType;
    }

    public void RemovePiece(int targetSquare)
    {
        board[targetSquare] = emptySquare;
    }

    public void SetFlag(int targetSquare, int flag)
    {
        board[targetSquare] |= flag;
    }

    public void ClearBoardFlags(int flag)
    {
        for (int i = 0; i < board.Length; i++)
        {
            board[i] &= ~flag;
        }
    }
}
