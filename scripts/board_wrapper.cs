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

	public void SetBoard(String fromCoord, String toCoord)
	{
		
	}

	public String GetBoard()
	{
		return "";
	}
}
