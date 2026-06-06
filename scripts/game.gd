extends Node2D

@onready var piece_layer: TileMapLayer = $PieceLayer
@onready var hint_layer: TileMapLayer = $HintLayer

func _ready() -> void:
	set_pieces("PNBRQKPPpnbrqkppPNBRQKPPpnbrqkppPNBRQKPPpnbrqkppPNBRQKPPpnbrqkpp")


func _process(delta: float) -> void:
	pass

func set_pieces(position):
	var row = 7
	var column = 0
	
	for i in range(64):
		row = int(floor(i / 8))
		column = i % 8
		
		var coords = Vector2i(column, row)
		
		var piece_id = -1
		match position[i]:
			"P": piece_id = 1
			"N": piece_id = 2
			"B": piece_id = 3
			"R": piece_id = 4
			"Q": piece_id = 5
			"K": piece_id = 6
			"p": piece_id = 7
			"n": piece_id = 8
			"b": piece_id = 9
			"r": piece_id = 10
			"q": piece_id = 11
			"k": piece_id = 12
		
		piece_layer.set_cell(coords, piece_id, Vector2i(0, 0))
