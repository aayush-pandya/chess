using System;
using Chess;
using static Chess.Square;
using static Chess.LegalityChecker;
using static Chess.Piece;
using Chess.Bot;

namespace Chess;


public class web_test
{
    public static void Main(string[] args)
    {
        Board board = new Board();
        ChessBot bot = new ChessBot(board);
        Console.WriteLine("connected");

        while (true)
        {
			Console.WriteLine("enter a move ");
			string userMove = Console.ReadLine().ToLower();

            int startingSquare = SQNameToIndex(userMove.Substring(0, 2));
            int targetSquare = SQNameToIndex(userMove.Substring(2, 2));
            int promotionPieceType = 0;

            if (userMove.Length > 4)
            {
                Console.WriteLine("enter a piece type to promote: ");
                string p = Console.ReadLine();

                switch (p)
                {
                    case "r": promotionPieceType = Rook; break;
                    case "b": promotionPieceType = Bishop; break;
                    case "q": promotionPieceType = Queen; break;
                    case "k": case "n": promotionPieceType = Knight; break;
                    default: promotionPieceType = Queen; break;
                }
            }

            bool isLegal = IsLegal(board, startingSquare, targetSquare);

            if (isLegal)
            {
                Move move = new Move(startingSquare, targetSquare, promotionPieceType);
                board.MakeMove(move);

                Move botMove = bot.SelectMove();
                board.MakeMove(botMove);
                Console.WriteLine(SQIndexToName(botMove.startingSquare));
                Console.WriteLine(SQIndexToName(botMove.targetSquare));
            }
        }
    }
}
