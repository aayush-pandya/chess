using System;
using System.Runtime.InteropServices;
using Chess.Base;

namespace Chess.Bot;

public class TranspositionTable {
    public TTPosition[] table;

    public TranspositionTable(int sizeMB=64) {
        table = new TTPosition[sizeMB * 1024 * 1024 / Marshal.SizeOf<TTPosition>()];
    }

    public void RecordEntry(ulong boardHash, int eval, Move move, byte depth, TTFlag tFlag) {
        table[boardHash % (ulong)table.Length] = new TTPosition(boardHash, eval, move, depth, tFlag);
    }
}

// data type for each entry
public struct TTPosition {
    public ulong zHash;
    public int eval;
    public byte depth;
    public TTFlag flag;
    public Move move;

    public TTPosition(ulong zHash, int eval, Move move, byte depth, TTFlag flag) {
        this.zHash = zHash;
        this.eval = eval;
        this.move = move;
        this.depth = depth;
        this.flag = flag;
    }
}

public enum TTFlag : byte {
    TTExact, // exact
    TTUpper, // alpha val
    TTLower  // beta val
}
