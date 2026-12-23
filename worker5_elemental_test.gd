extends SceneTree

var _fails: int = 0
var _seen: Array = []
var _blocked: Array = []
var _expired: Array = []

func _check(cond: bool, label: String) -> void:
	if cond:
		print("PASS ", label)
	else:
		_fails += 1
		printerr("FAIL ", label)

func _new_system() -> Node:
	var s: Node = load("res://scripts/elemental_system.gd").new()
	s.reaction_triggered.connect(func(r: int, _p: int, _s: int, _pot: float) -> void: _seen.append(r))
	s.reaction_blocked.connect(func(r: int, _l: float) -> void: _blocked.append(r))
	s.aura_expired.connect(func(e: int) -> void: _expired.append(e))
	return s

func _init() -> void:
	var pairs: Array = [
		[0, 1, 1, "Steam Burst"], [0, 2, 2, "Overheat"], [0, 3, 3, "Thermal Shock"],
		[1, 2, 4, "Electro Surge"], [1, 3, 5, "Freeze"], [2, 3, 6, "Cryo Discharge"],
	]
	for row in pairs:
		_seen.clear()
		var s: Node = _new_system()
		var r1: int = s.apply_element(int(row[0]), 50.0)
		var r2: int = s.apply_element(int(row[1]), 50.0)
		_check(r1 == 0, "%s first aura no reaction" % str(row[3]))
		_check(r2 == int(row[2]) and _seen == [int(row[2])], "%s triggered + signal" % str(row[3]))
		_check(not s.has_aura(int(row[0])) and not s.has_aura(int(row[1])), "%s both consumed" % str(row[3]))
		_check(absf(s.get_cooldown_remaining() - 0.5) < 0.001 and not s.is_reaction_ready(), "%s cooldown 0.5 per target" % str(row[3]))
		s.free()

	var s2: Node = _new_system()
	s2.apply_element(0, 50.0)
	var same_r: int = s2.apply_element(0, 50.0)
	_check(same_r == 0 and s2.get_gauge(0) == 100.0, "same element stacks to 100 cap")
	_check(absf(s2.get_remaining(0) - 8.0) < 0.001, "full gauge remaining = 8s")
	s2.apply_element(0, 50.0)
	_check(s2.get_gauge(0) == 100.0, "refresh capped at 100")
	s2.free()

	var s3: Node = _new_system()
	s3.apply_element(0, 100.0)
	var partial_r: int = s3.apply_element(1, 20.0)
	_check(partial_r == 1 and absf(s3.get_gauge(0) - 80.0) < 0.001 and not s3.has_aura(1), "partial consume leaves 80 Thermal")
	s3.free()

	var s4: Node = _new_system()
	_blocked.clear()
	s4.apply_element(2, 50.0)
	s4.apply_element(3, 50.0)
	s4.apply_element(2, 50.0)
	var blocked_r: int = s4.apply_element(3, 50.0)
	_check(blocked_r == 0 and _blocked == [6] and s4.has_aura(2) and s4.has_aura(3), "cooldown blocks and layers")
	s4._process(0.5)
	_check(s4.is_reaction_ready(), "cooldown expires after 0.5s")
	s4.free()

	var s5: Node = _new_system()
	_expired.clear()
	s5.apply_element(1, 50.0)
	s5._process(2.0)
	_check(absf(s5.get_gauge(1) - 25.0) < 0.001, "decay 12.5/s: 50 -> 25 in 2s")
	s5._process(2.0)
	_check(not s5.has_aura(1) and _expired == [1], "aura expires at 4s for 50 gauge")
	s5.free()

	var s6: Node = _new_system()
	_check(s6.reaction_for(3, 0) == 3 and s6.reaction_for(0, 0) == 0, "reaction_for order independent")
	s6.free()

	print("WORKER5_TEST_FAILS=", _fails)
	quit(1 if _fails > 0 else 0)
