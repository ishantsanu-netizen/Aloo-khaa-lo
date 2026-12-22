extends Area3D

signal collected(shard)

@export var spin_speed: float = 2.2
@export var bob_height: float = 0.3
@export var bob_speed: float = 2.4

var _base_y: float = 0.0
var _time: float = 0.0
var _taken: bool = false

func _ready() -> void:
	add_to_group("shards")
	_base_y = position.y
	body_entered.connect(_on_body_entered)

func _process(delta: float) -> void:
	_time += delta
	rotate_y(spin_speed * delta)
	position.y = _base_y + sin(_time * bob_speed) * bob_height

func _on_body_entered(body: Node3D) -> void:
	if _taken:
		return
	if body.is_in_group("player"):
		_taken = true
		collected.emit(self)
		queue_free()
