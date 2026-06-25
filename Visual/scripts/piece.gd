extends AnimatedSprite2D

# drag and drop the pieces

signal moved
signal clicked_on

var selected = false
var current_square # only for drag and drop
var previous_square # fro determining the moves
var squares = []
var pieces = []
var tile_size = 140
var select_first = true

func _ready():
	squares = get_tree().get_nodes_in_group("squares")
	pieces = get_tree().get_nodes_in_group("pieces")

func select_shortest():
	var shortest_dist = tile_size / 2.0
	
	for child in squares:
		var distance = global_position.distance_to(child.global_position)
		if distance < shortest_dist:
			current_square = child.global_position
			shortest_dist = distance

func _on_area_2d_input_event(viewport: Node, event: InputEvent, shape_idx: int) -> void:
	if Input.is_action_pressed("click"):
		if get_tree().get_nodes_in_group("pieces").all(func(piece): return !piece.selected):
			selected = true
	
	if Input.is_action_just_pressed("click"):
		clicked_on.emit(self)

func _physics_process(delta: float) -> void:
	if select_first:
		select_shortest()
		previous_square = current_square
		select_first = false
	
	if selected:
		global_position = lerp(global_position, get_global_mouse_position(), delta * 25)
	else:
		global_position = lerp(global_position, current_square, delta * 10)

func _input(event):
	if !selected: return
	
	if event is InputEventMouseButton:
		if event.button_index == MOUSE_BUTTON_LEFT and not event.pressed:
			selected = false
			previous_square = current_square
			select_shortest()
			moved.emit(self)
