// frontend only. do not optimize

namespace GDChess;

public enum Outcome {
    WhiteWin = 1,
    BlackWin = -1,
    Draw = 0,
}

public enum GameEnd {
    Checkmate,
    Stalemate,
    InsufficientMaterial,
    ThreefoldRepetition, // draw has to be claimed
    FivefoldRepetition, // forced
    FiftyMoveRule, // draw has to be claimed
    SeventyFiveMoveRule, // forced
    Ongoing, // hasn't ended yet

    Resignation,
    Timeout,
    AgreedDraw,
    KingCapture // variant ending
}
