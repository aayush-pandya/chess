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
    public void MakeMove(Move move)
    {
        int pieceType;
        if (move.promotionPieceType == null) pieceType = board[move.startingSquare];
        else pieceType = move.promotionPieceType;

        board[move.targetSquare] = pieceType;
        board[move.startingSquare] = emptySquare;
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

public static class Square
{
    public static readonly int[][] knightDirections = [
		[-1, 2], [1, 2],
		[-2, 1], [2, 1],
		[-1, -2], [1, -2],
		[-2, -1], [2, -1]
	];
	
	public static readonly int[][] bishopDirections = [
		[-1, 1], // up and left
		[1, 1], // up and right
		[1, -1], // down and right
		[-1, -1], // down and left
	];

	public static readonly int[][] rookDirections = [
		[0, 1], // up
		[1, 0], // right
		[0, -1], // down
		[-1, 0], // left
	];

    public static readonly int[][] queenDirections = [
		[-1, 1], // up and left
		[1, 1], // up and right
		[1, -1], // down and right
		[-1, -1], // down and left
        [0, 1], // up
		[1, 0], // right
		[0, -1], // down
		[-1, 0], // left
	]; 

    public static int GetSquare(int file_index, int rank_index)
	{
		return file_index + (rank_index * 8);
	}
	
	public static int GetFileIndex(int index)
	{
		return index % 8;
	}

	public static int GetRankIndex(int index)
	{
		return (int)Math.Floor(index / 8.0);
	}

	public static int GetManhattanDistance(int start, int end)
	{
		// number of orthogonal steps (king without diagonal)
		return Math.Abs(GetFileIndex(start) - GetFileIndex(end)) 
			+ Math.Abs(GetRankIndex(start) - GetRankIndex(end));
	}

	public static int GetKingDistance(int start, int end)
	{
		// number of king steps
		return Math.Max(
			Math.Abs(GetFileIndex(start) - GetFileIndex(end)), 
			Math.Abs(GetRankIndex(start) - GetRankIndex(end))
		);
	}

	public static int GetKnightDistance(int start, int end)
	{
		// good luck
		// https://math.stackexchange.com/questions/3270282/chess-board-knight-distance
		return 0;
	}
}
