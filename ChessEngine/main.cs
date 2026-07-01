using Chess.Interface;

namespace Chess;

// to build, use this
// dotnet publish -c Release -r osx-arm64 -p:PublishSingleFile=true
// the file will be in bin/release -> ... -> publish/ChessEngine

/*
Version 1:
- *1.0: Basic negamax, alpha-beta, quiescence search, and evaluation
- ?1.1-1.3 - changed eval function

Version 2:
- 2.0: Transposition tables added
- 2.1-2.3: attempted fixes
- 2.4T: remove accessing of transposition tables (revert)
- *2.4: re-add accessing, but remove the exact bound code for the flags
- *2.5: test if iterative deepening is the cause of the bug 
- ?2.6: detects repetition and 50 move rule
- ?2.7: bugfixes (broken)
- 2.8: revert and rest bugfix and retest

*/

public class Program {
    public static void Main(string[] args) {
        var uci = new UCIInterpreter();
        uci.Run();
    }
}
