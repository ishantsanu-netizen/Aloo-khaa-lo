# Aurelis District 1 — River Corridor (Piece 3)

**Status:** Source scaffold committed and fetched back from GitHub. Unity compilation and visual validation are pending.  
**Branch:** `foundation/project-shell`

## Goal

Piece 3 establishes the river corridor that cuts through the Industrial Frontier terrain and supports the opening approach to the broken suspension bridge.

This piece creates the river's visual surface only. River banks, shoreline terrain, rocks, bridge foundations, and the broken bridge itself are separate pieces so they can be positioned and tuned independently.

## Source

`UnityProject/Assets/_NEXORIA/Scripts/World/RiverCorridorGenerator.cs`

The component:
- Uses editable local-space control points.
- Interpolates a smooth route with Catmull–Rom curves.
- Generates a two-sided-width surface mesh along the route.
- Supports adjustable width, subdivisions, subtle deterministic width variation, and an optional collider.
- Does not simulate water physics or create material instances.

## Unity setup

1. Create an empty GameObject named `Aurelis_RiverCorridor`.
2. Place it at the intended district origin.
3. Add `RiverCorridorGenerator`.
4. Adjust the control points in local space so the river passes through the intended natural valley.
5. Use the component context menu → **Rebuild River Corridor**.
6. Assign a shared water-graybox material to the generated surface renderer.
7. Inspect the river from the opening bridge approach and the far-side panoramic reveal viewpoint.

## Initial parameters

| Parameter | Initial value | Purpose |
|---|---:|---|
| River width | 24 units | Starting water-surface width |
| Subdivisions per segment | 8 | Smoothness between control points |
| Width variation | 3 units | Small deterministic variation |
| Seed | 404 | Reproducible width variation |
| Collider | Off | Water surface does not need collision by default |

The starter control points create a diagonal, multi-bend route. They are placeholders and must be aligned with the terrain and mountain arrangement in Unity. They are not final map coordinates.

## Opening bridge reservation

Reserve a crossing location on the river route for the opening story:
- The bridge crosses the river at a visually legible bend or narrowing.
- The approach from the first bank must lead the player toward the damaged suspension bridge.
- The far bank must provide the panoramic view of the Industrial Frontier skyline.
- The crossing is a narrow surviving route through a heavily destroyed bridge.
- Do not build the bridge mesh in this piece; it belongs to a dedicated bridge piece.

## Current limitations

- This is a flat visual river surface, not a fluid simulation.
- It does not generate river banks, underwater terrain, shoreline clutter, foam, reflections, or current.
- It does not carve the river channel into the Piece 1 terrain mesh.
- The default route points are provisional and need to be fitted to the actual terrain layout.
- It has not been compiled or run in Unity. GitHub fetch verification confirms source storage only.

## Acceptance checks

- [ ] Script imports without compiler errors in the selected Unity version.
- [ ] Rebuild creates a continuous river surface through all control points.
- [ ] The route can be edited without changing the generator code.
- [ ] The surface normals face upward.
- [ ] Width and subdivisions are adjustable.
- [ ] The river fits within the terrain and does not intersect mountain bases unexpectedly.
- [ ] The opening crossing location is reserved and visible from the approach.
- [ ] Rendering cost is acceptable on the Poco C55.

## Next piece

**Piece 4 — Riverbanks and shoreline:** create irregular bank masses and transitions so the river feels embedded in the natural terrain rather than like a flat strip laid over the ground.
