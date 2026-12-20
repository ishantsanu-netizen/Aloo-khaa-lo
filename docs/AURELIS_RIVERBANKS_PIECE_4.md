# Aurelis Graybox — Piece 4: Riverbanks and Shoreline

## Purpose
Create two irregular graybox shoreline meshes that frame the river corridor from Piece 3. This makes the water route readable in the landscape and establishes a clear transition between water and land.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/RiverbankGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `RiverbankGenerator`

## What it generates
- Separate left and right bank meshes.
- Three-point cross-section profile: low water-edge lip, raised middle bank, and a lower outer shoulder.
- Catmull–Rom path interpolation to follow the river's curved route.
- Seeded shoreline irregularity for repeatable results.
- Optional MeshColliders, disabled by default.
- Context menu command: **Rebuild Riverbanks**.

## Initial graybox settings
- River width: 24 units (must match Piece 3).
- Bank width: 16 units per side.
- Bank height: 2.5 units.
- Edge variation: 2 units.
- Subdivisions per route segment: 8.
- Seed: 404.
- Collider generation: off.

## Scene setup
1. Add a GameObject named `Aurelis_Riverbanks`.
2. Add `RiverbankGenerator`.
3. Keep its control points aligned with `RiverCorridorGenerator` and use the same river width.
4. Assign the same graybox shoreline material to both generated MeshRenderers after generation.
5. Use **Rebuild Riverbanks** from the component context menu after editing the route.

The generator creates its meshes as children named `Generated_Left_Bank` and `Generated_Right_Bank`. The script intentionally does not create material instances.

## Performance and limitations
- Uses static meshes generated on demand, not per-frame deformation.
- Mesh collision is opt-in.
- This is a blockout shoreline, not a final terrain/water blend. Rock scatter, vegetation, erosion detail, and final material blending are later polish tasks.
- Keep the generated bank route aligned with the river route; this first pass intentionally avoids coupling the two generators through hidden scene dependencies.

## Acceptance checklist
- [ ] Both banks follow the full river path.
- [ ] The left and right banks remain outside the water surface.
- [ ] Shoreline variation is repeatable with the same seed.
- [ ] No collider is created unless enabled.
- [ ] Inspect normals and material assignment in Unity.
- [ ] Profile the generated meshes on the Poco C55 target after a Unity build is available.

## Next piece
**Piece 5 — River Crossing / Broken Suspension Bridge**, reserved at the opening-story crossing.
