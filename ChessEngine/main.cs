using Chess.Interface;

namespace Chess;

// to build, use this
// dotnet publish -c Release -r osx-arm64 -p:PublishSingleFile=true
// the file will be in bin/release -> ... -> publish/ChessEngine

/*
Version 1:
- Basic negamax, alpha-beta, quiescence search, and evaluation

Version 2:
- 2.0: Transposition table without the exact bound code for the flags
- 2.1: Test if iterative deepening is the cause of the bug 
- 2.2: All transposition table bugs fixed
- 2.3: Detects repetition and 50 move rule. Also properly clears the transposition table before each new test.
- 
*/

public class Program {
    public static void Main(string[] args) {
        var uci = new UCIInterpreter();
        uci.Run();
    }
}
