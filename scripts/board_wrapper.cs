using Godot;
using System;
using Chess;

public partial class board_wrapper : Node
{
	Board board = new Board();

	public override void _Ready()
	{
		
	}

	public override void _Process(double delta)
	{
	}

	public bool MakeMove(Move move) 
	{

		board.MakeMove(move);

		return true;
	}

	public void SetBoard(String fromCoord, String toCoord)
	{
		
	}

	public Godot.Collections.Array<int> GetBoard()
	{
		Godot.Collections.Array<int> gdBoard = new Godot.Collections.Array<int>();
		foreach (int piece in board.GetBoard()) gdBoard.Append(piece);
		return gdBoard;
	}
}
