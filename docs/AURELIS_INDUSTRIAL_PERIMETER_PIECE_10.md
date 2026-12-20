# Aurelis Graybox — Piece 10: Industrial Perimeter Boundaries

## Purpose
Establish a readable boundary language around the first Industrial Frontier approach using simple industrial fence runs with deliberate openings. The boundaries frame the playable route and suggest corporate-controlled territory without blocking the intended crossing-to-district path.

This is environmental graybox scenery only. It does not implement security devices, traps, weapons, access-control logic, or combat.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/IndustrialPerimeterGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `IndustrialPerimeterGenerator`

## Initial layout
Two provisional fence runs frame the opening approach:
- River-side Boundary: (-185, 1.5, -12) to (-160, 1.5, -18).
- Outer Industrial Boundary: (-184, 1.5, 8) to (-162, 1.5, 28).

Each run has a configurable opening defined by normalized start/end values. The opening is left clear in the generated geometry so the player route is not accidentally sealed. Adjust the runs after Pieces 7–9 are placed in the same Unity scene.

## Generated geometry
- Repeated vertical posts at section boundaries.
- Two horizontal rails per section.
- Sparse vertical slats for an industrial fence silhouette.
- Intentional gaps at the configured opening intervals.
- All geometry combined into one mesh and one renderer.
- Optional MeshCollider, disabled by default.

## Initial settings
- Fence height: 3.2 units.
- Post width: 0.32 units.
- Rail thickness: 0.16 units.
- Slat width: 0.12 units.
- Section length: 3 units.
- Slat spacing: 0.85 units.
- Base clearance: 0.12 units.
- Shared material: assign the common industrial graybox material.
- Collider: disabled.

## Scene setup
1. Create a GameObject named `Aurelis_Industrial_Perimeter`.
2. Add `IndustrialPerimeterGenerator`.
3. Keep its transform in the same local coordinate frame as Pieces 6–9, or use matching parent transforms.
4. Assign the shared industrial graybox material.
5. Adjust each run's start/end positions to frame the route without overlapping the bridge, riverbanks, landmarks, or required traversal space.
6. Adjust the normalized opening intervals so each visible boundary has a clear passage.
7. Use **Rebuild Industrial Perimeter** after changing layout or dimensions.

## Technical notes
- Mesh generation happens only on rebuild, not every frame.
- The generator uses one combined mesh to limit renderer overhead.
- No separate lights or animated objects are created.
- The openings are geometric gaps, not interactive gates.
- The optional collider is off by default. If enabled later, test it against player movement and ensure the openings remain passable.
- The initial coordinates are provisional and are not guaranteed to align with earlier pieces until the scene is assembled.

## Performance and validation
- Keep the initial two-run layout; add more only after the opening composition is reviewed.
- Inspect mesh normals, post spacing, section joins, and opening widths in Unity.
- Confirm the shared material is compatible with the project's Android rendering setup.
- Check that the boundaries read through the intended night fog without dominating the skyline.
- Unity compilation, scene assembly, Play Mode, Android APK generation, and Poco C55 profiling have not been performed.

## Acceptance checklist
- [ ] Both fence runs appear in the intended approach area.
- [ ] Each configured opening remains unobstructed.
- [ ] Fence runs do not intersect the bridge, riverbanks, route, or landmark bases.
- [ ] Posts and rails have clean joins and correct normals.
- [ ] The silhouette reads as environmental perimeter dressing.
- [ ] Collision remains disabled unless explicitly required.
- [ ] Player traversal is checked in Play Mode.
- [ ] Android performance is profiled on the Poco C55.

## Next piece
Piece 11 should add a small number of static industrial barricade clusters to reinforce the boundary composition while preserving multiple readable traversal choices.
