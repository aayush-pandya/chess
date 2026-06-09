using System;
using System.Collections.Generic;
using Chess;

using static Chess.Piece;
using static Chess.Square;

namespace Chess;

public static class LegalityChecker
{
    public static bool IsLegal(Board boardClass, Move move)
    {
        int[] board = boardClass.GetBoard();

        int startingSquare = move.startingSquare;
        int targetSquare = move.targetSquare;

        int pieceType = board[startingSquare] & 7;
        int pieceColor = board[startingSquare] & 24;

        bool isCapture = !((board[targetSquare] & 7) == emptySquare);

        List<int> legalMoves = new List<int>();

        // can't move an empty square
        if (pieceType == emptySquare)
        {
            return false;
        }

        if (isCapture)
        {
            // can't capture your own piece
            if (pieceColor == (board[targetSquare] & 24))
            {
                return false;
            }

            // can't capture a king
            if ((board[targetSquare] & 7) == King)
            {
                return false;
            }
        }

        if (pieceType == Pawn)
        {
            int[] neighbors = GetSurroundingIndicies(startingSquare);

            if (pieceColor == White)
            {
                legalMoves.Add(neighbors[1]);

                if (isCapture)
                {
                    legalMoves.Add(neighbors[0]);
                    legalMoves.Add(neighbors[2]);
                }
            }
            else
            {
                legalMoves.Add(neighbors[7]);

                if (isCapture)
                {
                    legalMoves.Add(neighbors[6]);
                    legalMoves.Add(neighbors[8]);
                }
            }
        }
        else if (pieceType == Knight)
        {
            int[] LMoves = GetKnightMoves(startingSquare);
            legalMoves.AddRange(LMoves);
        }
        else if (pieceType == Bishop)
        {
            var bishopMoves = GetSlidingMoves(board, startingSquare, bishopDirections);
            legalMoves.AddRange(bishopMoves);
        }
        else if (pieceType == Rook)
        {
            var rookMoves = GetSlidingMoves(board, startingSquare, rookDirections);
            legalMoves.AddRange(rookMoves);
        }
        else if (pieceType == Queen)
        {
            var queenMoves = GetSlidingMoves(board, startingSquare, queenDirections);
            legalMoves.AddRange(queenMoves);
        }
        else if (pieceType == King)
        {
            int[] neighbors = GetSurroundingIndicies(startingSquare);
            legalMoves.AddRange(neighbors);
        }

        legalMoves.RemoveAll(index => index == -1); // out of bounds indicies

        if (legalMoves.Contains(targetSquare))
        {
            boardClass.MakeMove(move);
            // undo move after checking stuff
            boardClass.UndoMove();
            return true;
        }

        return false;
    }

    public static int[] GetSurroundingIndicies(int index)
    {
        // for pawn and king
        var moves = new int[]
        {
            index - 9,  index - 8,  index - 7,
            index - 1,  index,      index + 1,
            index + 7,  index + 8,  index + 9
        };

        if (index <= 7) { moves[2] = -1; moves[1] = -1; moves[0] = -1; } // top
        else if (index >= 56) { moves[8] = -1; moves[7] = -1; moves[6] = -1; } // bottom

        if (index % 8 == 0) { moves[6] = -1; moves[3] = -1; moves[0] = -1; } // left
        else if (index % 8 == 7) { moves[2] = -1; moves[5] = -1; moves[8] = -1; } // right

        return moves;
    }

    public static int[] GetKnightMoves(int index)
    {
        // x, y
        int[][] offsets = [
            [-1, 2], [1, 2],
            [-2, 1], [2, 1],
            [-1, -2], [1, -2],
            [-2, -1], [2, -1]
        ];

        int[] moves = new int[8];

        int oldRank = GetRankIndex(index);
        int oldFile = GetFileIndex(index);

        for (int i = 0; i < 8; i++)
        {
            int[] offset = offsets[i];

            int newFile = offset[0] + oldFile;
            int newRank = offset[1] + oldRank;
            int newPos = GetSquare(newFile, newRank);

            if (newFile >= 0 && newFile < 8 && newRank >= 0 && newRank < 8) moves[i] = newPos;
        }

        return moves;
    }

    public static List<int> GetSlidingMoves(int[] intBoard, int index, int[][] directions)
    {
        // for bishop, rook, and queen
        var moves = new List<int>();

        int oldRank = GetRankIndex(index);
        int oldFile = GetFileIndex(index);

        foreach (int[] dir in directions)
        {
            for (int i = 0; i < 7; i++)
            {
                int newFile = (dir[0] * (i + 1)) + oldFile;
                int newRank = (dir[1] * (i + 1)) + oldRank;
                int newPos = GetSquare(newFile, newRank);

                if (newFile >= 0 && newFile < 8 && newRank >= 0 && newRank < 8)
                {
                    var tSpot = intBoard[newPos];
                    var sSpot = intBoard[index];
                    if ((tSpot & 7) == emptySquare) moves.Add(newPos);
                    else if ((tSpot & 24) != (sSpot & 24)) { moves.Add(newPos); break; }
                    else break;
                }
                else break;
            }
        }

        return moves;
    }
}
