using System;
using System.Collections.Generic;
using Chess;

using static Chess.LegalityChecker;
using static Chess.Piece;

namespace Chess.Bot;

public class ChessBot
{
	public int pieceColor;

	public ChessBot(int pieceColor_=Black)
	{
		pieceColor = pieceColor_;
	}

	public Move SelectMove(Board boardClass)
	{
		List<Move> legalMoves = GenerateAllLegalMoves(boardClass, pieceColor);

        int numLegalMoves = legalMoves.Count;
		
		return legalMoves[Random.Shared.Next(numLegalMoves)];
	}
}
