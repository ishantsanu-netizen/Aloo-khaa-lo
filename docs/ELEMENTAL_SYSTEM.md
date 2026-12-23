# Elemental System — Worker 5 slice

Status: standalone prototype in `scripts/elemental_system.gd`. Not wired into
any scene yet; the leader/gameplay worker attaches one instance per target
(player, enemy, destructible) when enemy/ability code lands.

Design source: the ChatGPT reply for this slice ("Worker 5 — Elemental
System, NEXORIA Trial V1 | Godot 4.8 | POCO C55"), read on screen via the
ChatGPT app. Pages read: system rules (top) and the middle of its GDScript
code block (`gauge` array of four, single `cooldown`, Timer tick, flat
`CONSUME` subtracted from the existing aura). Pages I could **not** scroll
to — background-screen gestures in ChatGPT kept cancelling, and the user
moved on to the next worker — so these are flagged assumptions, all exposed
as exported constants to retune in one place:

- `reaction_consumption = 50.0` — assumed value of ChatGPT's `CONSUME`.
- Standard hit applies 50 gauge (the `apply_element` default). Callers with
  light/heavy attacks pass their own `amount`.
- ChatGPT decayed via a `Timer` tick; this uses gated `_process`, same math.
- Where ChatGPT looped elements in index order, this picks the strongest
  other aura — deterministic, and identical when only one aura is active.

## Established reactions (from DECISIONS.md, unchanged)

| Pair | Reaction |
|---|---|
| Thermal + Aqua | Steam Burst |
| Thermal + Volt | Overheat |
| Thermal + Cryo | Thermal Shock |
| Aqua + Volt | Electro Surge |
| Aqua + Cryo | Freeze |
| Volt + Cryo | Cryo Discharge |

Resonants remain equip/remove buffs connected to the Infinite Layer — they
are not upgrade materials and are not modelled here. Future Resonant effects
should listen to the signals below (or call `clear_element`) instead of
editing gauge state directly.

## Rules (ChatGPT design values)

- Maximum gauge: **100 units per element**. Aura duration at full gauge:
  **8 seconds**; decay **12.5 gauge units/second**. Lifetime of any aura is
  `gauge / 12.5` seconds (a 50-gauge aura lives 4 s) — there is no separate
  duration timer.
- Refresh: incoming application adds gauge, capped at 100.
- Reaction: a different element on an active aura fires the pair reaction,
  consuming `min(existing_gauge, incoming_amount, reaction_consumption)`
  from both sides; a stronger leftover aura remains.
- **Reaction cooldown: 0.5 s per target** — one shared cooldown for the
  target, not per-reaction. While it runs, the incoming element layers as
  its own aura instead of being wasted, and `reaction_blocked` fires.
- `_process` returns immediately when no aura and no cooldown is active.

`potency` in `reaction_triggered` is the gauge actually consumed — gameplay
(damage-over-time, freeze duration, etc.) should scale from it, not from a
second hidden table. Exact damage/status numbers are deliberately not set
here: no combat numbers exist in the project yet.

## API

The script intentionally has no `class_name` (matching the other scripts in
this project), so use plain ints (Thermal=0, Aqua=1, Volt=2, Cryo=3) or the
instance's enums (`elements.Element.THERMAL`, `elements.Reaction.FREEZE`).

```gdscript
var elements = preload("res://scripts/elemental_system.gd").new()
add_child(elements)
elements.reaction_triggered.connect(_on_reaction_triggered)

# A hit lands (default amount = 50 gauge):
var reaction: int = elements.apply_element(0)        # Thermal
var reaction2: int = elements.apply_element(1, 25.0) # light Aqua hit
```

- `apply_element(element, amount = 50.0) -> Reaction`
- `has_aura(element)`, `get_gauge(element)`, `get_remaining(element)` (seconds)
- `get_active_elements()` — strongest first
- `is_reaction_ready()`, `get_cooldown_remaining()` — per-target cooldown
- `clear_element(element)`, `clear_all()`, `reset_cooldowns()`
- Tunables: `max_gauge`, `decay_per_second`, `reaction_consumption`, `reaction_cooldown`
- Static: `reaction_for(a, b)`, `element_name(e)`, `reaction_name(r)`

Signals: `aura_changed(element, gauge)`, `aura_expired(element)`,
`reaction_triggered(reaction, primary, secondary, potency)`,
`reaction_blocked(reaction, cooldown_remaining)`.

## Test cases (one per reaction)

Apply aura A (50), then element B (50); expect the reaction, both gauges at
0, cooldown at 0.5 s. Repeating the pair immediately layers B and emits
`reaction_blocked` instead of consuming:

1. Thermal then Aqua → `STEAM_BURST`
2. Thermal then Volt → `OVERHEAT`
3. Thermal then Cryo → `THERMAL_SHOCK`
4. Aqua then Volt → `ELECTRO_SURGE`
5. Aqua then Cryo → `FREEZE`
6. Volt then Cryo → `CRYO_DISCHARGE`

Also sanity-check: Thermal + Thermal stacks to the 100 cap with no reaction;
100 Thermal then a 20-gauge Aqua consumes 20 and leaves 80 Thermal;
a lone 50-gauge aura decays to 25 after 2 s and emits `aura_expired` at 4 s;
`get_remaining` on a full 100 aura returns 8.0.

## Known limitations / integration points for the leader

- Not connected to `player.gd`, `game.gd` or the scene — by design, to avoid
  colliding with the other workers' slices.
- Unread ChatGPT pages (assumed constants above), and no per-element gauge
  modes, team/friendly-fire filtering, or Resonant modifiers. Add those in
  gameplay code using the signals, not by silently changing DECISIONS.md.
- API change from the first Worker 5 draft: gauge scale is now 0–100 with
  linear decay (per ChatGPT), so the old `duration` parameter is gone;
  nothing in the project called it yet.
