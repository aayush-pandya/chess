namespace Chess.Base;

public static class Square {
	public static readonly int[] SQUARES = {
		 0,  1,  2,  3,  4,  5,  6,  7,
		 8,  9, 10, 11, 12, 13, 14, 15,
		16, 17, 18, 19, 20, 21, 22, 23,
		24, 25, 26, 27, 28, 29, 30, 31,
		32, 33, 34, 35, 36, 37, 38, 39,
		40, 41, 42, 43, 44, 45, 46, 47,
		48, 49, 50, 51, 52, 53, 54, 55,
		56, 57, 58, 59, 60, 61, 62, 63,
	};

	public static readonly string[] SQUARE_NAMES = [
		"a8", "b8", "c8", "d8", "e8", "f8", "g8", "h8",
		"a7", "b7", "c7", "d7", "e7", "f7", "g7", "h7",
		"a6", "b6", "c6", "d6", "e6", "f6", "g6", "h6",
		"a5", "b5", "c5", "d5", "e5", "f5", "g5", "h5",
		"a4", "b4", "c4", "d4", "e4", "f4", "g4", "h4",
		"a3", "b3", "c3", "d3", "e3", "f3", "g3", "h3",
		"a2", "b2", "c2", "d2", "e2", "f2", "g2", "h2",
		"a1", "b1", "c1", "d1", "e1", "f1", "g1", "h1",
	];

	// x, y
	public static readonly int[][] knightDirections = [
		[-1, 2], [1, 2],
		[-2, 1], [2, 1],
		[-1, -2], [1, -2],
		[-2, -1], [2, -1]
	];

	public static readonly int[][] bishopDirections = [
		[-1, 1], // up and left
		[1, 1], // up and right
		[1, -1], // down and right
		[-1, -1], // down and left
	];

	public static readonly int[][] rookDirections = [
		[0, 1], // up
		[1, 0], // right
		[0, -1], // down
		[-1, 0], // left
	];

	public static readonly int[][] queenDirections = [
		[-1, 1], // up and left
		[1, 1], // up and right
		[1, -1], // down and right
		[-1, -1], // down and left
        [0, 1], // up
		[1, 0], // right
		[0, -1], // down
		[-1, 0], // left
	];

	public static int SQNameToIndex(string name) {
		return Array.IndexOf(SQUARE_NAMES, name);
	}

	public static string SQIndexToName(int index) {
		return SQUARE_NAMES[index];
	}

	public static int GetSquare(int file_index, int rank_index) {
		return file_index + (rank_index * 8);
	}

	public static int GetFileIndex(int index) {
		return index % 8;
	}

	public static int GetRankIndex(int index) {
		return (int)Math.Floor(index / 8.0);
	}

	public static int[] GetSurroundingIndicies(int index) {
		// for pawn and king
		var moves = new int[]
		{
			index - 9,  index - 8,  index - 7,
			index - 1,  index,      index + 1,
			index + 7,  index + 8,  index + 9
		};

		if (index <= 7) { moves[2] = -1; moves[1] = -1; moves[0] = -1; } // top
		else if (index >= 56) { moves[8] = -1; moves[7] = -1; moves[6] = -1; } // bottom

		if (index % 8 == 0) { moves[6] = -1; moves[3] = -1; moves[0] = -1; } // left
		else if (index % 8 == 7) { moves[2] = -1; moves[5] = -1; moves[8] = -1; } // right

		return moves;
	}

	public static int GetManhattanDistance(int start, int end) {
		// number of orthogonal steps (king without diagonal)
		return Math.Abs(GetFileIndex(start) - GetFileIndex(end))
			+ Math.Abs(GetRankIndex(start) - GetRankIndex(end));
	}

	public static int GetKingDistance(int start, int end) {
		// number of king steps
		return Math.Max(
			Math.Abs(GetFileIndex(start) - GetFileIndex(end)),
			Math.Abs(GetRankIndex(start) - GetRankIndex(end))
		);
	}

	public static int GetKnightDistance(int start, int end) {
		// good luck
		// https://math.stackexchange.com/questions/3270282/chess-board-knight-distance
		return 0;
	}
}
