import chess
import chess.engine
import random
import subprocess

engine1path = "" # white
engine2path = "" # black

def start_match(time_ms=250):
    board = chess.Board()
    engine1 = chess.engine.SimpleEngine.popen_uci(engine1path)
    engine2 = chess.engine.SimpleEngine.popen_uci(engine2path)

    print(f"{engine1path} vs. {engine2path}")

    while not board.is_game_over():
        if board.turn == chess.WHITE:
            move = engine1.play(board, limit=chess.engine.Limit(time=time_ms))
            print("white makes ", move.move)
        else:
            move = engine2.play(board, chess.engine.Limit(time=time_ms))
            print("black makes ", move.move)
        
        board.push(move.move)

    engine1.quit()
    engine2.quit()
    print(f"{engine1path} vs. {engine2path}")
    print(board.result())


if __name__ == "__main__":
    start_match()
