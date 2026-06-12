using Godot;
using System;
using Chess;

using static Chess.LegalityChecker;
using static Chess.Square;
using static Chess.Piece;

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

	public bool MakeMove(int startingSquare, int targetSquare, int promotionPieceType) 
	{
		Move move = new Move(startingSquare, targetSquare, promotionPieceType);
		if (!IsLegal(board, move)) return false;
		
		board.MakeMove(move);
		return true;
	}

	public void SetBoard(String fromCoord, String toCoord)
	{
		
	}

	public Godot.Collections.Array<int> GetBoard()
	{
		Godot.Collections.Array<int> gdBoard = [.. board.GetBoard()];
		return gdBoard;
	}
}
