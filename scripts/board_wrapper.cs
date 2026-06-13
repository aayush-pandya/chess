using Godot;
using System;
using Chess;

using static Chess.LegalityChecker;
using static Chess.Square;
using static Chess.Piece;
using System.Collections.Generic;

public partial class board_wrapper : Node
{
	Board board = new Board();

	public override void _Ready()
	{
		GD.Print("board wrapper connected");
	}

	// public override void _Process(double delta)
	// {
	// }

	public int GDConvertIndex(int posX, int posY, int tileSize)
	{
		// gd board coords to c#
		return GetSquare(posX / tileSize, posY / tileSize) - 8 - 1;
	}

	public bool MakeMove(int startingSquare, int targetSquare, int promotionPieceType) 
	{
		GD.Print("Starting square :");
		GD.Print(startingSquare);
		GD.Print("target square :");
		GD.Print(targetSquare);
		GD.Print("oh no");
		GD.Print(ArrayToGD(GeneratePseudoLegalMoves(board, startingSquare)));

		// move
		Move move = new Move(startingSquare, targetSquare, promotionPieceType);
		if (!IsLegal(board, move)) return false;

		board.MakeMove(move);
		return true;
	}

	public void SetBoard(Godot.Collections.Array gdBoard)
	{
		int index = 0;
		foreach (int piece in gdBoard)
		{
			board.AddPiece(index, piece);
			index++;
		}
	}

	public Godot.Collections.Array<int> GetBoard()
	{
		Godot.Collections.Array<int> gdBoard = [.. board.GetBoard()];
		return gdBoard;
	}

	public Godot.Collections.Array<int> ArrayToGD(List<int> arr)
	{
		Godot.Collections.Array<int> gd = [.. arr];
		return gd;
	}
}
