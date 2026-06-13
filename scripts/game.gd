extends Node2D

@onready var piece_layer: TileMapLayer = $PieceLayer
@onready var hint_layer: TileMapLayer = $HintLayer
@onready var board_wrapper: Node2D = $BoardWrapper
@onready var piece_holder: Node2D = $PieceHolder

var piece = preload("res://scenes/piece.tscn")

var tile_size = 140
var start = [
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b01001, 0b01001, 0b01001, 0b01001, 0b01001, 0b01001, 0b01001, 0b01001,
	0b01100, 0b01010, 0b01011, 0b01101, 0b01110, 0b01011, 0b01010, 0b01100,
]

func _ready() -> void:
	set_pieces(start)
	
	for piece_node in get_tree().get_nodes_in_group("pieces"):
		piece_node.connect("moved", piece_moved)
		
	board_wrapper.SetBoard(start)

func _process(delta: float) -> void:
	pass

func piece_moved(node):
	var starting_square = snapped(node.previous_square, Vector2(tile_size, tile_size))
	var current_square = snapped(node.current_square, Vector2(tile_size, tile_size))
	print(starting_square, " to ", current_square)
	
	if starting_square == current_square: return # no move
	var legal = board_wrapper.MakeMove(
		board_wrapper.GDConvertIndex(starting_square.x, starting_square.y, tile_size), 
		board_wrapper.GDConvertIndex(current_square.x, current_square.y, tile_size), 
		0b000000
	)
	
	if !legal: node.current_square = Vector2(starting_square.x - (tile_size / 2), starting_square.y - (tile_size / 2))
	print("move was legal: ")
	print(legal)
	#highlight_squares(board_wrapper.GetPseudoLegalMoves(board_wrapper.GDConvertIndex(starting_square.x, starting_square.y, tile_size)))
#
#func highlight_squares(squares):
	#for square in squares:
		#var y = int(floor((square + 9) / 8.0))
		#var x = int((square + 9) % 8)
		#
		#hint_layer.set_cell(Vector2i(x, y), 0, Vector2i(0, 0))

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
