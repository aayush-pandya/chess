using System;
using System.Collections.Generic;
using Chess;

using static Chess.Piece;

namespace Chess;

public static class LegalityChecker
{
	public static bool IsLegal(Board board, Move move) {
        int startingSquare = move.startingSquare;
        int targetSquare = move.targetSquare;
        
        int pieceType = board[startingSquare] & 7;
        int pieceColor = board[startingSquare] & 24;

        bool isCapture = !(board[targetSquare] & 7 == emptySquare);

        List<int> legalMoves = new List<int>();

        // can't move an empty square
        if (pieceType == emptySquare) {
            return false;
        }

        if (isCapture) {
            // can't capture your own piece
            if (pieceColor == board[targetSquare] & 24) {
                return false;
            }

            // can't capture a king
            if (board[targetSquare] & 7 == King) {
                return false;
            }
        }

        if (pieceType == Pawn) {
            //
        } else if (pieceType == Knight) {
            //
        } else if (pieceType == Bishop) {
            //
        } else if (pieceType == Rook) {
            //
        } else if (pieceType == Queen) {
            //
        } else if (pieceType == King) {
            //
        }

        if (legalMoves.contains(targetSquare)) {
            return true;
        }

        return false;
    }
}
