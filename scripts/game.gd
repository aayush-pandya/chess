extends Node2D

@onready var piece_layer: TileMapLayer = $PieceLayer
@onready var hint_layer: TileMapLayer = $HintLayer
@onready var board_wrapper: Node2D = $BoardWrapper
@onready var piece_holder: Node2D = $PieceHolder
@onready var promotion_popup: PopupPanel = $PromotionPopup

@export var game_type = "normal"
const save_path = "res://scripts/record.txt"
var game_end = false

var piece = preload("res://scenes/piece.tscn")

var tile_size = 140
var start = [
	0b10100, 0b10010, 0b10011, 0b10101, 0b10110, 0b10011, 0b10010, 0b10100,
	0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b01001, 0b01001, 0b01001, 0b01001, 0b01001, 0b01001, 0b01001, 0b01001,
	0b01100, 0b01010, 0b01011, 0b01101, 0b01110, 0b01011, 0b01010, 0b01100,
]

func _ready() -> void:
	set_pieces(start)
	board_wrapper.SetBoard(start)

func piece_moved(node):
	var starting_square = snapped(node.previous_square, Vector2(tile_size, tile_size))
	var current_square = snapped(node.current_square, Vector2(tile_size, tile_size))
	if starting_square == current_square: return # no move
	
	var promotion_piece = 0b000000  # none
	
	if node.frame == 0:
		if ((current_square.y / 140.0 == 1) and node.animation == str(8)) or ((current_square.y / 140.0 == 8) and node.animation == str(16)):
			promotion_piece = 0b000101
			#var popup_position = Vector2(current_square.x, current_square.y + 140)
			#promotion_popup.popup(Rect2(popup_position.x, popup_position.y, promotion_popup.rect_size.x, promotion_popup.rect_size.y))
			#return # need a separate function for promotion
	
	var legal = board_wrapper.MakeMove(
		board_wrapper.GDConvertIndex(starting_square.x, starting_square.y, tile_size), 
		board_wrapper.GDConvertIndex(current_square.x, current_square.y, tile_size), 
		promotion_piece
	)

	# snap piece back
	if !legal: 
		node.current_square = Vector2(starting_square.x - (tile_size / 2), starting_square.y - (tile_size / 2))
		return
	
	hint_layer.clear()
	update_board()

	var white_outcome: String = board_wrapper.GetOutcome(true).to_lower() # white
	var black_outcome: String = board_wrapper.GetOutcome(false).to_lower() # black
	
	print("white: " + white_outcome)
	print("black: " + black_outcome)
	
	if white_outcome == "ongoing" and black_outcome == "ongoing":
		var start_time = Time.get_ticks_usec()
		board_wrapper.MakeBotMove()
		var end_time = Time.get_ticks_usec()
		print(end_time - start_time, " microseconds")
		update_board()
	elif black_outcome.to_lower() == "checkmate" and !game_end:
		var file = FileAccess.open(save_path, FileAccess.READ_WRITE)
		if file:
			file.seek_end()
			file.store_line("LOSS")
			file.close()
		game_end = true
	elif white_outcome.to_lower() == "checkmate" and !game_end:
		var file = FileAccess.open(save_path, FileAccess.READ_WRITE)
		if file:
			file.seek_end()
			file.store_line("WIN")
			file.close()
		game_end = true
	elif (black_outcome.to_lower() == "stalemate" or white_outcome.to_lower() == "stalemate") and !game_end:
		var file = FileAccess.open(save_path, FileAccess.READ_WRITE)
		if file:
			file.seek_end()
			file.store_line("DRAW")
			file.close()
		game_end = true
	
	print("\n\n")

func show_hint_squares(node):
	hint_layer.clear()
	var square = snapped(node.previous_square, Vector2(tile_size, tile_size))
	square = board_wrapper.GDConvertIndex(square.x, square.y, tile_size)
	var legal_moves = board_wrapper.GetPseudoLegalMoves(square)
	
	if legal_moves == null: return
	
	for move in legal_moves:
		var y = int(move / 8)
		var x = int(move % 8)
		
		hint_layer.set_cell(Vector2i(x, y), 0, Vector2i(0, 0))

func update_board():
	for piece in get_tree().get_nodes_in_group("pieces"): piece.queue_free()
	set_pieces(board_wrapper.GetBoard())

func set_pieces(position):
	var row = 7
	var column = 0
	
	for i in range(64):
		if position[i] & 7 == 0:
			continue
		
		row = int(floor(i / 8.0)) + 1
		column = (i % 8) + 1
		var coords = Vector2i((column * tile_size) - tile_size / 2.0, (row * tile_size) - tile_size / 2.0)
		
		var piece_id = -1
		var piece_type = position[i] & 7 # last three bits (...--111)
		var piece_color = position[i] & 24 # two bits before the type (...11---)
		
		match piece_type:
			0b001: piece_id = 1
			0b010: piece_id = 2
			0b011: piece_id = 3
			0b100: piece_id = 4
			0b101: piece_id = 5
			0b110: piece_id = 6
			0b111: piece_id = 7
		
		var instance = piece.instantiate()
		piece_holder.add_child(instance)
		
		instance.global_position = coords
		instance.animation = str(piece_color)
		instance.frame = piece_id - 1
		instance.add_to_group("pieces")
		instance.connect("clicked_on", show_hint_squares)
		instance.connect("moved", piece_moved)
	
