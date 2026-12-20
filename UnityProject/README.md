# NEXORIA Unity Project Shell

**Status:** Initial source scaffold — not yet an opened or tested Unity project.

This folder contains the first Unity C# source files and setup instructions. It is not a complete Unity project yet: generated project settings, package resolution, scenes, assets, and Android builds must be created and verified in the Unity Editor.

## Included source

- `Assets/_NEXORIA/Scripts/Core/GameBootstrap.cs` — startup component for the Bootstrap scene.
- `Assets/_NEXORIA/Scripts/Core/SceneFlow.cs` — small asynchronous scene-loading helper.

## Create the Unity project

1. On a compatible computer, install Unity Hub and a Unity Editor release that is currently supported for Android development.
2. Install the matching Android Build Support module, including the SDK, NDK, and OpenJDK components offered by that Unity Editor release.
3. Create a new 3D project. Keep the exact Editor version recorded in the repository once selected.
4. Copy the `Assets/_NEXORIA` folder from this scaffold into the new project's `Assets` folder.
5. Create two scenes:
   - `Bootstrap`
   - `Aurelis_Graybox`
6. In the Bootstrap scene, create an empty GameObject named `GameBootstrap` and attach the `GameBootstrap` component.
7. Add both scenes to the project's scene list in Build Settings / Build Profiles. Put `Bootstrap` first.
8. Save the scenes and open the project again to check for compiler errors.

## First smoke test

- Press Play with Bootstrap as the active scene.
- Confirm that the game changes to Aurelis_Graybox.
- Confirm that the Console has no NEXORIA errors.
- Build a development APK only after Android Build Support is installed and configured.
- Install and test on the target Android device before setting performance claims.

## Initial folder layout

```text
Assets/
  _NEXORIA/
    Art/
    Audio/
    Prefabs/
    Scenes/
    Scripts/
      Core/
    ScriptableObjects/
    Settings/
    Tests/
```

Create additional folders as their systems are implemented. Do not add empty placeholder frameworks or unnecessary packages.

## Important

The current repository scaffold does not include Unity's generated `ProjectSettings`, `Packages`, scene files, or a compiled APK. Do not treat this source scaffold as a playable build. The Editor version and graphics pipeline remain unpinned until verified against the actual development environment and target device.
