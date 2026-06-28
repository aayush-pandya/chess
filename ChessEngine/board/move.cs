namespace Chess.Base;

public struct Move {
	public byte startingSquare;
	public byte targetSquare;

	public byte promotionPieceType;

	public Move(int startingSquare, int targetSquare, int promotionPieceType) {
		this.startingSquare = (byte)startingSquare;
		this.targetSquare = (byte)targetSquare;
		this.promotionPieceType = (byte)promotionPieceType;
	}
}

// public struct PastMove
// {
// 	public Move move;
// 	public int capturedPiece;
// 	public int enpassantSquare;
// 	public int castlingRights;
// }

