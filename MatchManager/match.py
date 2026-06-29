import chess
import chess.engine
import chess.pgn
import random
import subprocess
import time

engine1path = "Engines/ChessEngineV2-4"
engine2path = "Engines/ChessEngineV2-5"

def get_opening():
    with open("equal_positions.txt", "r") as file:
        lines = file.read().splitlines()
    
    return random.choice(lines)

def run_match(time_s=250/1000, opening=None):
    board = chess.Board()

    if opening:
        board.set_fen(opening)

    engine1 = chess.engine.SimpleEngine.popen_uci(engine1path)
    engine2 = chess.engine.SimpleEngine.popen_uci(engine2path)

    print(f"{engine1path} vs. {engine2path}")

    while not board.is_game_over():
        if board.turn == chess.WHITE:
            print("making move for white")
            move = engine1.play(board, limit=chess.engine.Limit(time=time_s))
            print("white makes ", move.move)
        else:
            print("making move for black")
            move = engine2.play(board, chess.engine.Limit(time=time_s))
            print("black makes ", move.move)
        
        board.push(move.move)

    engine1.quit()
    engine2.quit()
    print(f"{engine1path} vs. {engine2path}")
    print(board.result())

def run_test(num_times=100, time_s=250/1000):
    board = chess.Board()
    engine1 = chess.engine.SimpleEngine.popen_uci(engine1path)
    engine2 = chess.engine.SimpleEngine.popen_uci(engine2path)
    
    engine1wins = 0
    engine2wins = 0
    draws = 0

    print(f"{engine1path} vs. {engine2path}")
    print(f"Testing {num_times} times with {time_s} seconds each")

    for i in range(num_times):
        moves = 0
        start_time = time.perf_counter()

        if i % 2 == 0:
            white_engine = engine1
            black_engine = engine2
        else:
            white_engine = engine2
            black_engine = engine1

        print("\n\n")
        print(f"Game number {i + 1}")
        board.reset()
        print("choosing opening...")
        opening = get_opening()
        print(opening)
        board.set_fen(opening)

        print("Starting...")
        while not board.is_game_over():
            if board.turn == chess.WHITE: move = white_engine.play(board, limit=chess.engine.Limit(time=time_s))
            else: move = black_engine.play(board, chess.engine.Limit(time=time_s))
            board.push(move.move)
            moves += 1
            print(f"Moves: {moves}")

        end_time = time.perf_counter()

        print(f"The game took {(end_time-start_time):.4f} seconds")
        print("game ended... getting result")
        time.sleep(1) # so my computer doesnt overheat
        if board.outcome().winner == chess.WHITE:
            if i % 2 == 0:
                engine1wins += 1
                print("old engine won")
            else:
                engine2wins += 1
                print("new engine won")
        elif board.outcome().winner == chess.BLACK:
            if i % 2 == 0:
                engine2wins += 1
                print("new engine won")
            else:
                engine1wins += 1
                print("old engine won")
        else:
            draws += 1
            print("the bots drew")

        print(f"Result: {board.result()}")
        print(f"{engine1wins}-{engine2wins} with {draws} draws")
    
    engine1.quit()
    engine2.quit()

    print("\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n")
    print("Overall result: ")
    print(f"Engine 1 (old) wins: {engine1wins}")
    print(f"Engine 2 (new) wins: {engine2wins}")
    print(f"Draws: {draws}")


if __name__ == "__main__":
    run_test()
