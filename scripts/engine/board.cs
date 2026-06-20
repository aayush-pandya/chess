using System;
using Chess;

using static Chess.Piece;
using static Chess.Square;

namespace Chess;

public partial class Board
{
    public void MakeMove(Move move)
    {
        // save a copy of everything
        int[] newBoard = (int[])board.Clone();
        boardHistory.Push(newBoard);
        clockHistory.Push(clocks);

        // update clocks
        ushort fullmoveClock = (ushort)(clocks & 0xFFFF);
        ushort halfmoveClock = (ushort)(clocks >> 16);

        halfmoveClock++;
        if ((board[move.startingSquare] & 7) == Pawn || (board[move.targetSquare] & 7) != emptySquare) halfmoveClock = 0;
        if (nextTurn == Black) fullmoveClock++;

        clocks = (ushort)((halfmoveClock << 16) | fullmoveClock);

        ////////// move //////////

        // en passant
        if ((GetPieceType(board[move.startingSquare]) == Pawn) && ((board[move.targetSquare] & 32) == isEnpassantSquare))
        {
            RemovePiece(GetSquare(GetFileIndex(move.targetSquare), GetRankIndex(move.startingSquare)));
        }

        ClearBoardFlags(isEnpassantSquare);
        if ((Math.Abs(move.startingSquare - move.targetSquare) == 16) && GetPieceType(board[move.startingSquare]) == Pawn)
        {
            SetFlag((move.startingSquare + move.targetSquare) / 2, isEnpassantSquare);
        }

        // castling (assumes its legal)
        if ((GetPieceType(board[move.startingSquare]) == King) && (Math.Abs(move.startingSquare - move.targetSquare) == 2))
        {
            int pieceColor = GetPieceColor(board[move.startingSquare]);

            // hardcoded values because im too lazy
            // kingside castling
            if (move.startingSquare < move.targetSquare)
            {
                if (pieceColor == White)
                {
                    board[61] = board[63];
                    RemovePiece(63);
                    SetFlag(61, hasMoved);
                }
                else
                {
                    board[5] = board[7];
                    RemovePiece(7);
                    SetFlag(5, hasMoved);
                }
            }
            else // queenside castling
            {
                if (pieceColor == White)
                {
                    board[59] = board[56];
                    RemovePiece(56);
                    SetFlag(59, hasMoved);
                }
                else
                {
                    board[3] = board[0];
                    RemovePiece(0);
                    SetFlag(3, hasMoved);
                }
            }
        }

        int pieceType;
        if (GetPieceType(move.promotionPieceType) == emptySquare) pieceType = board[move.startingSquare];
        else pieceType = GetPieceType(move.promotionPieceType) | GetPieceColor(board[move.startingSquare]);

        board[move.targetSquare] = pieceType;
        board[move.startingSquare] = emptySquare;
        SetFlag(move.targetSquare, hasMoved);
        RemoveFlag(move.startingSquare, hasMoved);
        moveHistory.Push(move);

        nextTurn ^= 24; // xor
    }

    public void UndoMove()
    {
        Array.Copy(boardHistory.Peek(), board, 64);
        clocks = clockHistory.Pop();
        boardHistory.Pop();
        moveHistory.Pop();
        nextTurn ^= 24; // toggles the turn
    }

    public int GetNumPiece(int pieceType, int pieceColor)
    {
        int numPieces = 0;
        foreach (int sq in board)
        {
            if (GetPieceType(sq) == pieceType && GetPieceColor(sq) == pieceColor) numPieces++;
        }

        return numPieces;
    }
}
