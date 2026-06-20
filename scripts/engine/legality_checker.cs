using System;
using System.Collections.Generic;
using Chess;

using static Chess.Piece;
using static Chess.Square;
using static Chess.GameEnd;

namespace Chess;

public static class LegalityChecker
{
    public static Move[] GeneratePseudoLegalMoves(Board boardClass, int startingSquare, bool ignoreCastling = false)
    {
        int[] board = boardClass.GetBoard();
        var moves = new Move[27];
        int numMovesAdded = 0;

        int pieceType = GetPieceType(board[startingSquare]);
        int pieceColor = GetPieceColor(board[startingSquare]);
        bool hasPieceMoved = (board[startingSquare] & 64) == hasMoved;

        void AddMove(int targetSquare)
        {
            if (targetSquare == -1) return; // out of bounds
            if (GetPieceColor(board[targetSquare]) == pieceColor) return; // eating your own piece

            if (GetPieceType(board[startingSquare]) == Pawn
                    && ((GetPieceColor(board[startingSquare]) == White && GetRankIndex(targetSquare) == 0)
                    || (GetPieceColor(board[startingSquare]) == Black && GetRankIndex(targetSquare) == 7)))
            {
                moves[numMovesAdded] = new Move(startingSquare, targetSquare, Queen);
                moves[numMovesAdded + 1] = new Move(startingSquare, targetSquare, Rook);
                moves[numMovesAdded + 2] = new Move(startingSquare, targetSquare, Knight);
                moves[numMovesAdded + 3] = new Move(startingSquare, targetSquare, Bishop);
                numMovesAdded += 4;
            }
            else
            {
                moves[numMovesAdded] = new Move(startingSquare, targetSquare, 0);
                numMovesAdded++;
            }
        }

        // can't move an empty square
        if (pieceType == emptySquare)
        {
            return moves;
        }
        else if (pieceType == Pawn)
        {
            int[] neighbors = GetSurroundingIndicies(startingSquare);

            if (pieceColor == White)
            {
                if (GetPieceType(board[neighbors[1]]) == emptySquare)
                {
                    AddMove(neighbors[1]);
                    if ((GetRankIndex(startingSquare) == 6) && (GetPieceType(board[startingSquare - 16]) == emptySquare)) AddMove(startingSquare - 16);
                }

                if (neighbors[0] != -1)
                {
                    if (GetPieceType(board[neighbors[0]]) != emptySquare) AddMove(neighbors[0]);
                    else if (((board[neighbors[0]] & 32) == isEnpassantSquare)
                        && (GetPieceType(board[neighbors[3]]) == Pawn)
                        && (GetPieceColor(board[neighbors[3]]) == Black)) AddMove(neighbors[0]);
                }
                if (neighbors[2] != -1)
                {
                    if (GetPieceType(board[neighbors[2]]) != emptySquare) AddMove(neighbors[2]);
                    else if (((board[neighbors[2]] & 32) == isEnpassantSquare)
                        && (GetPieceType(board[neighbors[5]]) == Pawn)
                        && (GetPieceColor(board[neighbors[5]]) == Black)) AddMove(neighbors[2]);
                }
            }
            else
            {
                if (GetPieceType(board[neighbors[7]]) == emptySquare)
                {
                    AddMove(neighbors[7]);
                    if ((GetRankIndex(startingSquare) == 1) && (GetPieceType(board[startingSquare + 16]) == emptySquare)) AddMove(startingSquare + 16);
                }

                if (neighbors[6] != -1)
                {
                    if (GetPieceType(board[neighbors[6]]) != emptySquare) AddMove(neighbors[6]);
                    if (((board[neighbors[6]] & 32) == isEnpassantSquare)
                        && (GetPieceType(board[neighbors[3]]) == Pawn)
                        && (GetPieceColor(board[neighbors[3]]) == White)) AddMove(neighbors[6]);
                }

                if (neighbors[8] != -1)
                {
                    if (GetPieceType(board[neighbors[8]]) != emptySquare) AddMove(neighbors[8]);
                    if (((board[neighbors[8]] & 32) == isEnpassantSquare)
                        && (GetPieceType(board[neighbors[5]]) == Pawn)
                        && (GetPieceColor(board[neighbors[5]]) == White)) AddMove(neighbors[8]);
                }
            }
        }
        else if (pieceType == Knight)
        {
            int[] LMoves = GetKnightMoves(startingSquare);

            foreach (int move in LMoves)
            {
                AddMove(move);
            }
        }
        else if (pieceType == Bishop)
        {
            var bishopMoves = GetSlidingMoves(board, startingSquare, bishopDirections);

            foreach (int move in bishopMoves)
            {
                AddMove(move);
            }
        }
        else if (pieceType == Rook)
        {
            var rookMoves = GetSlidingMoves(board, startingSquare, rookDirections);

            foreach (int move in rookMoves)
            {
                AddMove(move);
            }
        }
        else if (pieceType == Queen)
        {
            var queenMoves = GetSlidingMoves(board, startingSquare, queenDirections);

            foreach (int move in queenMoves)
            {
                AddMove(move);
            }
        }
        else if (pieceType == King)
        {
            int[] neighbors = GetSurroundingIndicies(startingSquare);

            foreach (int move in neighbors)
            {
                AddMove(move);
            }

            if (!ignoreCastling && !hasPieceMoved)
            {
                // kingside castling
                if (pieceColor == White
                    && GetPieceType(board[63]) == Rook && GetPieceColor(board[63]) == pieceColor && (board[63] & 64) != hasMoved
                    && GetPieceType(board[61]) == emptySquare && GetPieceType(board[62]) == emptySquare)
                {
                    if (!IsAttacked(boardClass, startingSquare, pieceColor) && !IsAttacked(boardClass, 61, pieceColor) && !IsAttacked(boardClass, 62, pieceColor))
                    {
                        AddMove(62);
                    }
                }

                else if (pieceColor == Black
                    && GetPieceType(board[7]) == Rook && GetPieceColor(board[7]) == pieceColor && (board[7] & 64) != hasMoved
                    && GetPieceType(board[5]) == emptySquare && GetPieceType(board[6]) == emptySquare)
                {
                    if (!IsAttacked(boardClass, startingSquare, pieceColor) && !IsAttacked(boardClass, 5, pieceColor) && !IsAttacked(boardClass, 6, pieceColor))
                    {
                        AddMove(6);
                    }
                }

                // queenside castling (bum)
                if (pieceColor == White
                    && GetPieceType(board[56]) == Rook && GetPieceColor(board[56]) == pieceColor && (board[56] & 64) != hasMoved
                    && GetPieceType(board[57]) == emptySquare && GetPieceType(board[58]) == emptySquare && GetPieceType(board[59]) == emptySquare)
                {
                    if (!IsAttacked(boardClass, startingSquare, pieceColor) && !IsAttacked(boardClass, 58, pieceColor) && !IsAttacked(boardClass, 59, pieceColor))
                    {
                        AddMove(58);
                    }
                }

                else if (pieceColor == Black
                    && GetPieceType(board[0]) == Rook && GetPieceColor(board[0]) == pieceColor && (board[0] & 64) != hasMoved
                    && GetPieceType(board[1]) == emptySquare && GetPieceType(board[2]) == emptySquare && GetPieceType(board[3]) == emptySquare)
                {
                    if (!IsAttacked(boardClass, startingSquare, pieceColor) && !IsAttacked(boardClass, 2, pieceColor) && !IsAttacked(boardClass, 3, pieceColor))
                    {
                        AddMove(2);
                    }
                }
            }

        }

        Array.Resize(ref moves, numMovesAdded);

        return moves;
    }

    public static Move[] GenerateLegalMoves(Board boardClass, int startingSquare)
    {
        var moves = new Move[27];
        var numMovesAdded = 0;

        foreach (Move move in GeneratePseudoLegalMoves(boardClass, startingSquare))
        {
            if (IsLegal(boardClass, startingSquare, move.targetSquare, isPseudoLegal: true))
            {
                moves[numMovesAdded] = move;
                numMovesAdded++;
            }
        }

        Array.Resize(ref moves, numMovesAdded);

        return moves;
    }

    public static List<Move> GenerateAllLegalMoves(Board boardClass, int pieceColor)
    {
        var moves = new List<Move>();
        int[] board = boardClass.GetBoard();

        for (int i = 0; i < 64; i++)
        {
            if (GetPieceColor(board[i]) == pieceColor)
            {
                moves.AddRange(GenerateLegalMoves(boardClass, i));
            }
        }

        return moves;
    }

    public static bool IsAttacked(Board boardClass, int squareAttacked, int pieceColor)
    {
        int[] board = boardClass.GetBoard();

        // pawn
        var neighbors = GetSurroundingIndicies(squareAttacked);

        foreach (int neighbor in neighbors)
        {
            if (neighbor == -1) continue;
            if (GetPieceType(board[neighbor]) == King && GetPieceColor(board[neighbor]) != pieceColor) return true;
        }


        if (pieceColor == White)
        {
            if (neighbors[0] != -1)
            {
                if (GetPieceType(board[neighbors[0]]) == Pawn && GetPieceColor(board[neighbors[0]]) != pieceColor) return true;
            }

            if (neighbors[2] != -1)
            {
                if (GetPieceType(board[neighbors[2]]) == Pawn && GetPieceColor(board[neighbors[2]]) != pieceColor) return true;
            }
        }
        else
        {
            if (neighbors[6] != -1)
            {
                if (GetPieceType(board[neighbors[6]]) == Pawn && GetPieceColor(board[neighbors[6]]) != pieceColor) return true;
            }

            if (neighbors[8] != -1)
            {
                if (GetPieceType(board[neighbors[8]]) == Pawn && GetPieceColor(board[neighbors[8]]) != pieceColor) return true;
            }
        }

        // knight
        foreach (int square in GetKnightMoves(squareAttacked))
        {
            if (square == -1) continue;
            if (GetPieceType(board[square]) == Knight && GetPieceColor(board[square]) != pieceColor) return true;
        }

        // bishop and queen
        foreach (int square in GetSlidingMoves(board, squareAttacked, bishopDirections))
        {
            if (square == -1) continue;
            if (((GetPieceType(board[square]) == Bishop) || (GetPieceType(board[square]) == Queen)) && GetPieceColor(board[square]) != pieceColor) return true;
        }

        // rook and queen
        foreach (int square in GetSlidingMoves(board, squareAttacked, rookDirections))
        {
            if (square == -1) continue;
            if (((GetPieceType(board[square]) == Rook) || (GetPieceType(board[square]) == Queen)) && GetPieceColor(board[square]) != pieceColor) return true;
        }

        // for (int square = 0; square < 64; square++)
        // {
        //     if (GetPieceColor(board[square]) == pieceColor) continue;
        //     if (GeneratePseudoLegalMoves(boardClass, square, ignoreCastling: true).Contains(squareAttacked)) return true;
        // }

        return false;
    }

    public static bool IsLegal(Board boardClass, int startingSquare, int targetSquare, bool isPseudoLegal = false)
    {
        int[] board = boardClass.GetBoard();

        //if (startingSquare == 0 && targetSquare == 0) return false;

        if (!isPseudoLegal)
        {
            var pseudoLegalMoves = GeneratePseudoLegalMoves(boardClass, startingSquare);

            // no moves so a move can't be legal
            if (pseudoLegalMoves.Length == 0) return false;

            // check if move is in list of legal moves
            bool moveFound = false;
            foreach (Move move in pseudoLegalMoves)
            {
                if (move.targetSquare == targetSquare) moveFound = true;
            }
            if (!moveFound) return false;
        }

        int pieceColor = board[startingSquare] & 24;
        bool isCapture = !((board[targetSquare] & 7) == emptySquare);

        if (isCapture)
        {
            // can't capture your own piece
            if (pieceColor == (board[targetSquare] & 24)) return false;

            // can't capture a king
            if ((board[targetSquare] & 7) == King) return false;
        }

        // check that the king won't be in check after the move
        Move tempMove = new Move(startingSquare, targetSquare, 0b000000);
        boardClass.MakeMove(tempMove);

        if (IsInCheck(boardClass, pieceColor))
        {
            boardClass.UndoMove();
            return false;
        }

        boardClass.UndoMove();

        return true;
    }

    public static bool IsInCheck(Board boardClass, int pieceColor)
    {
        return IsAttacked(boardClass, GetKingSquare(boardClass, pieceColor), pieceColor);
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
        int[] moves = new int[8];
        Array.Fill(moves, -1);

        int oldRank = GetRankIndex(index);
        int oldFile = GetFileIndex(index);

        for (int i = 0; i < 8; i++)
        {
            int[] offset = knightDirections[i];

            int newFile = offset[0] + oldFile;
            int newRank = offset[1] + oldRank;
            int newPos = GetSquare(newFile, newRank);

            if (newFile >= 0 && newFile < 8 && newRank >= 0 && newRank < 8) moves[i] = newPos;
        }

        return moves;
    }

    public static int[] GetSlidingMoves(int[] intBoard, int index, int[][] directions)
    {
        // for bishop, rook, and queen
        var moves = new int[27];
        Array.Fill(moves, -1);
        int numAdded = 0;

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
                    if ((tSpot & 7) == emptySquare)
                    {
                        moves[numAdded] = newPos;
                        numAdded++;
                    }
                    else if ((tSpot & 24) != (sSpot & 24))
                    {
                        moves[numAdded] = newPos;
                        numAdded++;
                        break;
                    }
                    else break;
                }
                else break;
            }
        }

        return moves;
    }

    public static int GetKingSquare(Board boardClass, int pieceColor)
    {
        int[] board = boardClass.GetBoard();

        int kingSquare = -1;
        for (int i = 0; i < 64; i++)
        {
            if (GetPieceType(board[i]) == King && GetPieceColor(board[i]) == pieceColor)
            {
                kingSquare = i;
                break;
            }
        }
        return kingSquare;
    }

    public static GameEnd DetermineOutcome(Board boardClass, int pieceColor)
    {
        int numLegalMoves = GenerateAllLegalMoves(boardClass, pieceColor).Count;
        bool inCheck = IsInCheck(boardClass, pieceColor);

        if (numLegalMoves == 0)
        {
            if (inCheck) return Checkmate;
            else return Stalemate;
        }

        return Ongoing;
    }

    public static bool IsGameOver(Board boardClass)
    {
        return DetermineOutcome(boardClass, White) != Ongoing || DetermineOutcome(boardClass, Black) != Ongoing;
    }
}
