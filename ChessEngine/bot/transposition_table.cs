using System;
using System.Runtime.InteropServices;
using Chess.Base;

namespace Chess.Bot;

public class TranspositionTable {
    TTPosition[] table;

    public TranspositionTable(int sizeMB=64) {
        table = new TTPosition[sizeMB * 1024 * 1024 / Marshal.SizeOf<TTPosition>()];
    }
}

public struct TTPosition {
    public ulong zHash;
    public int eval;
    public Move move;
    public byte depth;
    public byte flag;

    public TTPosition(ulong zHash, int eval, Move move, byte depth, byte flag) {
        this.zHash = zHash;
        this.eval = eval;
        this.move = move;
        this.depth = depth;
        this.flag = flag;
    }
}

public static class ZobristHash {
    public static void GetZobristHash(Board board) {
        
    }
}