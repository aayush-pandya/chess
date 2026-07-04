using System;

using Chess.Bot;
using Chess.Base;

using static Chess.Base.Square;
using static Chess.Base.Piece;
using static Chess.Engine.LegalityChecker;

namespace Chess.Interface;

public class UCIInterpreter {
    public Board board;
    public ChessBot bot;

    private bool isWebTest;
    //r2qk2r/pp1nbppp/2p2n2/3pp3/3P4/2NBPP1P/PPP2P2/R1BQ1RK1 w kq - 2 9

    /*
    equal eval test: r6R/1kp5/1p4p1/1P4P1/1p4p1/1P4P1/5PK1/r6R w - - 0 1
    not equal (equal material) eval test: r6R/1kp3p1/1p4P1/1P6/1p4p1/1P4P1/5PK1/r6R w - - 0 1
    */

    public UCIInterpreter() {
        board = new Board();
        bot = new ChessBot(board);
    }

    public void Run() {
        isWebTest = false;
        string receivedUCI = "";

        while (receivedUCI != "quit") {
            receivedUCI = Console.ReadLine() ?? "";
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

                // manual input (custom)
                case "webtest":
                    isWebTest = true;
                    break;
                case "q":
                    ParseQ(receivedUCI);
                    break;
            }
            if (isWebTest) break;
            Console.Out.Flush();
        }
        if (isWebTest) RunWebTest();
    }

    public void UCICommand() {
        Console.WriteLine("uciok");
        Console.WriteLine("id name bob");
        Console.WriteLine("id author me");
    }

    public void ReadyCommand() {
        Console.WriteLine("readyok");
    }

    public void ParsePosition(string input) {
        string[] sections = input.Split(" ");

        board.ClearBoard();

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

    public void ParseGo(string input) {
        string[] commands = input.Split(" ");
        if (commands[1] == "movetime") {
            bot.SelectMove(int.Parse(commands[2]));
            bot.SetColor(Board.nextTurn);
            Move botMove = bot.SelectMove();
            board.MakeMove(botMove);
            Console.WriteLine("bestmove " + MoveToUCI(botMove));
        }
    }

    public void ParseQ(string input) {
        string[] sections = input.Split(" ");

        if (sections[1] == "eval") {
            if (sections[2] == "static") { // static eval at pos
                Console.WriteLine(bot.GetStaticEval());
            }
            else { // searched eval
                try {
                    Console.WriteLine(bot.GetEval(int.Parse(sections[2])));
                }
                catch {
                    Console.WriteLine($"no eval type for '{sections[2]}'");
                }
            }
        }
        else if (sections[1] == "d") {
            PrintBoard();
        }
        else if (sections[1] == "get") {
            
        }
        else if (sections[1] == "set") {
            /*
            settings:
            gametype [normal, ...]
            eprint
            bongcloud
            */
        }
    }

    public void PrintBoard() {
        foreach (int i in board.GetBoard()) {
            Console.Write(i);
            Console.Write(" ");
        }
    }

    public void RunWebTest() {
        Console.WriteLine("Loading web test...");

        // resetting everything
        board.ClearBoard();
        board.ResetData();
        Board.zobristHash = 0;
        board.ReadFEN("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1");
        bot.Reset();

        // controls
        Console.WriteLine("Input the amount of time to search for: ");
        int searchTime = int.Parse(Console.ReadLine() ?? "500");
        Console.WriteLine("Which color is the opponent playing as?");
        int botColor = ((Console.ReadLine() ?? "white").ToLower() == "white") ? Black : White;
        bot.SetColor(botColor);

        Console.WriteLine("The game is starting.\n");
        Console.WriteLine("==========================================\n");
        
        if (botColor == White) {
            Move botMove = bot.SelectMove(moveTime: searchTime);
            Console.WriteLine("Bot's move: " + MoveToUCI(botMove));
            board.MakeMove(botMove);
            Console.WriteLine();
        }

        while (true) {
            if (Board.nextTurn == botColor) {
                Move botMove = bot.SelectMove(moveTime: searchTime);
                board.MakeMove(botMove);
                Console.WriteLine("Bot's move: " + MoveToUCI(botMove));
            }
            else {
                Console.WriteLine("Enter a move:");
                Move userMove = UCIToMove((Console.ReadLine() ?? "").ToLower());
                bool isLegal = IsLegal(board, userMove.startingSquare, userMove.targetSquare);

                if (isLegal) {
                    board.MakeMove(userMove);
                }
                else {
                    Console.WriteLine("Illegal move, try again.");
                }

            }
            Console.WriteLine();

            // if (IsGameOver(board)) {
            //     Console.WriteLine("Game over.");
            //     break;
            // }
        }
    }

    public Move UCIToMove(string uci) {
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

    public string MoveToUCI(Move move) {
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
