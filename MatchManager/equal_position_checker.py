import chess
import chess.engine
import random

engine = chess.engine.SimpleEngine.popen_uci("/Users/aayush/Documents/stockfish/stockfish-macos-m1-apple-silicon")
board = chess.Board()
positions = []

openings_read = []
with open("output.txt", "r") as file:
    for i, line in enumerate(file.readlines()):
        data = line.split("=")

        # opening name
        if (data[0] not in openings_read) or (random.randrange(1, 12) != 5):
            openings_read.append(line)
        else:
            print(i, " SKIPPED")
            continue

        # fen string
        board.clear()
        board.set_board_fen(data[1].split(" ")[0])

        info = engine.analyse(board, limit=chess.engine.Limit(time=0.2))
        eval_ = info["score"].pov(chess.WHITE).score()

        if eval_ == None:
            print(i, " SKIPPED")
            continue

        if abs(eval_) <= 70:
            positions.append(data[1])

        print(i, " ", eval_, " ", len(positions))

        if len(positions) > 3500:
            break

with open("equal_positions.txt", "w") as file:
    file.writelines(positions)

