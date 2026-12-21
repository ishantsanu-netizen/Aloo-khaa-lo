# NEXORIA Unity Project Shell

**Status:** Source scaffold; not yet opened, compiled or tested in Unity.

This folder contains C# source for the bootstrap and Aurelis District 1 graybox. It is not a complete Unity project. Project settings, packages, scenes and Android builds still require a supported Unity Editor.

## Source inventory

- `Assets/_NEXORIA/Scripts/Core/`: GameBootstrap and SceneFlow.
- `Assets/_NEXORIA/Scripts/World/`: procedural generators for Aurelis terrain, river, crossing, industrial route and landmarks.
- See [final integration package](../docs/AURELIS_DISTRICT_1_GRAYBOX_FINAL_INTEGRATION_PIECE_15.md) for the complete Pieces 1–14 inventory and assembly order.
- See [source audit](../docs/AURELIS_GRAYBOX_SOURCE_AUDIT_AND_VALIDATION_STATUS.md) for checks and remaining validation.
- See [Android-only workflow](../docs/ANDROID_ONLY_WORKFLOW.md) for phone-first limitations.

## Create the Unity project

1. On a supported computer, install Unity Hub and a compatible Unity Editor release. Record the selected version.
2. Install matching Android Build Support, SDK, NDK and OpenJDK components.
3. Create a new 3D project. Copy `Assets/_NEXORIA` from this scaffold into the project's Assets folder.
4. Let Unity generate its project settings and package files. Resolve all compilation errors before scene assembly.
5. Create `Bootstrap` and `Aurelis_District_1_Graybox` scenes. The bootstrap is a startup scene; the district is the playable graybox scene described in Piece 15.
6. In Bootstrap, create a GameObject named GameBootstrap and attach the GameBootstrap component. In its Inspector, set **First Scene Name** to `Aurelis_District_1_Graybox`. The source default remains `Aurelis_Graybox`, so this override is required until the source default is deliberately updated.
7. Add both scenes to the build scene list, Bootstrap first. Follow Piece 15 to assemble the district.
8. Save scenes and check the Console.

## Validation

- Press Play with Bootstrap active; verify transition to the district scene.
- Inspect geometry, materials, alignment and collision in the Editor.
- Follow the four validation gates in Piece 15, including an Android development APK and Poco C55 profiling.
- Source-level review is not a substitute for Unity compilation or device testing.

## Important

No Unity-generated ProjectSettings, Packages, scene files or compiled APK are included yet. Editor version and graphics pipeline remain unpinned until verified against the development environment and target device. Do not treat this scaffold as a playable build.
