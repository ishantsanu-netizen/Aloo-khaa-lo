extends Control

var vector: Vector2 = Vector2.ZERO

var _pressed: bool = false
var _center: Vector2 = Vector2.ZERO
var _knob: Vector2 = Vector2.ZERO
var _radius: float = 100.0

func _ready() -> void:
	add_to_group("joystick")
	mouse_filter = Control.MOUSE_FILTER_STOP
	_center = size * 0.5
	_radius = minf(size.x, size.y) * 0.5 - 14.0

func _gui_input(event: InputEvent) -> void:
	if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		if event.pressed:
			_pressed = true
			_update(event.position)
		else:
			_release()
	elif event is InputEventMouseMotion and _pressed:
		_update(event.position)

func _update(pos: Vector2) -> void:
	var offset := pos - _center
	if offset.length() > _radius:
		offset = offset.normalized() * _radius
	_knob = offset
	vector = offset / _radius
	queue_redraw()

func _release() -> void:
	_pressed = false
	_knob = Vector2.ZERO
	vector = Vector2.ZERO
	queue_redraw()

func _draw() -> void:
	draw_circle(_center, _radius + 8.0, Color(0.05, 0.1, 0.15, 0.5))
	draw_arc(_center, _radius, 0.0, TAU, 48, Color(0.3, 0.9, 1.0, 0.8), 4.0, true)
	draw_circle(_center + _knob, _radius * 0.42, Color(0.35, 0.9, 1.0, 0.85))
