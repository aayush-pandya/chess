using System;
using Chess;
using static Chess.Square;
using static Chess.Piece;
using Chess.Bot;

namespace Chess;

public class UCIRunner {
    public static Board board;
    public static ChessBot bot;

    public static void Main(string[] args) {
        board = new Board();
        bot = new ChessBot(board);

        string receivedUCI = "";

        while (receivedUCI != "quit") {
            receivedUCI = Console.ReadLine().ToLower();
            string[] commands = receivedUCI.Split(" ");

            switch (commands[0]) {
                case "uci":
                    UCICommand();
                    break;
                case "ucinewgame":
                    bot.Reset();
                    break;
                case "isready":
                    ReadyCommand();
                    break;
                case "position":
                    ParsePosition(receivedUCI);
                    break;
                case "go":
                    ParseGo(receivedUCI);
                    break;
            }

            Console.Out.Flush();
        }
    }

    public static void UCICommand() {
        Console.WriteLine("uciok");
        Console.WriteLine("id name bob");
        Console.WriteLine("id author me");
    }

    public static void ReadyCommand() {
        Console.WriteLine("readyok");
    }

    public static void ParsePosition(string input) {
        string[] sections = input.Split(" ");

        if (sections[1] == "startpos") {
            board.ReadFEN("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1");
        }
        else if (sections[1] == "fen") {

            board.ReadFEN(sections[2] + " " + sections[3] + " " + sections[4] + " " + sections[5] + " " + sections[6] + " " + sections[7]);
        }

        if (input.Contains("moves")) {
            int movesIndex = input.IndexOf("moves") + 6;
            string[] moves = input.Substring(movesIndex).Split(" ");

            foreach (string playedMove in moves) {
                board.MakeMove(UCIToMove(playedMove));
            }
        }
    }

    public static void ParseGo(string input) {
        string[] commands = input.Split(" ");
        if (commands[1] == "movetime") {
            bot.SelectMove(int.Parse(commands[2]) - 10);
            Move botMove = bot.SelectMove();
            board.MakeMove(botMove);
            Console.WriteLine("bestmove " + MoveToUCI(botMove));
        }
    }

    public static Move UCIToMove(string uci) {
		int promotionPieceType = emptySquare;

		if (uci.Length > 4) {
			switch (uci[4]) {
				case 'q': promotionPieceType = Queen; break;
				case 'r': promotionPieceType = Rook; break;
				case 'n': promotionPieceType = Knight; break;
				case 'b': promotionPieceType = Bishop; break;                        
			}
		}

		Move move = new Move(
			SQNameToIndex(uci.Substring(0, 2)),
			SQNameToIndex(uci.Substring(2, 2)),
			promotionPieceType
		);
		return move;
	}

    public static string MoveToUCI(Move move) {
        string startingSquare = SQIndexToName(move.startingSquare);
        string targetSquare = SQIndexToName(move.targetSquare);
        string promotionPieceType = "";

        switch (move.promotionPieceType) {
            case Queen: promotionPieceType = "q"; break;
            case Rook: promotionPieceType = "r"; break;
            case Knight: promotionPieceType = "n"; break;
            case Bishop: promotionPieceType = "b"; break;                        
        }

        return startingSquare + targetSquare + promotionPieceType;
    }
}
