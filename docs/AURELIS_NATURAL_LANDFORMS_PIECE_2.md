# Aurelis District 1 — Natural Landforms (Piece 2)

**Status:** Source scaffold committed and fetched back from GitHub. Unity compilation and visual validation are pending.  
**Branch:** `foundation/project-shell`

## Goal

Piece 2 adds a small group of irregular mountain masses around the terrain foundation. These masses establish the natural skyline and create terrain shoulders around the Industrial Frontier without turning the whole map into a regular geometric island.

## Source

`UnityProject/Assets/_NEXORIA/Scripts/World/MountainMassGenerator.cs`

The component creates a deterministic group of individually varied radial mountain meshes. Each mountain receives its own seeded variation in footprint, height, summit direction, and surface profile. Optional MeshColliders can be generated for graybox traversal tests.

## Unity setup

1. Add an empty GameObject named `Aurelis_NaturalLandforms` near the terrain foundation.
2. Add `MountainMassGenerator`.
3. Assign a shared graybox material to the generated mountain renderers after generation, or assign a suitable material through a project-level setup step.
4. Use the component context menu → **Rebuild Mountain Masses**.
5. Inspect the group from the river-bridge approach and the intended panoramic reveal viewpoint.
6. Change the seed to explore alternate arrangements; lock the selected seed when the district footprint is approved.

## Initial parameters

| Parameter | Initial value | Purpose |
|---|---:|---|
| Mountain count | 4 | Number of separate mountain masses |
| Placement radius | 155 | Distance of the group around the center |
| Base radius | 42 | Approximate mountain footprint radius |
| Height | 68 | Approximate mountain height |
| Radial segments | 32 | Around-the-mountain mesh resolution |
| Vertical rings | 20 | Slope mesh resolution |
| Irregularity | 9 | Surface and footprint variation |
| Summit offset | 12 | Asymmetric summit placement |
| Seed | 404 | Reproducible arrangement |

These are initial blockout values. They are not final terrain dimensions and must be adjusted against the Piece 1 footprint and planned routes.

## Performance notes

- Default group: four mountains, each with a modest mesh.
- MeshColliders are enabled by default for blockout traversal; disable them for distant decorative masses if they are not needed for collision.
- Avoid rebuilding repeatedly during gameplay. Generate in setup/editor workflow and profile the result in Unity.
- Assign shared materials; do not create a unique material instance per mountain.
- The generator is not a substitute for final sculpted terrain or optimized collision meshes.

## Current limitations

- The script creates mountain masses only; it does not yet carve the river, add forests, or create the broken bridge.
- Mountain placement is an initial radial arrangement, not a final hand-authored district layout.
- The generated mesh is not yet baked to reusable mesh assets by an editor tool.
- The script has not been compiled or executed in Unity. GitHub fetch verification confirms source storage only, not runtime correctness.

## Acceptance checks

- [ ] Script imports without compiler errors in the selected Unity version.
- [ ] Rebuild creates the configured number of distinct mountain masses.
- [ ] The same seed reproduces the same arrangement and shapes.
- [ ] Different seeds produce visibly different organic shapes.
- [ ] Mountain surfaces render with outward-facing normals.
- [ ] Optional colliders match the generated meshes.
- [ ] The masses frame the district rather than blocking the main industrial skyline.
- [ ] Collider and rendering cost are acceptable on the Poco C55.

## Next piece

**Piece 3 — River corridor:** define the river's route through the terrain foundation and reserve the broken suspension bridge crossing used by the opening story.
