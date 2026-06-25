extends Node2D

@onready var piece_layer: TileMapLayer = $PieceLayer
@onready var hint_layer: TileMapLayer = $HintLayer
@onready var board_wrapper: Node2D = $BoardWrapper
@onready var piece_holder: Node2D = $PieceHolder
@onready var promotion_popup: PopupPanel = $PromotionPopup

@export_enum("white", "black") var playing_color: String
@export var game_type = "normal"

var piece = preload("res://scenes/piece.tscn")
var tile_size = 140

var first_move = true

var start_black = [
	0b10100, 0b10010, 0b10011, 0b10101, 0b10110, 0b10011, 0b10010, 0b10100,
	0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000,
	0b01001, 0b01001, 0b01001, 0b01001, 0b01001, 0b01001, 0b01001, 0b01001,
	0b01100, 0b01010, 0b01011, 0b01101, 0b01110, 0b01011, 0b01010, 0b01100,
]

var checkmate_test1 = "k  B   r                           N    PPP     PPP      K      "
var checkmate_test2 = "           K                                  k              q  "
var checkmate_test3 = "                          qk   K                                "
var checkmate_test4 = "bbk                            K                                "
var checkmate_test5 = "           K        P                                 k        q"

func _ready() -> void:
	var pos = start_black
	if playing_color == "black":
		first_move = false
	
	set_pieces(pos)
	board_wrapper.SetBotColor(playing_color)
	board_wrapper.SetBoard(pos)

func get_lfen(string_):
	var s = []
	
	for char_ in string_:
		if char_ == "P": s.append(9)
		elif char_ == "N": s.append(10)
		elif char_ == "B": s.append(11)
		elif char_ == "R": s.append(12)
		elif char_ == "Q": s.append(13)
		elif char_ == "K": s.append(14)
		elif char_ == "p": s.append(17)
		elif char_ == "n": s.append(18)
		elif char_ == "b": s.append(19)
		elif char_ == "r": s.append(20)
		elif char_ == "q": s.append(21)
		elif char_ == "k": s.append(22)
		else: s.append(0)
		
	return s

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
	await get_tree().create_timer(0.25).timeout
	make_bot_move()

func show_hint_squares(node):
	hint_layer.clear()
	if node.previous_square == null: return
	var square = snapped(node.previous_square, Vector2(tile_size, tile_size))
	square = board_wrapper.GDConvertIndex(square.x, square.y, tile_size)
	var legal_moves = board_wrapper.GetPseudoLegalMoves(square)
	
	if legal_moves == null: return
	
	for move in legal_moves:
		var y = int(move / 8)
		var x = int(move % 8)
		
		hint_layer.set_cell(Vector2i(x, y), 0, Vector2i(0, 0))

func make_bot_move():
	print("making move... ")
	var white_outcome: String = board_wrapper.GetOutcome(true).to_lower() # white
	var black_outcome: String = board_wrapper.GetOutcome(false).to_lower() # black
	
	var start_time = Time.get_ticks_usec()
	var num_eval = board_wrapper.MakeBotMove()
	var end_time = Time.get_ticks_usec()
	print((end_time - start_time)/1000000.0, " seconds")
	print("num positions evaluated: ", num_eval)
	print("max depth reached: ", board_wrapper.GetDepth())
	#_animate_move()
	update_board()
	
	print("memory used from c# in megabytes")
	print(board_wrapper.GetCSMemory() / 1024.0, " mb")
	print("\n\n")

func update_board():
	for piece in get_tree().get_nodes_in_group("pieces"): piece.queue_free()
	set_pieces(board_wrapper.GetBoard())

func _process(delta: float) -> void:
	if first_move:
		make_bot_move()
		first_move = false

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
	
#func _animate_move(start_pos, end_pos_):
	#var piece_ = 0
	#var end_pos = hint_layer.map_to_local(hint_layer.local_to_map(end_pos_))
	#piece_.z_index = 2
#
	#var tween = create_tween()
	## exponential ease out
	#tween.set_trans(Tween.TRANS_EXPO)
	#tween.set_ease(Tween.EASE_OUT)
	#tween.tween_property(piece, "global_position", end_pos, 0.25)
	#
	#await tween.finished
	#piece.z_index = 0
	#update_board()
