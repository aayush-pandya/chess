namespace Chess.Base;

public static class Piece {
    public const int emptySquare = 0;
    public const int Pawn = 1;
    public const int Knight = 2;
    public const int Bishop = 3;
    public const int Rook = 4;
    public const int Queen = 5;
    public const int King = 6;

    public const int White = 8;
    public const int Black = 16;

    public const int isEnpassantSquare = 32;
    public const int hasMoved = 64;

    public static int GetPieceType(int piece) {
        return piece & 7;
    }

    public static int GetPieceColor(int piece) {
        return piece & 24;
    }

    public static int NoFlags(int piece) {
        return piece & 31;
    }
}
