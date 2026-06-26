using System;
using Chess;
using static Chess.Base.Square;
using static Chess.Engine.LegalityChecker;
using static Chess.Base.Piece;
using Chess.Bot;

namespace Chess.Interface;

public class WebTest {
    /*
    public static void Main(string[] args) {
        //dotnet clean && dotnet run --property:OutputType=Exe

        int[] startingPos = new int[64]
        {
            20, 18, 19, 21, 22, 19, 18, 20,
            17, 17, 17, 17, 17, 17, 17, 17,
            0,  0,  0,  0,  0,  0,  0,  0,
            0,  0,  0,  0,  0,  0,  0,  0,
            0,  0,  0,  0,  0,  0,  0,  0,
            0,  0,  0,  0,  0,  0,  0,  0,
            9,  9,  9,  9,  9,  9,  9,  9,
            12, 10, 11, 13, 14, 11, 10, 12,
        };

        int[] checkmate_test = new int[64]
        {
0, 0, 0, 0, 0, 0, 0, 20, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 9, 9, 9, 0, 0, 0, 0, 0, 0, 14, 0, 0, 0, 0, 0, 0        };

        string color = Console.ReadLine();
        int ccolor=Black;
        if (color == "White")ccolor =White;

        Board board = new Board();
        ChessBot bot = new ChessBot(board, pieceColor_: ccolor);
        Console.WriteLine("connected");

        int i = 0;
        foreach (int pos in startingPos) {
            board.AddPiece(i, pos);
            i++;
        }

        while (true) {
            Console.WriteLine("enter a move ");
            string userMove = Console.ReadLine().ToLower();

            int startingSquare = SQNameToIndex(userMove.Substring(0, 2));
            int targetSquare = SQNameToIndex(userMove.Substring(2, 2));
            int promotionPieceType = 0;

            Console.WriteLine("your move was:");
            Console.WriteLine(startingSquare);
            Console.WriteLine(targetSquare);

            if (userMove.Length > 4) {
                Console.WriteLine("enter a piece type to promote: ");
                string p = Console.ReadLine();

                switch (p) {
                    case "r": promotionPieceType = Rook; break;
                    case "b": promotionPieceType = Bishop; break;
                    case "q": promotionPieceType = Queen; break;
                    case "k": case "n": promotionPieceType = Knight; break;
                    default: promotionPieceType = Queen; break;
                }
            }

            bool isLegal = IsLegal(board, startingSquare, targetSquare);

            if (isLegal) {
                Move move = new Move(startingSquare, targetSquare, promotionPieceType);
                board.MakeMove(move);

                Move botMove = bot.SelectMove();
                board.MakeMove(botMove);
                Console.WriteLine(SQIndexToName(botMove.startingSquare));
                Console.WriteLine(SQIndexToName(botMove.targetSquare));
            }
            else {
                Console.WriteLine("illegal move try again");
            }
        }
    }
    */
}
