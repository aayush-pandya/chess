using System;
using System.Collections.Generic;
using Chess;

using static Chess.LegalityChecker;
using static Chess.Piece;

namespace Chess.Bot;

public class ChessBot {
    public int pieceColor; // the color the bot plays as
    public Board boardClass;
    public Evaluation moveEvaluater;
    public Search moveSearcher;

    public int captureDifferenceMultiplier;
    public int recaptureBonus;
    public int checkBonus;

    public int maxDepth;

    public ChessBot(Board boardClass_, int pieceColor_ = Black) {
        pieceColor = pieceColor_;
        boardClass = boardClass_;

        moveEvaluater = new Evaluation(boardClass);
        moveSearcher = new Search(boardClass, moveEvaluater);

        // tuning values
        captureDifferenceMultiplier = 2;
        recaptureBonus = 30;
        checkBonus = 75;
    }

    ////////////////////////////////////////////////

    public Move SelectMove() {
        moveEvaluater.ResetNumPositionsEvaluated();
        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, pieceColor);
        legalMoves = moveSearcher.OrderMoves(legalMoves);

        Move bestMove = legalMoves[0];
        int bestEval = pieceColor == White ? Search.negInf : Search.posInf;

        int alpha = Search.negInf;
        int beta = Search.posInf;

        foreach (Move move in legalMoves) {
            boardClass.MakeMove(move);
            int eval = moveSearcher.Minimax(4, alpha, beta);
            boardClass.UndoMove();

            if (pieceColor == White) {
                if (eval > bestEval) {
                    bestMove = move;
                    bestEval = eval;
                }
                alpha = Math.Max(alpha, bestEval);
            }
            else {
                if (eval < bestEval) {
                    bestMove = move;
                    bestEval = eval;
                }
                beta = Math.Min(beta, bestEval);
            }

            if (beta <= alpha) {
                break;
            }
        }

        return bestMove;
    }
}
