# Aurelis District 1 — Terrain Foundation (Piece 1)

**Status:** Source scaffold committed; Unity execution and visual validation pending.  
**Branch:** `foundation/project-shell`

## Goal

Piece 1 establishes the first organic terrain footprint for the Industrial Frontier. It is deliberately a base mesh: the river corridor, bridge, mountain masses, forest zones, industrial pads, and underground routes are separate follow-up pieces.

## Source

`UnityProject/Assets/_NEXORIA/Scripts/World/TerrainFoundationGenerator.cs`

The component creates a deterministic, irregular radial terrain mesh using seeded Perlin-noise sampling. It adds a MeshFilter, MeshRenderer, and MeshCollider requirement, generates a mesh on startup if no mesh is assigned, and exposes a Context Menu command named **Rebuild Terrain Foundation**.

## Unity setup

1. Open the NEXORIA Unity project when a compatible Unity Editor environment is available.
2. Create an empty GameObject named `Aurelis_TerrainFoundation`.
3. Add `TerrainFoundationGenerator`.
4. Assign a temporary graybox material to its MeshRenderer.
5. Use the component's context menu → **Rebuild Terrain Foundation**.
6. Confirm that the generated mesh is visible and its collider is present.
7. Adjust the seed to explore alternate organic outlines; keep the chosen seed fixed once the district layout is approved.

## Initial parameters

| Parameter | Initial value | Purpose |
|---|---:|---|
| Radius | 180 | Approximate base footprint radius in Unity units |
| Radial segments | 72 | Outline and angular mesh resolution |
| Radial rings | 24 | Interior mesh resolution |
| Edge variation | 22 | Irregularity of the outer boundary |
| Broad height | 18 | Large terrain undulation |
| Detail height | 4 | Smaller surface variation |
| Seed | 404 | Reproducible shape |

These are starter graybox values, not final world dimensions or a committed map scale. Adjust after checking the footprint against the intended camera, traversal, and device performance.

## Current limitations

- This is a single organic base footprint, not the complete Aurelis map.
- It does not yet carve the river, create the broken suspension bridge, or build mountain/forest/industrial subareas.
- It uses a generated mesh and collider; it has not been profiled on the Poco C55.
- The mesh is generated at runtime or through the component context menu. It is not yet saved as a reusable mesh asset by an editor-baking workflow.
- It has not yet been compiled or run in Unity. GitHub source verification is not a substitute for Unity compilation or device testing.

## Acceptance checks

- [ ] Script imports without compiler errors in the project's chosen Unity version.
- [ ] Rebuild creates a visible irregular footprint.
- [ ] Mesh normals face outward and the surface is visible from above.
- [ ] MeshCollider matches the generated surface.
- [ ] Changing the seed changes the outline while the same seed reproduces it.
- [ ] Runtime cost and collider cost are acceptable on the target Android device.

## Next piece

**Piece 2 — Natural landforms:** add separately controllable mountain masses and terrain shoulders around the footprint. The river corridor and crossing will be laid out as dedicated geometry so they can be tuned without distorting the base mesh.
