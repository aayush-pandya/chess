using System;
using Godot;

namespace Chess;

public struct Move {
	public int startingSquare;
	public int targetSquare;

	public int promotionPieceType;

	public Move(int startingSquare, int targetSquare, int promotionPieceType) {
		this.startingSquare = startingSquare;
		this.targetSquare = targetSquare;
		this.promotionPieceType = promotionPieceType;
	}
}

// public struct PastMove
// {
// 	public Move move;
// 	public int capturedPiece;
// 	public int enpassantSquare;
// 	public int castlingRights;
// }

