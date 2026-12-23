extends SceneTree
## Headless smoke test for the district scene.
##
##   godot --headless --path . --script res://tests/test_win_logic.gd
##
## Loads the main scene, checks the HUD wiring, fires every shard's
## "collected" signal and verifies that the win overlay appears.

var _frames: int = 0
var _scene: Node = null


func _initialize() -> void:
	_scene = load("res://aurelis_district_1_piece1.tscn").instantiate()
	root.add_child(_scene)


func _process(_delta: float) -> bool:
	_frames += 1
	if _frames == 6:
		var shards: Array = get_nodes_in_group("shards")
		print("TEST shards in scene: ", shards.size())
		for s in shards:
			if s.has_signal("collected"):
				s.collected.emit(s)
	elif _frames == 12:
		var win: ColorRect = _scene.get_node("HUD/WinPanel")
		var status: Label = _scene.get_node("HUD/Status")
		var fps: Label = _scene.get_node("HUD/FpsLabel")
		print("TEST status: ", status.text.replace("\n", " | "))
		print("TEST fps label: ", fps.text)
		if win.visible and status.text.contains("8 / 8"):
			print("TEST PASS: all shards counted, win overlay visible")
		else:
			print("TEST FAIL: win=", win.visible, " status=", status.text)
		return true
	return false
