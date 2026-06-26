using Chess.Interface;

namespace Chess;

// to build, use this
// dotnet publish -c Release -r osx-arm64 -p:PublishSingleFile=true
// the file will be in bin/release ... until publish/ChessEngine

public class Program {
    public static void Main(string[] args) {
        var uci = new UCIInterpreter();
        uci.Run();
    }
}
