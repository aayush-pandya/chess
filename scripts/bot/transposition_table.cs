using System;
using Chess;

// help
public class TranspositionTable {
    
}

public struct TTPosition {
    public ulong zKey;
    public int eval;
    public Move move;
    public byte depth;
    public byte flag;

    public TTPosition(ulong zKey, int eval, Move move, byte depth, byte flag) {
        this.zKey = zKey;
        this.eval = eval;
        this.move = move;
        this.depth = depth;
        this.flag = flag;
    }
}