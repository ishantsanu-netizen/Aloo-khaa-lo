extends Node3D

@onready var status_label: Label = $HUD/Status
@onready var fps_label: Label = $HUD/FpsLabel
@onready var win_panel: ColorRect = $HUD/WinPanel
@onready var replay_button: Button = $HUD/WinPanel/ReplayButton

var total_shards: int = 0
var collected_shards: int = 0
var finished: bool = false
var _fps_timer: float = 0.0

func _ready() -> void:
	win_panel.visible = false
	replay_button.pressed.connect(_on_replay_pressed)
	for shard in get_tree().get_nodes_in_group("shards"):
		if shard.has_signal("collected"):
			shard.collected.connect(_on_shard_collected)
		total_shards += 1
	_update_status()

func _process(delta: float) -> void:
	_fps_timer += delta
	if _fps_timer >= 0.5:
		_fps_timer = 0.0
		if fps_label != null:
			fps_label.text = "FEED // %d FPS" % int(round(Engine.get_frames_per_second()))

func _update_status() -> void:
	status_label.text = "AURELIS DISTRICT 1 // TRIAL V1\nQUANTUM SHARDS  %d / %d" % [collected_shards, total_shards]

func _on_shard_collected(_shard: Node3D) -> void:
	if finished:
		return
	collected_shards += 1
	_update_status()
	if total_shards > 0 and collected_shards >= total_shards:
		_win()

func _win() -> void:
	finished = true
	win_panel.visible = true

func _on_replay_pressed() -> void:
	get_tree().reload_current_scene()
