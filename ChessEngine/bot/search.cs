using System;
using System.Diagnostics;

using Chess.Base;

using static Chess.Engine.LegalityChecker;
using static Chess.Base.GameEnd;
using static Chess.Base.Piece;
using static Chess.Base.Square;
using static Chess.Bot.TTFlag;

namespace Chess.Bot;

public class Search {
    Board boardClass;
    Evaluation moveEvaluater;
    TranspositionTable transpositionTable;

    public Stopwatch stopwatch = new Stopwatch();
    public bool timeEnded = false;
    public int timeLimit = 5000;

    // tuning
    public int captureDifferenceMultiplier = 2;
    public int recaptureBonus = 30;
    public int checkBonus = 75;
    public int deltaMargin = 200; // for delta pruning in quiescence search

    public static int posInf = 999999;
    public static int negInf = -999999;

    // just for displaying
    public int lastEval = 0;
    public int depthReached = 1;

    public Search(Board boardClass_, Evaluation moveEvaluater_, int timeLimit_) {
        boardClass = boardClass_;
        moveEvaluater = moveEvaluater_;
        timeLimit = timeLimit_;
        transpositionTable = new TranspositionTable(32);
    }

    public void SetTime(int searchTime) {
        timeLimit = searchTime;
    }

    public Move SelectMove(int pieceColor, int depth) {
        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, pieceColor);
        legalMoves = OrderMoves(legalMoves);

        Move bestMove = legalMoves[0];

        int bestEval = negInf; // bad for both
        int alpha = negInf;
        int beta = posInf;

        foreach (Move move in legalMoves) {
            boardClass.MakeMove(move, isInSearch: true);
            int eval = -Minimax(depth, -beta, -alpha);
            boardClass.UndoMove();

            if (eval > bestEval) {
                bestMove = move;
                bestEval = eval;
            }
            alpha = Math.Max(alpha, eval);

            if (beta <= alpha) {
                break;
            }
        }

        lastEval = (pieceColor == White) ? bestEval : -bestEval; // for displaying the eval later
        return bestMove;
    }

    public Move SelectMoveIteratively(int pieceColor) {
        moveEvaluater.ResetNumPositionsEvaluated();
        stopwatch.Restart();
        timeEnded = false;

        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, pieceColor);
        legalMoves = OrderMoves(legalMoves);
        Move bestMove = legalMoves[0];

        for (int depth = 1;; depth++) {
            Move selectedMove = SelectMove(pieceColor, depth);
            //Console.WriteLine("Eval: " + lastEval);
            if (timeEnded) {
                depthReached = depth - 1;
                break;
            }
            bestMove = selectedMove;
        }

        stopwatch.Stop();
        return bestMove;
    }

    public List<Move> OrderMoves(List<Move> moves, Move? knownTTBestMove = null) {
        var moveScores = new int[moves.Count];

        for (int i = 0; i < moveScores.Length; i++) {
            int moveScore = 0;
            int piece = boardClass.GetPiece(moves[i].startingSquare);
            int pieceType = GetPieceType(piece);
            int pieceColor = GetPieceColor(piece);
            int captureType = GetPieceType(boardClass.GetPiece(moves[i].targetSquare));

            // already know best move
            if (knownTTBestMove != null) {
                Move knownMove = knownTTBestMove.Value;
                if (moves[i].startingSquare == knownMove.startingSquare && moves[i].targetSquare == knownMove.targetSquare && moves[i].promotionPieceType == knownMove.promotionPieceType) {
                    moveScore += 200000;
                }
            }

            // captures
            if (captureType != emptySquare || (piece & 32) == isEnpassantSquare) {
                moveScore += ((10 * moveEvaluater.GetValueOpening(captureType)) - moveEvaluater.GetValueOpening(pieceType)) * captureDifferenceMultiplier;
            }

            // recpatures
            if (Board.moveHistory.Count > 0 && moves[i].targetSquare == Board.moveHistory.Peek().targetSquare) {
                moveScore += recaptureBonus;
            }

            // promotions
            if (pieceType == Pawn) {
                if (moves[i].promotionPieceType != 0) {
                    moveScore += moveEvaluater.GetValueOpening(moves[i].promotionPieceType);
                }
            }

            // moving to a spot attacked by a pawn
            var neighbors = GetSurroundingIndicies(moves[i].targetSquare);
            if (pieceColor == White) {
                if ((neighbors[0] != -1)
                    && GetPieceType(boardClass.GetPiece(neighbors[0])) == Pawn
                    && GetPieceColor(boardClass.GetPiece(neighbors[0])) != pieceColor)
                    moveScore -= moveEvaluater.GetValueOpening(pieceType);
                else if ((neighbors[2] != -1)
                    && GetPieceType(boardClass.GetPiece(neighbors[2])) == Pawn
                    && GetPieceColor(boardClass.GetPiece(neighbors[2])) != pieceColor)
                    moveScore -= moveEvaluater.GetValueOpening(pieceType);
            }
            else {
                if ((neighbors[6] != -1)
                    && GetPieceType(boardClass.GetPiece(neighbors[6])) == Pawn
                    && GetPieceColor(boardClass.GetPiece(neighbors[6])) != pieceColor)
                    moveScore -= moveEvaluater.GetValueOpening(pieceType);
                else if ((neighbors[8] != -1)
                    && GetPieceType(boardClass.GetPiece(neighbors[8])) == Pawn
                    && GetPieceColor(boardClass.GetPiece(neighbors[8])) != pieceColor)
                    moveScore -= moveEvaluater.GetValueOpening(pieceType);
            }

            moveScores[i] = moveScore;
        }

        // order moves 
        for (int i = 0; i < moves.Count - 1; i++) {
            for (int j = i + 1; j > 0; j--) {
                if (moveScores[j - 1] < moveScores[j]) {
                    (moves[j], moves[j - 1]) = (moves[j - 1], moves[j]);
                    (moveScores[j], moveScores[j - 1]) = (moveScores[j - 1], moveScores[j]);
                }
            }
        }

        return moves;
    }

    // technically its negamax not minimax
    public int Minimax(int depth, int alpha, int beta) {
        // iterative deepening check
        if (stopwatch.ElapsedMilliseconds > timeLimit) timeEnded = true;
        if (timeEnded) return 0;

        // outcome
        if (CheckRepetitionDraw()) return 0;
        if ((Board.clocks & 0xFFFF) >= 100) return 0;

        // transposition tables
        TTFlag tFlag = TTUpper;
        Move bestMove = new Move();
        ulong currentHash = Board.zobristHash;

        TTPosition tEntry = transpositionTable.table[currentHash % (ulong)transpositionTable.table.Length];
        if (tEntry.zHash == currentHash) {
            if (tEntry.depth >= depth) {
                if (tEntry.flag == TTExact) return tEntry.eval;
                else if (tEntry.flag == TTUpper && tEntry.eval <= alpha) return tEntry.eval;
                else if (tEntry.flag == TTLower && tEntry.eval >= beta) return tEntry.eval;
            }
            bestMove = tEntry.move;
        }

        if (depth == 0) {
            int qEval = QuiescenceSearch(alpha, beta, maxDepth: 100);
            return qEval;
        }

        int nextTurn = Board.nextTurn;
        List<Move> legalMoves = GenerateAllLegalMoves(boardClass, nextTurn);

        // game ended
        if (legalMoves.Count == 0) {
            GameEnd outcome = DetermineOutcome(boardClass, nextTurn);
            if (outcome == Checkmate) return -500000 - depth;
            else return 0; // stalemate
        }

        legalMoves = OrderMoves(legalMoves, bestMove); // update to accout for bestmove

        int maxEval = negInf;
        foreach (Move move in legalMoves) {
            boardClass.MakeMove(move, isInSearch: true);
            int eval = -Minimax(depth - 1, -beta, -alpha);
            boardClass.UndoMove();

            maxEval = Math.Max(maxEval, eval);

            if (eval >= beta) {
                if (!timeEnded) transpositionTable.RecordEntry(currentHash, beta, move, (byte)depth, TTLower);
                return beta;
            }
            if (eval > alpha) {
                alpha = eval;
                tFlag = TTExact; // new best move
                bestMove = move;
            }
        }

        if (!timeEnded) transpositionTable.RecordEntry(currentHash, alpha, bestMove, (byte)depth, tFlag);
        return alpha;
    }

    public int QuiescenceSearch(int alpha, int beta, int maxDepth = 100) {
        int currentEvaluation = moveEvaluater.EvaluateBoard();
        ulong currentHash = Board.zobristHash;

        // too good of a position, opponent would not go here
        if (currentEvaluation >= beta) {
            if (!timeEnded) transpositionTable.RecordEntry(currentHash, beta, new Move(), depth: 0, TTLower);
            return beta;
        }
        // can force a better position, so update best possible position to force
        alpha = Math.Max(alpha, currentEvaluation);

        // delta pruning
        // even with capturing the most valuable piece available, you still can't be winning
        // lowers in importance near endgame
        if (currentEvaluation + deltaMargin + 1000 < alpha) { // replace 900 with highest piece value
            if (!timeEnded) transpositionTable.RecordEntry(currentHash, alpha, new Move(), depth: 0, TTUpper);
            return alpha;
        }

        var legalCaptures = OrderMoves(GenerateAllPseudoLegalMoves(boardClass, Board.nextTurn, onlyCaptures: true));
        var qFlag = TTUpper;

        foreach (Move move in legalCaptures) {
            boardClass.MakeMove(move, isInSearch: true);
            if (IsInCheck(boardClass, Board.nextTurn ^ 24)) {
                boardClass.UndoMove();
                continue;
            }
            else {
                currentEvaluation = -QuiescenceSearch(-beta, -alpha, maxDepth - 1);
                boardClass.UndoMove();
            }

            // exact same as a few lines above
            if (currentEvaluation >= beta) {
                if (!timeEnded) transpositionTable.RecordEntry(currentHash, beta, new Move(), depth: 0, TTLower);
                return beta;
            }

            if (currentEvaluation > alpha) {
                alpha = currentEvaluation;
                qFlag = TTExact;
            }
        }

        if (!timeEnded) transpositionTable.RecordEntry(currentHash, alpha, new Move(), depth: 0, qFlag);
        return alpha; // best possible eval to force
    }

    public void Reset() {
        lastEval = 0;
        depthReached = 1;
        timeEnded = false;
        transpositionTable.Reset();
    }
}
