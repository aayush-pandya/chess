using Chess.Interface;

namespace Chess;

public class Program {
    public static void Main(string[] args) {
        var uci = new UCIInterpreter();
        uci.Run();
    }
}
