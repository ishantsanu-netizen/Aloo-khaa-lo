extends Node
## Save + settings foundation for NEXORIA Trial V1 (Aurelis).
## Intended as a drop-in autoload named "ProgressStore".
## Keeps player settings and district progress in user://nexoria_profile.json.
## Self-contained: no scene dependencies, no signals from other scripts required.

signal settings_changed(key: String, value: Variant)
signal progress_saved()

const SAVE_VERSION: int = 1
const SAVE_PATH: String = "user://nexoria_profile.json"
const TEMP_PATH: String = "user://.nexoria_profile.tmp"

const KEY_MASTER_VOLUME: String = "master_volume"
const KEY_JOYSTICK_SCALE: String = "joystick_scale"
const KEY_SHOW_FPS: String = "show_fps"
const SETTING_KEYS: PackedStringArray = [KEY_MASTER_VOLUME, KEY_JOYSTICK_SCALE, KEY_SHOW_FPS]

const DEFAULT_MASTER_VOLUME: float = 0.8
const DEFAULT_JOYSTICK_SCALE: float = 1.0
const DEFAULT_SHOW_FPS: bool = true

var master_volume: float = DEFAULT_MASTER_VOLUME
var joystick_scale: float = DEFAULT_JOYSTICK_SCALE
var show_fps: bool = DEFAULT_SHOW_FPS

var runs_started: int = 0
var runs_completed: int = 0
var best_shards: int = 0
var best_time_sec: float = 0.0  # 0.0 means no completed run yet
var run_shards: Dictionary = {}  # shard id -> true, for the current run
var last_saved_utc: int = 0


func _ready() -> void:
	load_data()


## Reads the profile from disk, falling back to defaults if missing or damaged.
## Returns true only when a valid save file was loaded.
func load_data() -> bool:
	if not FileAccess.file_exists(SAVE_PATH):
		_apply_audio()
		return false
	var file := FileAccess.open(SAVE_PATH, FileAccess.READ)
	if file == null:
		push_warning("ProgressStore: cannot open save file (%d)" % FileAccess.get_open_error())
		_apply_audio()
		return false
	var raw := file.get_as_text()
	file.close()

	var parsed: Variant = JSON.parse_string(raw)
	if not (parsed is Dictionary):
		push_warning("ProgressStore: invalid JSON in save file; using defaults")
		_apply_audio()
		return false

	var data: Dictionary = parsed as Dictionary
	if int(data.get("version", 0)) != SAVE_VERSION:
		push_warning("ProgressStore: unsupported save version; using defaults")
		_apply_audio()
		return false

	# Settings: ignore unknown or out-of-range values rather than discarding the save.
	var settings: Variant = data.get("settings", {})
	var s: Dictionary = settings as Dictionary if settings is Dictionary else {}
	set_setting(KEY_MASTER_VOLUME, float(s.get(KEY_MASTER_VOLUME, DEFAULT_MASTER_VOLUME)), false)
	set_setting(KEY_JOYSTICK_SCALE, float(s.get(KEY_JOYSTICK_SCALE, DEFAULT_JOYSTICK_SCALE)), false)
	set_setting(KEY_SHOW_FPS, bool(s.get(KEY_SHOW_FPS, DEFAULT_SHOW_FPS)), false)

	var progress: Variant = data.get("progress", {})
	if progress is Dictionary:
		var p: Dictionary = progress as Dictionary
		runs_started = maxi(0, int(p.get("runs_started", 0)))
		runs_completed = maxi(0, int(p.get("runs_completed", 0)))
		best_shards = maxi(0, int(p.get("best_shards", 0)))
		best_time_sec = maxf(0.0, float(p.get("best_time_sec", 0.0)))
		run_shards.clear()
		var ids: Variant = p.get("run_shards", [])
		if ids is Array:
			for id in ids as Array:
				if id is String and not (id as String).is_empty():
					run_shards[id as String] = true
	last_saved_utc = maxi(0, int(data.get("saved_utc", 0)))
	_apply_audio()
	return true


## Serializes the profile to disk. Uses a temp file + rename when possible.
func save_data() -> bool:
	last_saved_utc = int(Time.get_unix_time_from_system())
	var data := to_dict()
	var payload := JSON.stringify(data, "\t")
	var file := FileAccess.open(TEMP_PATH, FileAccess.WRITE)
	if file == null:
		push_warning("ProgressStore: cannot open temp save file (%d)" % FileAccess.get_open_error())
		return false
	file.store_string(payload)
	file.close()

	var from_os := ProjectSettings.globalize_path(TEMP_PATH)
	var to_os := ProjectSettings.globalize_path(SAVE_PATH)
	var dir := DirAccess.open("user://")
	if dir != null and dir.rename_absolute(from_os, to_os) == OK:
		progress_saved.emit()
		return true

	# Fallback for platforms where rename_absolute is unavailable.
	var direct := FileAccess.open(SAVE_PATH, FileAccess.WRITE)
	if direct == null:
		push_warning("ProgressStore: cannot write save file (%d)" % FileAccess.get_open_error())
		return false
	direct.store_string(payload)
	direct.close()
	DirAccess.remove_absolute(from_os)
	progress_saved.emit()
	return true


func to_dict() -> Dictionary:
	return {
		"version": SAVE_VERSION,
		"settings": {
			KEY_MASTER_VOLUME: master_volume,
			KEY_JOYSTICK_SCALE: joystick_scale,
			KEY_SHOW_FPS: show_fps,
		},
		"progress": {
			"runs_started": runs_started,
			"runs_completed": runs_completed,
			"best_shards": best_shards,
			"best_time_sec": best_time_sec,
			"run_shards": run_shards.keys(),
		},
		"saved_utc": last_saved_utc,
	}


## Updates one whitelisted setting, clamps it, optionally persists, and emits settings_changed.
func set_setting(key: String, value: Variant, persist: bool = true) -> void:
	match key:
		KEY_MASTER_VOLUME:
			master_volume = clampf(float(value), 0.0, 1.0)
			_apply_audio()
		KEY_JOYSTICK_SCALE:
			joystick_scale = clampf(float(value), 0.65, 1.6)
		KEY_SHOW_FPS:
			show_fps = bool(value)
		_:
			push_warning("ProgressStore: unknown setting '%s'" % key)
			return
	settings_changed.emit(key, value)
	if persist:
		save_data()


func begin_run() -> void:
	runs_started += 1
	run_shards.clear()
	save_data()


func record_shard(shard_id: String) -> void:
	if shard_id.is_empty():
		return
	run_shards[shard_id] = true
	best_shards = maxi(best_shards, run_shards.size())
	save_data()


func has_shard(shard_id: String) -> bool:
	return run_shards.has(shard_id)


## Call when the district is restored. Keeps the fastest completion time.
func record_run_completed(elapsed_sec: float, shard_count: int) -> void:
	runs_completed += 1
	best_shards = maxi(best_shards, shard_count)
	var t := maxf(0.0, elapsed_sec)
	if t > 0.0 and (best_time_sec <= 0.0 or t < best_time_sec):
		best_time_sec = t
	run_shards.clear()
	save_data()


## Removes the save file and restores defaults. Call only on explicit user request.
func reset_all() -> void:
	master_volume = DEFAULT_MASTER_VOLUME
	joystick_scale = DEFAULT_JOYSTICK_SCALE
	show_fps = DEFAULT_SHOW_FPS
	runs_started = 0
	runs_completed = 0
	best_shards = 0
	best_time_sec = 0.0
	run_shards.clear()
	last_saved_utc = 0
	DirAccess.remove_absolute(ProjectSettings.globalize_path(SAVE_PATH))
	DirAccess.remove_absolute(ProjectSettings.globalize_path(TEMP_PATH))
	_apply_audio()
	for key in SETTING_KEYS:
		settings_changed.emit(key, to_dict()["settings"][key])


func _apply_audio() -> void:
	# Bus 0 ("Master") exists even in projects without an audio bus layout.
	if AudioServer.get_bus_count() > 0:
		var db := -80.0 if master_volume <= 0.001 else linear_to_db(master_volume)
		AudioServer.set_bus_volume_db(0, db)
