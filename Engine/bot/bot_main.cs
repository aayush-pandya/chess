using System;
using System.Diagnostics;
using Chess;

using static Chess.Piece;

namespace Chess.Bot;

public class ChessBot {
    public int pieceColor; // the color the bot plays as
    public Board boardClass;
    public Evaluation moveEvaluater;
    public Search moveSearcher;

    public ChessBot(Board boardClass_, int pieceColor_ = Black) {
        pieceColor = pieceColor_;
        boardClass = boardClass_;

        moveEvaluater = new Evaluation(boardClass);
        moveSearcher = new Search(boardClass, moveEvaluater, 50);
    }

    public void SetColor(int color) {
        pieceColor = color;
    }

    public Move SelectMove(int moveTime=50) {
        moveSearcher.SetTime(moveTime);
        return moveSearcher.SelectMoveIteratively(pieceColor);
    }

    public void Reset() {
        moveEvaluater.ResetNumPositionsEvaluated();
        moveSearcher.lastEval = 0;
        moveSearcher.depthReached = 1;
    }
}
