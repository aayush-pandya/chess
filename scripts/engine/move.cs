using System;
using Godot;

namespace Chess;

public struct Move
{
    public int startingSquare;
    public int targetSquare;

	public int promotionPieceType;

    public Move(int startingSquare_, int targetSquare_, int promotionPieceType_)
	{
		startingSquare = startingSquare_;
		targetSquare = targetSquare_;
		promotionPieceType = promotionPieceType_;
	}
}
