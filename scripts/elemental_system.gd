extends Node
## Worker 5 slice: elemental aura + reaction core for NEXORIA Trial V1.
##
## Revised from the ChatGPT design read on screen for this slice
## ("Worker 5 -- Elemental System", NEXORIA Trial V1 | Godot 4.8 | POCO C55):
##   * maximum gauge 100 units per element
##   * aura duration 8 seconds at full gauge, decay 12.5 gauge units / second
##     (lifetime is therefore gauge / decay_per_second, not a fixed timer)
##   * refresh: incoming application restores gauge, capped at 100
##   * reaction cooldown 0.5 seconds per target (one cooldown, not per reaction)
##   * ChatGPT's code consumed a flat CONSUME amount from the existing aura;
##     that constant was on a page I could not scroll to (background-screen
##     gestures in ChatGPT kept cancelling), so it is the exported
##     reaction_consumption below and can be retuned in one place.
## ChatGPT ticked decay with a Timer; _process gated on "anything active"
## gives the same result with no child node and stays testable headlessly.
##
## Established decisions (docs/DECISIONS.md), do not change silently:
##   Thermal + Aqua = Steam Burst      Thermal + Volt = Overheat
##   Thermal + Cryo = Thermal Shock    Aqua + Volt    = Electro Surge
##   Aqua + Cryo    = Freeze           Volt + Cryo    = Cryo Discharge
## Resonants are equip/remove buffs, not upgrade materials, so this file
## exposes signals/cleanse hooks and owns no Resonant stats.
##
## Standalone prototype only -- intentionally NOT wired into any scene, so
## the leader/gameplay worker can attach one instance per target without
## colliding with world_art.gd, player.gd or game.gd.

signal aura_changed(element: int, gauge: float)
signal aura_expired(element: int)
signal reaction_triggered(reaction: int, primary: int, secondary: int, potency: float)
signal reaction_blocked(reaction: int, cooldown_remaining: float)

enum Element { THERMAL = 0, AQUA = 1, VOLT = 2, CRYO = 3 }
enum Reaction {
	NONE = 0,
	STEAM_BURST = 1,
	OVERHEAT = 2,
	THERMAL_SHOCK = 3,
	ELECTRO_SURGE = 4,
	FREEZE = 5,
	CRYO_DISCHARGE = 6,
}

@export var max_gauge: float = 100.0
@export var decay_per_second: float = 12.5
## Gauge consumed from BOTH auras per reaction (assumed CONSUME, see header).
@export var reaction_consumption: float = 50.0
## Single per-target reaction cooldown.
@export var reaction_cooldown: float = 0.5

# Index by Element. Plain arrays of four keep _process allocation-free.
var gauge: Array = [0.0, 0.0, 0.0, 0.0]
var cooldown: float = 0.0

func _process(delta: float) -> void:
	if cooldown <= 0.0 and gauge[0] <= 0.0 and gauge[1] <= 0.0 and gauge[2] <= 0.0 and gauge[3] <= 0.0:
		return
	if cooldown > 0.0:
		cooldown = maxf(0.0, cooldown - delta)
	for element in range(4):
		if gauge[element] <= 0.0:
			continue
		var left: float = gauge[element] - decay_per_second * delta
		if left <= 0.0:
			gauge[element] = 0.0
			aura_changed.emit(element, 0.0)
			aura_expired.emit(element)
		else:
			gauge[element] = left

## Apply `amount` gauge of `element` (default: one standard hit, 50).
## Returns the Reaction triggered, or Reaction.NONE.
func apply_element(element: int, amount: float = 50.0) -> int:
	if element < Element.THERMAL or element > Element.CRYO or amount <= 0.0:
		return Reaction.NONE
	var incoming: float = amount

	if cooldown <= 0.0:
		var other: int = _strongest_other_element(element)
		if other != -1:
			var reaction: int = reaction_for(other, element)
			var consumed: float = minf(minf(float(gauge[other]), incoming), reaction_consumption)
			cooldown = reaction_cooldown
			gauge[other] = float(gauge[other]) - consumed
			aura_changed.emit(other, float(gauge[other]))
			incoming -= consumed
			reaction_triggered.emit(reaction, other, element, consumed)
			if incoming > 0.0:
				_add_gauge(element, incoming)
			return reaction
	else:
		var other2: int = _strongest_other_element(element)
		if other2 != -1:
			reaction_blocked.emit(reaction_for(other2, element), cooldown)

	_add_gauge(element, incoming)
	return Reaction.NONE

func has_aura(element: int) -> bool:
	return element >= 0 and element < 4 and float(gauge[element]) > 0.0

func get_gauge(element: int) -> float:
	if element < 0 or element >= 4:
		return 0.0
	return float(gauge[element])

## Seconds until this aura decays away: gauge / decay rate.
func get_remaining(element: int) -> float:
	if decay_per_second <= 0.0:
		return 0.0
	return get_gauge(element) / decay_per_second

## Elements currently possessing an aura, strongest first. Query-time only.
func get_active_elements() -> Array:
	var out: Array = []
	for element in range(4):
		if float(gauge[element]) > 0.0:
			out.append(element)
	out.sort_custom(func(a: int, b: int) -> bool: return float(gauge[b]) < float(gauge[a]))
	return out

## One cooldown per target, so `reaction` is accepted for call-site clarity
## but does not select a separate timer.
func is_reaction_ready(_reaction: int = Reaction.NONE) -> bool:
	return cooldown <= 0.0

func get_cooldown_remaining(_reaction: int = Reaction.NONE) -> float:
	return maxf(cooldown, 0.0)

## Cleanse hook for future Resonant / gameplay effects. Not a stat system.
func clear_element(element: int) -> void:
	if element >= 0 and element < 4 and float(gauge[element]) > 0.0:
		gauge[element] = 0.0
		aura_changed.emit(element, 0.0)

func clear_all() -> void:
	for element in range(4):
		if float(gauge[element]) > 0.0:
			gauge[element] = 0.0
			aura_changed.emit(element, 0.0)

func reset_cooldowns() -> void:
	cooldown = 0.0

static func reaction_for(a: int, b: int) -> int:
	if a == b:
		return Reaction.NONE
	var lo: int = mini(a, b)
	var hi: int = maxi(a, b)
	# Enum order THERMAL 0, AQUA 1, VOLT 2, CRYO 3 makes each pair unique.
	match [lo, hi]:
		[0, 1]:
			return Reaction.STEAM_BURST
		[0, 2]:
			return Reaction.OVERHEAT
		[0, 3]:
			return Reaction.THERMAL_SHOCK
		[1, 2]:
			return Reaction.ELECTRO_SURGE
		[1, 3]:
			return Reaction.FREEZE
		[2, 3]:
			return Reaction.CRYO_DISCHARGE
	return Reaction.NONE

static func element_name(element: int) -> String:
	match element:
		Element.THERMAL:
			return "Thermal"
		Element.AQUA:
			return "Aqua"
		Element.VOLT:
			return "Volt"
		Element.CRYO:
			return "Cryo"
	return "None"

static func reaction_name(reaction: int) -> String:
	match reaction:
		Reaction.STEAM_BURST:
			return "Steam Burst"
		Reaction.OVERHEAT:
			return "Overheat"
		Reaction.THERMAL_SHOCK:
			return "Thermal Shock"
		Reaction.ELECTRO_SURGE:
			return "Electro Surge"
		Reaction.FREEZE:
			return "Freeze"
		Reaction.CRYO_DISCHARGE:
			return "Cryo Discharge"
	return "None"

func _add_gauge(element: int, amount: float) -> void:
	gauge[element] = minf(float(gauge[element]) + amount, max_gauge)
	aura_changed.emit(element, float(gauge[element]))

func _strongest_other_element(exclude: int) -> int:
	var best: int = -1
	var best_gauge: float = 0.0
	for element in range(4):
		if element != exclude and float(gauge[element]) > best_gauge:
			best_gauge = float(gauge[element])
			best = element
	return best
