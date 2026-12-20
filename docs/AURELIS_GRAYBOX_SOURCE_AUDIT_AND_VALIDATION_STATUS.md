# Aurelis District 1 Graybox — Source Audit and Validation Status

**Branch:** `foundation/project-shell`  
**Audit scope:** Pieces 1–5 procedural world generators  
**Date:** 2026-12-21

## Executive status

The five generator source files were retrieved from the working branch and reviewed. Three source-level fixes were committed during this audit:

1. **MountainMassGenerator:** explicitly destroys generated runtime meshes during rebuild/cleanup instead of only deleting their GameObjects.
2. **RiverCorridorGenerator:** explicitly destroys the generated river mesh during rebuild/cleanup instead of dropping the reference.
3. **BrokenSuspensionBridgeGenerator:** reverses the tube side triangle winding so suspension cable surfaces face outward.

All five files were fetched again after the fixes. Each contains the expected `Nexoria.World` namespace and has balanced opening/closing braces.

**This is a source review, not a Unity build.** The current execution environment does not provide Unity Editor, Unity assemblies, or a C# compiler. No Unity compilation, scene rendering, Play Mode test, Android APK build, or Poco C55 profiling has been performed.

## Audited files

| Piece | Source file | Source-level status |
|---|---|---|
| 1 — Terrain foundation | `TerrainFoundationGenerator.cs` | Reviewed; no source edit in this pass |
| 2 — Natural landforms | `MountainMassGenerator.cs` | Mesh cleanup fixed |
| 3 — River corridor | `RiverCorridorGenerator.cs` | Mesh cleanup fixed |
| 4 — Riverbanks | `RiverbankGenerator.cs` | Reviewed; no source edit in this pass |
| 5 — Broken suspension bridge | `BrokenSuspensionBridgeGenerator.cs` | Cable tube winding fixed |

## Important integration checks still required in Unity

### Scene assembly
- Create one scene root for the Aurelis terrain blockout.
- Add the five generators as separate child GameObjects.
- Ensure each component has its required MeshFilter, MeshRenderer, and MeshCollider components where specified.
- Keep river and riverbank control points aligned; the river width in both generators must match.
- Position the bridge across the reserved crossing and adjust its start/end heights to the actual bank elevations.
- Assign shared graybox materials to generated MeshRenderers.

### Geometry and collision
- Inspect terrain, mountain, river, bank, and bridge normals in Scene view.
- Confirm the river surface sits between the banks and does not z-fight with the terrain.
- Confirm the bridge deck is reachable from both banks.
- Add simplified traversal collision only after the visual layout is approved.
- Check the broken bridge gap and confirm the intended narrow route is fair and traversable.

### Runtime and mobile
- Enter Play Mode and confirm each generator creates exactly one generated root.
- Trigger each Rebuild context menu command more than once and check for duplicate objects or memory growth.
- Check collider cooking and character traversal.
- Build an Android Development APK and test loading, frame pacing, memory, and thermal behaviour on the Poco C55.
- Reduce collider density, mesh detail, and material complexity if profiling shows pressure.

## Known design limitations of this graybox pass

- The generators create blockout meshes, not final sculpted terrain or production materials.
- The river and bank paths are authored independently and must be kept synchronized manually.
- The bridge geometry is visual only in this pass; traversal logic, climb points, checkpoints, and story triggers are not implemented.
- No final lighting, fog volumes, post-processing, water shader, vegetation, or environmental audio is included.

## Validation checklist

- [x] Retrieve all five source files from the working branch.
- [x] Confirm expected namespace and balanced braces for all five files.
- [x] Fix mountain generated-mesh cleanup.
- [x] Fix river generated-mesh cleanup.
- [x] Correct suspension cable tube face winding.
- [ ] Compile scripts in the project's selected Unity version.
- [ ] Assemble and inspect the five pieces in a Unity scene.
- [ ] Run Play Mode rebuild/reload checks.
- [ ] Validate bridge traversal and collision.
- [ ] Build Android Development APK.
- [ ] Profile on Poco C55.

## Next executable milestone

**Unity Integration Pass:** import the branch into the Unity project, compile, assemble the five generators into a single Aurelis blockout scene, inspect the meshes, then run the Android Development build on the target phone.
