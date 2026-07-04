using Chess.Interface;

namespace Chess;

// to build, use this
// dotnet publish -c Release -r osx-arm64 -p:PublishSingleFile=true
// the file will be in bin/release -> ... -> publish/ChessEngine

/*
Version 1:
- Basic negamax, alpha-beta, quiescence search, and evaluation

Version 2 - Transposition tables:
- 2.0: Transposition table without the exact bound code for the flags
- 2.1: Test if iterative deepening is the cause of the bug 
- 2.2: All transposition table bugs fixed
- 2.3: Detects repetition and 50 move rule. Also properly clears the transposition table before each new test.
- 2.4: Bugfixes and improvements

Version 3 - Improved evaluation function:
- 3.0: Differing piece values based on game state
- 3.1: Bishop and rook pair bonuses
- 



List of UCI (and custom) commands:
- uci
returns uciok and engine info

- ucinewgame
no return

- isready
returns readyok

- position ...
  - startpos [moves]
  no return

  - fen ... [moves]
  no return

    - moves
    no return

- go


*/

public class Program {
    public static void Main(string[] args) {
        var uci = new UCIInterpreter();
        uci.Run();
    }
}
