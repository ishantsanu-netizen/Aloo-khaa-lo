# NEXORIA — Unity Technical Foundation

Status: Initial technical blueprint  
Project: NEXORIA Trial V1  
Repository: ishantsanu-netizen/Aloo-khaa-lo

## 1. Purpose

Establish a maintainable Unity project foundation for an Android-first, offline-focused game. The first playable target is the Poco C55. Visual ambition must be balanced against stable frame pacing, memory use, thermal behavior, storage, and load times on that device.

This document is a blueprint. It does not claim that a Unity project or playable build has already been created.

## 2. Locked project constraints

- Engine: Unity.
- First platform: Android.
- Initial performance target: Poco C55.
- First playable region: a small, bounded section of Aurelis.
- Trial V1 and Premium are separate games.
- Trial V1 is designed to work offline.
- Build systems in small, testable milestones.
- Keep the existing GitHub repository name; do not rename it.

The exact Unity Editor version, render pipeline, Android API target, and package versions must be pinned when the actual project is created and checked against current Unity support requirements.

## 3. Proposed architecture

Use a small number of clear runtime systems. Avoid introducing complex frameworks or third-party dependencies before they are needed.

| System | Responsibility |
|---|---|
| Bootstrap | Starts the game, validates essential services, opens the first scene |
| SceneFlow | Controls scene transitions and loading screens |
| SaveSystem | Versioned local save data and safe save/load handling |
| Input | Abstracts touch controls and future input options |
| Player | Character movement, camera, interaction |
| World | Aurelis environment, points of interest, world streaming if needed |
| Combat | Health, damage, abilities, combat state |
| Elements | Thermal, Aqua, Volt, Cryo and their defined reactions |
| Quest | Main quest, side quest, objectives and progression |
| NPC | NPC data, dialogue and limited V1 behavior |
| UI | Menus, HUD, handbook, settings and accessibility options |
| Audio | Music, ambience, sound effects and volume settings |

Systems should communicate through narrow interfaces or events where useful. Avoid global mutable state and circular dependencies.

## 4. Proposed Unity folder structure

    Assets/
      _NEXORIA/
        Art/
          Environment/
          Characters/
          Materials/
          VFX/
        Audio/
          Music/
          Ambience/
          SFX/
        Prefabs/
          Player/
          World/
          NPCs/
          UI/
        Scenes/
          Bootstrap/
          Aurelis/
          Interiors/
          Tests/
        Scripts/
          Core/
          Input/
          Player/
          Camera/
          World/
          Combat/
          Elements/
          Quests/
          NPC/
          UI/
          Save/
          Audio/
        ScriptableObjects/
          Characters/
          Items/
          Abilities/
          Quests/
          Dialogue/
          World/
        Settings/
        Tests/
      Plugins/
    Packages/
    ProjectSettings/

Keep source assets and generated/imported assets organized. Do not commit temporary build output, caches, credentials, signing keys, or private player data.

## 5. Android and performance strategy

- Start with a small test scene before building the full city.
- Use a conservative mobile rendering baseline; evaluate the render pipeline only after a device test.
- Prefer baked lighting for static environments where practical.
- Use level-of-detail (LOD), occlusion culling where it helps, and controlled view distances.
- Pool frequently reused objects such as common effects and projectiles when profiling shows a benefit.
- Compress textures and audio appropriately; set sensible maximum texture sizes.
- Limit real-time lights, transparent overdraw, expensive shaders, and simultaneous particle effects.
- Avoid loading the entire city and all interiors into memory at once.
- Profile on the actual target phone; Editor performance is not a substitute.
- Measure frame time, memory, loading time, battery/thermal behavior, and crash rate.

Do not set an arbitrary large install-size target before measuring the device and content budget.

## 6. Data and save design

Use data-driven definitions for elements, abilities, quests, dialogue, and world points of interest. ScriptableObjects are suitable for authored game definitions; runtime player progress should be stored separately.

The save format should:
- Include a schema version.
- Handle missing or newly added fields safely.
- Write to a temporary file before replacing the previous save where supported.
- Keep a backup or recovery path.
- Never store passwords, API secrets, or signing credentials in the game repository.

Trial V1 should not require an online account to load a local save.

## 7. First implementation milestones

1. **Project shell:** create the Unity project, pin the Editor version, configure Android build support, and commit the clean baseline.
2. **Bootstrap:** launch into a minimal scene and handle basic scene transitions.
3. **Input and player:** implement touch movement, camera follow, and basic interaction.
4. **Graybox test area:** create a small Aurelis test space using simple placeholder geometry.
5. **Device profiling:** build and install an early Android test on the target phone; record performance and stability.
6. **Core gameplay slice:** add one interactable NPC, one quest objective, and a minimal combat test.
7. **Element prototype:** validate the four elements and six planned two-element reactions in an isolated test arena.
8. **Save/load:** persist basic settings and player progress locally.

Each milestone should have a test checklist and a known-good commit before the next system is added.

## 8. Initial acceptance criteria

The foundation is ready to expand when:
- The project opens in the pinned Unity Editor version without errors.
- Android build support is configured.
- A development build installs and launches on the target phone.
- Touch movement and camera control work in a small test area.
- Scene transitions do not lose basic player state.
- Local save/load survives an app restart.
- A repeatable profiling checklist and baseline measurements are recorded.

## 9. Current limitations and next dependency

The repository currently serves as the project documentation headquarters. This blueprint is not a Unity project, compiled APK, or tested game build.

The next practical dependency is access to a compatible Unity Editor environment that can create and build the project. GitHub can hold source files and documentation, but it cannot replace the Unity Editor or an Android build environment.
