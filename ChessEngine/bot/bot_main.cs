using System;

using Chess.Base;

using static Chess.Base.Piece;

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
        moveSearcher = new Search(boardClass, moveEvaluater, 500);
    }

    public void SetColor(int color) {
        pieceColor = color;
    }

    public Move SelectMove(int moveTime = 500) {
        moveSearcher.SetTime(moveTime);
        return moveSearcher.SelectMoveIteratively(pieceColor);
    }

    public int GetEval(int searchTime = 500) {
        moveSearcher.SetTime(searchTime);
        moveSearcher.SelectMoveIteratively(pieceColor);
        return moveSearcher.lastEval;
    }

    public int GetStaticEval() {
        return moveEvaluater.EvaluateBoard();
    }

    public void Reset() {
        moveEvaluater.ResetNumPositionsEvaluated();
        moveSearcher.Reset();
    }
}
