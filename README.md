# NEXORIA — Trial V1 (QE Infinite)

**Status:** Playable Godot 4.8 prototype — Aurelis District 1, Piece 1  
**Engine:** Godot 4.8 (GL Compatibility renderer)  
**Platform:** Android, performance target: POCO C55

NEXORIA is the working title for the game previously developed as QE Infinite. Aurelis is its initial cyberpunk AI-oriented city. SERVER 404 is planned as a chapter in the main storyline.

## Playable project (Godot 4.8)

The repository root is the actual playable Godot project that runs on the phone
(shown as **New Game ProjectNexoria** in the phone's Godot project list).

### Run it
1. Open `project.godot` with Godot 4.8 (on the phone: Godot Engine 4 project manager → Run).
2. The main scene is `aurelis_district_1_piece1.tscn`.

### Controls
- **Touch:** virtual joystick in the bottom-left corner (drag in the direction you want to move).
- **Keyboard:** arrow keys (`ui_left` / `ui_right` / `ui_up` / `ui_down`).

### Gameplay
- Explore Aurelis District 1 (Piece 1), a 3D collectathon arena with four beacon pillars.
- Collect all **8 Quantum Shards**; the HUD tracks `Quantum Shards: n / 8`.
- Collecting all 8 restores the district and shows the **DISTRICT RESTORED** overlay with a **Play again** button.
- Falling off the arena returns the player to the spawn point.

### Project layout
| Path | Purpose |
|---|---|
| `project.godot` | Engine configuration (1280×720, `canvas_items`/`expand`, GL Compatibility, Jolt physics) |
| `aurelis_district_1_piece1.tscn` | Main scene: ground, sun, world environment, player, follow camera, pillars, shards, HUD, joystick |
| `scripts/game.gd` | Shard counting, HUD status label, win panel and replay |
| `scripts/player.gd` | CharacterBody3D movement from the virtual joystick / arrow keys, gravity, fall reset |
| `scripts/camera_follow.gd` | Smoothed third-person follow camera |
| `scripts/shard.gd` | Shard spin/bob and pickup signal |
| `scripts/virtual_joystick.gd` | On-screen virtual joystick control |

### Verified on device (POCO C55, Godot 4.8 Android editor)
- Project loads and runs from the Godot project manager.
- Virtual joystick moves the player; the follow camera tracks the player.
- Collecting shards works and the HUD counter updates while playing.

## Established V1 design
- Elements: Thermal, Aqua, Volt and Cryo, with six unique two-element reactions.
- Resonants: equip/remove buffs connected to the Infinite Layer; not upgrade materials.
- Aurelis: the initial city.
- SERVER 404: a main-storyline chapter in an underground cyberpunk complex.

## Documentation
- [Project overview](docs/PROJECT_OVERVIEW.md)
- [Established decisions](docs/DECISIONS.md)
- [Development roadmap](docs/ROADMAP.md)

The earlier Unity exploration (graybox pieces, project shell) remains available on the
`foundation/project-shell` branch, and the small Godot renderer probe on `godot/phone-3d-test`.
The Godot project on `main` is the playable game.

Major changes to project identity, core systems, release scope, spending, or publishing require creator approval.
