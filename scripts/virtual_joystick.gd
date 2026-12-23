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
	var active_color := Color(1.0, 0.58, 0.18, 0.95) if _pressed else Color(0.30, 0.86, 1.0, 0.9)
	draw_circle(_center, _radius + 14.0, Color(0.03, 0.055, 0.09, 0.42))
	draw_circle(_center, _radius, Color(0.05, 0.085, 0.13, 0.35))
	draw_arc(_center, _radius, 0.0, TAU, 56, Color(0.30, 0.86, 1.0, 0.85), 4.0, true)
	draw_arc(_center, _radius * 0.70, 0.0, TAU, 40, Color(0.30, 0.86, 1.0, 0.30), 2.0, true)
	for i in 8:
		var a := float(i) * TAU / 8.0
		var dir := Vector2(cos(a), sin(a))
		draw_line(_center + dir * (_radius - 14.0), _center + dir * (_radius + 2.0), Color(0.86, 0.90, 0.95, 0.65), 3.0, true)
	draw_circle(_center + _knob, _radius * 0.46, Color(0.03, 0.055, 0.09, 0.88))
	draw_arc(_center + _knob, _radius * 0.46, 0.0, TAU, 40, active_color, 4.0, true)
	draw_circle(_center + _knob, _radius * 0.22, active_color)
	draw_circle(_center + _knob, _radius * 0.08, Color(0.95, 0.98, 1.0, 0.95))
