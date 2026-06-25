import chess.pgn as pgnr
import zstandard as zs
import io
import random

file = "lichess_db_standard_rated_2014-07.pgn.zst"
num_to_save = 250000

saved_fen = []
with open(file, 'rb') as compressed_file:
    dctx = zs.ZstdDecompressor()
    with dctx.stream_reader(compressed_file) as reader:
        with io.TextIOWrapper(reader, encoding='utf-8') as text_file:
            for i in range(num_to_save):
                game = pgnr.read_game(text_file)
                board = game.board()
                moves = game.mainline_moves()

                num_moves = random.randrange(6, 18, 2)

                num_moves_played = 0
                for move in moves:
                    board.push(move)
                    num_moves_played += 1

                    if num_moves_played == num_moves:
                        saved_fen.append(game.headers["Opening"] + "=" + board.fen() + "\n")
                
                print(f"{i} / {num_to_save}")

with open("output.txt", "w") as file:
    file.writelines(saved_fen)

                
                