using System;
using System.Collections.Generic;
using System.Diagnostics;
using Chess;

using static Chess.LegalityChecker;
using static Chess.GameEnd;
using static Chess.Piece;

namespace Chess.Bot;

public class Search {
    Board boardClass;
    Evaluation moveEvaluater;

    public Stopwatch stopwatch = new Stopwatch();
    public bool timeEnded = false;
    public int timeLimit = 5000;

    // tuning
    public int captureDifferenceMultiplier = 2;
    public int recaptureBonus = 30;
    public int checkBonus = 75;
    public int deltaMargin = 200; // for delta pruning in quiescence search

    public static int posInf = 999999;
    public static int negInf = -999999;

    // just for displaying
    public int lastEval = 0;
    public int depthReached = 1;

    public Search(Board boardClass_, Evaluation moveEvaluater_, int timeLimit_) {
        boardClass = boardClass_;
        moveEvaluater = moveEvaluater_;
        timeLimit = timeLimit_;
    }

    public void SetTime(int searchTime) {
        timeLimit = searchTime;
    }

    public Move SelectMove(int pieceColor, int depth) {
        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, pieceColor);
        legalMoves = OrderMoves(legalMoves);

        Move bestMove = legalMoves[0];

        int bestEval = negInf; // bad for both
        int alpha = negInf;
        int beta = posInf;

        foreach (Move move in legalMoves) {
            boardClass.MakeMove(move);
            int eval = -Minimax(depth, -beta, -alpha);
            boardClass.UndoMove();

            if (eval > bestEval) {
                bestMove = move;
                bestEval = eval;
            }
            alpha = Math.Max(alpha, bestEval);

            if (beta <= alpha) {
                break;
            }        
        }
        
        lastEval = (pieceColor == White) ? bestEval : -bestEval; // for displaying the eval later
        return bestMove;
    }

    public Move SelectMoveIteratively(int pieceColor) {
        moveEvaluater.ResetNumPositionsEvaluated();
        stopwatch.Restart();
        timeEnded = false;

        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, pieceColor);
        legalMoves = OrderMoves(legalMoves);
        Move bestMove = legalMoves[0];

        int maxDepth = 20;

        for (int depth = 1; depth <= maxDepth; depth++) {
            Move selectedMove = SelectMove(pieceColor, depth);
            if (timeEnded) {
                depthReached = depth - 1;
                break;
            }
            bestMove = selectedMove;
        }

        stopwatch.Stop();
        return bestMove;
    }

    public List<Move> OrderMoves(List<Move> moves) {
        var moveScores = new int[moves.Count];

        for (int i = 0; i < moveScores.Length; i++) {
            int moveScore = 0;
            int piece = boardClass.GetPiece(moves[i].startingSquare);
            int pieceType = GetPieceType(piece);
            int pieceColor = GetPieceColor(piece);
            int captureType = GetPieceType(boardClass.GetPiece(moves[i].targetSquare));

            // captures
            if (captureType != emptySquare || (piece & 32) == isEnpassantSquare) {
                moveScore = ((10 * moveEvaluater.GetValue(captureType)) - moveEvaluater.GetValue(pieceType)) * captureDifferenceMultiplier;
            }

            // recpatures
            if (Board.moveHistory.Count > 0 && moves[i].targetSquare == Board.moveHistory.Peek().targetSquare) {
                moveScore += recaptureBonus;
            }

            // // checks
            // boardClass.MakeMove(moves[i]);
            // if (IsInCheck(boardClass, pieceColor ^ 24))
            // {
            //     moveScore += checkBonus;
            // }
            // boardClass.UndoMove();

            // promotions
            if (pieceType == Pawn) {
                if (moves[i].promotionPieceType != 0) {
                    moveScore += moveEvaluater.GetValue(moves[i].promotionPieceType);
                }
            }

            // moving to a spot with a pawn on it
            var neighbors = GetSurroundingIndicies(moves[i].targetSquare);
            if (pieceColor == White) {
                if ((neighbors[0] != -1)
                    && GetPieceType(boardClass.GetPiece(neighbors[0])) == Pawn
                    && GetPieceColor(boardClass.GetPiece(neighbors[0])) != pieceColor)
                    moveScore -= moveEvaluater.GetValue(pieceType);
                else if ((neighbors[2] != -1)
                    && GetPieceType(boardClass.GetPiece(neighbors[2])) == Pawn
                    && GetPieceColor(boardClass.GetPiece(neighbors[2])) != pieceColor)
                    moveScore -= moveEvaluater.GetValue(pieceType);
            }
            else {
                if ((neighbors[6] != -1)
                    && GetPieceType(boardClass.GetPiece(neighbors[6])) == Pawn
                    && GetPieceColor(boardClass.GetPiece(neighbors[6])) != pieceColor)
                    moveScore -= moveEvaluater.GetValue(pieceType);
                else if ((neighbors[8] != -1)
                    && GetPieceType(boardClass.GetPiece(neighbors[8])) == Pawn
                    && GetPieceColor(boardClass.GetPiece(neighbors[8])) != pieceColor)
                    moveScore -= moveEvaluater.GetValue(pieceType);
            }

            moveScores[i] = moveScore;
        }

        // order moves 
        for (int i = 0; i < moves.Count - 1; i++) {
            for (int j = i + 1; j > 0; j--) {
                if (moveScores[j - 1] < moveScores[j]) {
                    (moves[j], moves[j - 1]) = (moves[j - 1], moves[j]);
                    (moveScores[j], moveScores[j - 1]) = (moveScores[j - 1], moveScores[j]);
                }
            }
        }

        return moves;
    }

    public int Minimax(int depth, int alpha, int beta) {
        // iterative deepening check
        if (stopwatch.ElapsedMilliseconds > timeLimit) {
            timeEnded = true;
        }

        if (timeEnded) return 0;

        // technically its negamax
        if (depth == 0) return QuiescenceSearch(alpha, beta, maxDepth: 100);

        int nextTurn = Board.nextTurn;
        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, nextTurn);

        if (legalMoves.Count == 0) {
            GameEnd outcome = DetermineOutcome(boardClass, nextTurn);
            if (outcome == Checkmate) return -500000 - depth;
            else return 0; // stalemated
        }

        legalMoves = OrderMoves(legalMoves);

        int maxEval = negInf;
        foreach (Move move in legalMoves) {
            boardClass.MakeMove(move);
            int eval = -Minimax(depth - 1, -beta, -alpha);
            boardClass.UndoMove();
            maxEval = Math.Max(maxEval, eval);
            alpha = Math.Max(alpha, eval);
            if (beta <= alpha) break;
        }

        return maxEval;
    }

    public int QuiescenceSearch(int alpha, int beta, int maxDepth=100) {

        int currentEvaluation = moveEvaluater.EvaluateBoard();

        // too good of a position, opponent would not go here
        if (currentEvaluation >= beta) return beta;
        // can force a better position, so update best possible position to force
        alpha = Math.Max(alpha, currentEvaluation);

        if (currentEvaluation + deltaMargin + 900 < alpha) { // replace 900 with highest peice value
            return alpha;
        }

        // taking too long, so it returns
        if (maxDepth <= 0) {
            return alpha;
        }

        var legalCaptures = OrderMoves(GenerateAllPseudoLegalMoves(boardClass, Board.nextTurn, onlyCaptures: true));
        foreach (Move move in legalCaptures) {
            boardClass.MakeMove(move);
            if (IsInCheck(boardClass, Board.nextTurn ^ 24)) {
                boardClass.UndoMove();
                continue;
            }
            else {
                currentEvaluation = -QuiescenceSearch(-beta, -alpha, maxDepth-1);
                boardClass.UndoMove();
            }

            // exact same as a few lines above
            if (currentEvaluation >= beta) return beta;
            alpha = Math.Max(alpha, currentEvaluation);
        }

        return alpha; // best possible eval to force
    }
}
