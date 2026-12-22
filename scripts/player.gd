extends CharacterBody3D

@export var speed: float = 9.0
@export var joystick_deadzone: float = 0.18
@export var fall_limit: float = -12.0

var gravity: float = ProjectSettings.get_setting("physics/3d/default_gravity", 9.8)
var _joystick: Node = null
var _spawn_point: Vector3 = Vector3.ZERO

func _ready() -> void:
	add_to_group("player")
	_spawn_point = global_position

func _physics_process(delta: float) -> void:
	if global_position.y < fall_limit:
		global_position = _spawn_point
		velocity = Vector3.ZERO
		return
	if not is_on_floor():
		velocity.y -= gravity * delta
	else:
		velocity.y = 0.0

	var input_dir := Input.get_vector("ui_left", "ui_right", "ui_up", "ui_down")
	if _joystick == null or not is_instance_valid(_joystick):
		_joystick = get_tree().get_first_node_in_group("joystick")
	if _joystick != null:
		var v = _joystick.get("vector")
		if v is Vector2 and v.length() > joystick_deadzone:
			input_dir = v

	var direction := Vector3(input_dir.x, 0.0, input_dir.y)
	if direction.length() > 1.0:
		direction = direction.normalized()

	velocity.x = direction.x * speed
	velocity.z = direction.z * speed
	move_and_slide()
