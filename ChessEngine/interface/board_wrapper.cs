// using Godot;
// using System;
// using System.Collections.Generic;
// using Chess;

// using Chess.Bot;

// using static Chess.LegalityChecker;
// using static Chess.Square;
// using static Chess.Piece;

// public partial class board_wrapper : Node {
// 	Board board = new Board();
// 	ChessBot bot;

// 	public override void _Ready() {
// 		bot = new ChessBot(board);
// 		GD.Print("board wrapper connected");
// 		GD.Print("bot connected");
// 	}

// 	public bool MakeMove(int startingSquare, int targetSquare, int promotionPieceType) {
// 		// move
// 		Move move = new Move(startingSquare, targetSquare, promotionPieceType);
// 		if (!IsLegal(board, startingSquare, targetSquare)) return false;

// 		board.MakeMove(move);
// 		return true;
// 	}

// 	public long MakeBotMove() {
// 		Move botMove = bot.SelectMove();
// 		board.MakeMove(botMove);

// 		GD.Print("Eval: " + bot.moveSearcher.lastEval);

// 		return bot.moveEvaluater.GetNumPositionsLastEvaluated();
// 	}

// 	public int GetDepth() {
// 		return bot.moveSearcher.depthReached;
// 	}

// 	public void SetBotColor(string color) {
// 		if (color.ToLower() == "white") {
// 			bot.SetColor(White);
// 		}
// 		else {
// 			bot.SetColor(Black);
// 		}
// 	}

// 	public void SetBoard(Godot.Collections.Array gdBoard) {
// 		int index = 0;
// 		foreach (int piece in gdBoard) {
// 			board.AddPiece(index, piece);
// 			index++;
// 		}
// 	}

// 	public Godot.Collections.Array<int> GetBoard() {
// 		Godot.Collections.Array<int> gdBoard = [.. board.GetBoard()];
// 		return gdBoard;
// 	}

// 	public Godot.Collections.Array<int> GetPseudoLegalMoves(int startingSquare) {
// 		var moves = GeneratePseudoLegalMoves(board, startingSquare);
// 		var gdMoves = new List<int>();

// 		foreach (Move move in moves) {
// 			gdMoves.Add(move.targetSquare);
// 		}

// 		return ArrayToGD(gdMoves);
// 	}

// 	public string GetOutcome(bool color) {
// 		int pieceColor = color ? White : Black;
// 		return DetermineOutcome(board, pieceColor).ToString();
// 	}

// 	// conversions between c# and godot

// 	public Godot.Collections.Array<int> ArrayToGD(List<int> arr) {
// 		Godot.Collections.Array<int> gd = [.. arr];
// 		return gd;
// 	}

// 	public int GDConvertIndex(int posX, int posY, int tileSize) {
// 		// gd board coords to c#
// 		return GetSquare(posX / tileSize, posY / tileSize) - 8 - 1;
// 	}

// 	public double GetCSMemory() {
// 		return GC.GetTotalMemory(false) / 1024.0;
// 	}

// }
