import chess
import chess.engine
import chess.pgn
import random
import time

engine1path = "Engines/ChessEngineV1"
engine2path = "Engines/ChessEngineV2-4"

def get_opening():
    with open("equal_positions.txt", "r") as file:
        lines = file.read().splitlines()
    
    return random.choice(lines)

def run_match(time_s=1, opening=None):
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

def run_test(num_times=50, time_s=0.1):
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

def run_eq_test(num_openings=50, time_s=0.1):
    board = chess.Board()
    # engine1 = chess.engine.SimpleEngine.popen_uci(engine1path)
    # engine2 = chess.engine.SimpleEngine.popen_uci(engine2path)

    # engine variables
    engine1name = engine1path.split("/")[-1]
    engine2name = engine2path.split("/")[-1]
    engine1wins = 0
    engine2wins = 0
    draws = 0

    print(f"{engine1name} vs. {engine2name}")
    print(f"Testing {num_openings * 2} times with {time_s} seconds each")

    for i in range(num_openings):
        # round 1
        engine1 = chess.engine.SimpleEngine.popen_uci(engine1path)
        engine2 = chess.engine.SimpleEngine.popen_uci(engine2path)
        if True:
            start_time = time.perf_counter()
            moves = 0

            print("\n\n")
            print(f"Game number {i + 1}, round 1")
            print(f"{engine1name} as white {engine2name} as black")

            board.reset()
            opening = get_opening()
            board.set_fen(opening)
            print(f"Opening: {opening}")
            print("Starting game...")

            while not board.is_game_over():
                if board.turn == chess.WHITE: move = engine1.play(board, limit=chess.engine.Limit(time=time_s))
                else: move = engine2.play(board, chess.engine.Limit(time=time_s))
                board.push(move.move)
                moves += 1
                print(f"Move number {moves}")

            end_time = time.perf_counter()

            print(f"The game took {(end_time-start_time):.4f} seconds")
            if board.outcome().winner == chess.WHITE:
                print(f"{engine1name} won")
                engine1wins += 1
            elif board.outcome().winner == chess.BLACK:
                print(f"{engine2name} won")
                engine2wins += 1
            else:
                print("The bots drew")
                draws += 1

            print(f"Engine 1: {engine1wins}\tEngine2:{engine2wins}\tDraws: {draws}")
        
                # round 2
        engine1.quit()
        engine2.quit()

        engine1 = chess.engine.SimpleEngine.popen_uci(engine1path)
        engine2 = chess.engine.SimpleEngine.popen_uci(engine2path)
        if True:
            start_time = time.perf_counter()
            moves = 0

            print("\n\n")
            print(f"Game number {i + 1}, round 2")
            print(f"{engine2name} as white {engine1name} as black")

            board.reset()
            opening = get_opening()
            board.set_fen(opening)
            print(f"Opening: {opening}")
            print("Starting game...")

            while not board.is_game_over():
                if board.turn == chess.WHITE: move = engine2.play(board, limit=chess.engine.Limit(time=time_s))
                else: move = engine1.play(board, chess.engine.Limit(time=time_s))
                board.push(move.move)
                moves += 1
                print(f"Move number {moves}")

            end_time = time.perf_counter()

            print(f"The game took {(end_time-start_time):.4f} seconds")
            if board.outcome().winner == chess.WHITE:
                print(f"{engine2name} won")
                engine2wins += 1
            elif board.outcome().winner == chess.BLACK:
                print(f"{engine1name} won")
                engine1wins += 1
            else:
                print("The bots drew")
                draws += 1

            print(f"Engine 1: {engine1wins}\tEngine2:{engine2wins}\tDraws: {draws}")
        engine1.quit()
        engine2.quit()

    print("\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n")
    print("Overall result: ")
    print(f"{engine1name} wins: {engine1wins}")
    print(f"{engine2name} wins: {engine2wins}")
    print(f"Draws: {draws}")


if __name__ == "__main__":
    run_eq_test()
