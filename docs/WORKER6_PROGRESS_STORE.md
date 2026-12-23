# Worker 6 slice — Save & Settings Foundation (Godot 4.8)

**File added:** `scripts/progress_store.gd`  
**Status:** Implemented and verified headlessly with Godot 4.8 (`--headless --script`), no changes to files owned by other workers.

`ProgressStore` is a self-contained `Node` intended to be registered as an autoload (`ProgressStore = res://scripts/progress_store.gd`). It persists to `user://nexoria_profile.json` via a temporary file plus rename, with a direct-write fallback.

## What it stores
- Settings: `master_volume` (0–1, also applied to the Master audio bus), `joystick_scale` (0.65–1.6), `show_fps`.
- Progress: `runs_started`, `runs_completed`, `best_shards`, `best_time_sec`, `run_shards` (ids gathered in the current run), `saved_utc`.
- Versioned JSON (`SAVE_VERSION = 1`), tolerant of missing/corrupt/unknown fields; falls back to defaults.

## API
- `load_data() -> bool`, `save_data() -> bool`, `to_dict() -> Dictionary`
- `set_setting(key, value, persist := true)` (emits `settings_changed`)
- `begin_run()`, `record_shard(id)`, `has_shard(id)`, `record_run_completed(elapsed_sec, shard_count)`
- `reset_all()` (explicit user request only)
- Signals: `settings_changed(key, value)`, `progress_saved()`

## Integration left for the leader
1. Add the autoload in `project.godot` and, on game start, call `ProgressStore.begin_run()` and wire shard IDs to `ProgressStore.record_shard(...)` from `game.gd`/`shard.gd`.
2. Call `ProgressStore.record_run_completed(elapsed, collected)` when the district is restored, and subscribe HUD/audio/joystick to `settings_changed`.

## Limitations
- Shard ids are supplied by the caller; the current prototype's shards have no persistent IDs yet.
- No settings UI screen is included; this slice is the storage foundation only.
