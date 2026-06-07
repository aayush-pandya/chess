extends Node2D

@onready var piece_layer: TileMapLayer = $PieceLayer
@onready var hint_layer: TileMapLayer = $HintLayer
@onready var board_wrapper: Node2D = $BoardWrapper
@onready var piece_holder: Node2D = $PieceHolder

var piece = preload("res://scenes/piece.tscn")

var tile_size = 140
var starting_position = "rnbqkbnrpppppppp                                PPPPPPPPRNBQKBNR"
var start = [
	0b01100,
	0b01100,
	0b01100,
	0b01100,
	0b01100,
	0b01100,
	0b01100,
	0b01100,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
	0b01000,
]

func _ready() -> void:
	set_pieces(start)

func _process(delta: float) -> void:
	pass

func set_pieces(position):
	var row = 7
	var column = 0
	
	for i in range(64):
		if position[i] & 7 == 0:
			continue
		
		row = 8 - int(floor(i / 8))
		column = (i % 8) + 1
		var coords = Vector2i((column * tile_size) - tile_size / 2, (row * tile_size) - tile_size / 2)
		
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
		
		print(piece_id)
		var instance = piece.instantiate()
		piece_holder.add_child(instance)
		instance.global_position = coords
		instance.animation = str(piece_color)
		instance.frame = piece_id - 1
