using Chess;

using static Chess.Base.Piece;
using static Chess.Base.Square;
using static Chess.Base.ZobristHash;

namespace Chess.Base;

public partial class Board {
    public void MakeMove(Move move, bool isInSearch=false) {
        // save a copy of everything
        int[] newBoard = (int[])board.Clone();
        boardHistory.Push(newBoard);
        clockHistory.Push(clocks);
        castlingAvailabilityHistory.Push(castlingAvailability);
        if (!isInSearch) zHashHistory.Push(zobristHash);

        // update clocks
        ushort fullmoveClock = (ushort)(clocks & 0xFFFF);
        ushort halfmoveClock = (ushort)(clocks >> 16);

        halfmoveClock++;
        if ((board[move.startingSquare] & 7) == Pawn || (board[move.targetSquare] & 7) != emptySquare) halfmoveClock = 0;
        if (nextTurn == Black) fullmoveClock++;
        clocks = (uint)((halfmoveClock << 16) | fullmoveClock);

        // reset flag-based hashes
        // if ((castlingAvailability & 0b1000) > 0) zobristHash ^= castlingAvailabilityHashes[0];
        // if ((castlingAvailability & 0b0100) > 0) zobristHash ^= castlingAvailabilityHashes[1];
        // if ((castlingAvailability & 0b0010) > 0) zobristHash ^= castlingAvailabilityHashes[2];
        // if ((castlingAvailability & 0b0001) > 0) zobristHash ^= castlingAvailabilityHashes[3];

        ////////// move //////////

        // en passant
        if ((GetPieceType(board[move.startingSquare]) == Pawn) && ((board[move.targetSquare] & 32) == isEnpassantSquare)) {
            RemovePiece(GetSquare(GetFileIndex(move.targetSquare), GetRankIndex(move.startingSquare)));
            // zobristHash ^= enpassantFileHashes[GetFileIndex(move.targetSquare)];
        }

        ClearBoardFlags(isEnpassantSquare);
        if ((Math.Abs(move.startingSquare - move.targetSquare) == 16) && GetPieceType(board[move.startingSquare]) == Pawn) {
            SetFlag((move.startingSquare + move.targetSquare) / 2, isEnpassantSquare);
            // zobristHash ^= enpassantFileHashes[GetFileIndex(move.targetSquare)];
        }

        // castling (assumes its legal)
        if ((GetPieceType(board[move.startingSquare]) == King) && (Math.Abs(move.startingSquare - move.targetSquare) == 2)) {
            int pieceColor = GetPieceColor(board[move.startingSquare]);

            // hardcoded values because im too lazy
            // kingside castling
            if (move.startingSquare < move.targetSquare) {
                if (pieceColor == White && ((castlingAvailability & 0b1000) > 0)) {
                    board[61] = board[63];
                    RemovePiece(63);
                    SetFlag(61, hasMoved);
                }
                else if (pieceColor == Black && ((castlingAvailability & 0b0010) > 0)) {
                    board[5] = board[7];
                    RemovePiece(7);
                    SetFlag(5, hasMoved);
                }
            }
            else // queenside castling
            {
                if (pieceColor == White && ((castlingAvailability & 0b0100) > 0)) {
                    board[59] = board[56];
                    RemovePiece(56);
                    SetFlag(59, hasMoved);
                }
                else if (pieceColor == Black && ((castlingAvailability & 0b0001) > 0)) {
                    board[3] = board[0];
                    RemovePiece(0);
                    SetFlag(3, hasMoved);
                }
            }
        }

        int pieceType;
        if (GetPieceType(move.promotionPieceType) == emptySquare) pieceType = board[move.startingSquare];
        else pieceType = GetPieceType(move.promotionPieceType) | GetPieceColor(board[move.startingSquare]);

        board[move.targetSquare] = pieceType;
        // zobristHash ^= GetPieceStateHash(move.targetSquare, pieceType);
        board[move.startingSquare] = emptySquare;
        // zobristHash ^= GetPieceStateHash(move.startingSquare, pieceType);
        SetFlag(move.targetSquare, hasMoved);
        RemoveFlag(move.startingSquare, hasMoved);
        moveHistory.Push(move);

        castlingAvailability = GetPseudoCastlingAvailability();

        nextTurn ^= 24;
        // zobristHash ^= nextTurnHash;
        zobristHash = GetZobristHash(this);
    }

    public void UndoMove() {
        Array.Copy(boardHistory.Peek(), board, 64);
        clocks = clockHistory.Pop();
        boardHistory.Pop();
        moveHistory.Pop();
        castlingAvailability = castlingAvailabilityHistory.Pop();
        //zobristHash = zHashHistory.Pop();
        nextTurn ^= 24; // toggles the turn
    }

	public byte GetPseudoCastlingAvailability() {
		/*
        This ignores any checks or attacks
        This is only the static castling availability check (cannot revert)
        This is also only for one color at a time
        */

        byte castlingAvailability = 0b0000;

        // white
		if ((NoFlags(board[60]) == (King | White)) && (board[60] & hasMoved) == 0) {
            // kingside castling
			if ((NoFlags(board[63]) == (Rook | White)) && (board[63] & hasMoved) == 0) {
                castlingAvailability |= 0b1000;
            }
            // queenside castling (bum)
            if ((NoFlags(board[56]) == (Rook | White)) && (board[56] & hasMoved) == 0) {
                castlingAvailability |= 0b0100;
            }
		}
        // black
        if ((NoFlags(board[4]) == (King | Black)) && (board[4] & hasMoved) == 0) {
            // kingside castling
            if ((NoFlags(board[7]) == (Rook | Black)) && (board[7] & hasMoved) == 0) {
                castlingAvailability |= 0b0010;
            }
            // queenside castling (bum)
            if ((NoFlags(board[0]) == (Rook | Black)) && (board[0] & hasMoved) == 0) {
                castlingAvailability |= 0b0001;
            }
        }

		return castlingAvailability;
	}

	public int GetKingSquare(int pieceColor) {
		int kingSquare = -1;
		for (int i = 0; i < 64; i++) {
			if (GetPieceType(board[i]) == King && GetPieceColor(board[i]) == pieceColor) {
				kingSquare = i;
				break;
			}
		}
		return kingSquare;
	}

    public void ReadFEN(string fen) {
        ClearBoard();
        ResetData();
        string[] sections = fen.Split(" ");

        // for determining draws
        int halfmoveClock = int.Parse(sections[4]); // number of moves (one for each side) since a pawn move or capture
        int fullmoveClock = int.Parse(sections[5]); // number of moves total (both sides move)
        clocks = (uint)((halfmoveClock << 16) | fullmoveClock);

        // if a piece has just moved up two for en passant (either a hyphen or the piece pos)
        string enpassantAvailability = sections[3];
        int? enpassantSquare = null;
        if (enpassantAvailability != "-") enpassantSquare = SQNameToIndex(enpassantAvailability);

        // if each side can castle (and to which side) (can be a hyphen)
        string castlingAvailabilityFEN = sections[2];
        if (castlingAvailabilityFEN.Contains("K")) {
            castlingAvailability |= 0b1000;
        }
        if (castlingAvailabilityFEN.Contains("Q")) {
            castlingAvailability |= 0b0100;
        }
        if (castlingAvailabilityFEN.Contains("k")) {
            castlingAvailability |= 0b0010;
        }
        if (castlingAvailabilityFEN.Contains("q")) {
            castlingAvailability |= 0b0001;
        }

        // which side's turn it is to move
        string activeColor = sections[1];
        if (activeColor == "w") nextTurn = White;
        else if (activeColor == "b") nextTurn = Black;
        else throw new FormatException("Unknown character detected in activeColor while reading FEN Data: " + activeColor);

        // where each piece is on the board
        string pieceData = sections[0];
        string[] ranks = pieceData.Split("/");
        for (int rankIndex = 0; rankIndex < ranks.Length; rankIndex++) {
            string rank = ranks[rankIndex];
            int fileIndex = 0;
            foreach (char piece in rank) {
                int color = char.IsUpper(piece) ? White : Black;
                int pieceType = emptySquare;
                int skipVal = 1;
                bool pieceMoved = false;

                switch (char.ToUpper(piece)) {
                    case 'P':
                        pieceType = Pawn;
                        break;
                    case 'N': pieceType = Knight; break;
                    case 'B': pieceType = Bishop; break;
                    case 'R':
                        pieceType = Rook;
                        break;
                    case 'Q': pieceType = Queen; break;
                    case 'K':
                        pieceType = King;
                        if ((color == White && (Board.castlingAvailability & 0b1100) > 0)
                            || (color == Black && (Board.castlingAvailability & 0b0011) > 0)) pieceMoved = false;
                        else pieceMoved = true;
                        break;
                    case '1':
                    case '2':
                    case '3':
                    case '4':
                    case '5':
                    case '6':
                    case '7':
                    case '8':
                        skipVal = piece - '0';
                        color = 0;
                        break;
                    default:
                        throw new FormatException($"Unknown character detected in pieceData while reading FEN Data: {piece}");
                }

                if (color != 0) {
                    int flags = pieceType | color;
                    if (pieceMoved) flags |= hasMoved;

                    AddPiece(GetSquare(fileIndex, rankIndex), flags);
                }

                fileIndex += skipVal;
            }
        }

        if (enpassantSquare != null) {
            SetFlag(enpassantSquare ?? 0, isEnpassantSquare);
        }

        zobristHash = GetZobristHash(this);
    }
}
