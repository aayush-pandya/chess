using System;
using Godot;

namespace Chess;

public struct Move
{
    public int startingSquare;
    public int targetSquare;

    public Move(int startingSquare_, int targetSquare_)
	{
		startingSquare = startingSquare_;
		targetSquare = targetSquare_;
	}
}
