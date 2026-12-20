# Aurelis Graybox — Piece 8: Industrial Frontier Opening Route

## Purpose
Create the first readable exploration corridor beyond the river crossing. The route leads from the far-bank transition terrain toward the opening area of the Industrial Frontier. It is a navigation graybox, not final road art or a complete district layout.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/IndustrialOpeningRouteGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `IndustrialOpeningRouteGenerator`

## Generated geometry
- A Catmull-Rom-smoothed route centreline from editable control points.
- A five-column low-poly surface mesh with a walkable central route and shoulders.
- Small deterministic variation along the outer edges.
- A subtle crowned centre profile for visual readability.
- Optional pairs of route-edge marker cubes.
- Optional route MeshCollider, disabled by default.

## Initial control points
- (-54, -1.5, 0)
- (-78, -1, 5)
- (-104, 0, 13)
- (-130, 1, 8)
- (-154, 1.5, -5)

## Initial settings
- Route width: 7 units.
- Shoulder width: 2 units.
- Subdivisions per segment: 8.
- Edge variation: 0.35 units.
- Centre crown: 0.12 units.
- Edge markers: enabled.
- Marker spacing: 12 units.
- Marker size: 0.45 units.
- Marker height: 0.9 units.
- Seed: 404.
- Collider: disabled.

## Scene setup
1. Create a GameObject named `Aurelis_Industrial_Opening_Route`.
2. Add `IndustrialOpeningRouteGenerator`.
3. Keep it in the same local coordinate frame as the Piece 6 and Piece 7 generators, or transform the parent objects identically.
4. Adjust the first control point to meet the far-bank Piece 7 patch and the final point to meet the intended opening exploration area.
5. Assign the shared industrial graybox material to the generated route surface.
6. Use **Rebuild Industrial Opening Route** after changing the control points or dimensions.

## Alignment and limitations
- The default control points are provisional and have not been scene-aligned in Unity.
- Piece 7's default transition coordinates and Piece 8's initial route point are intended as a starting relationship only; verify the actual join in the assembled scene.
- The generator does not sample the terrain foundation or automatically conform to terrain height.
- Route markers are visual only and have no colliders.
- This component does not implement navigation AI, player movement, checkpoints, story triggers, combat, or final road dressing.

## Performance and validation
- Geometry is generated on rebuild, not every frame.
- Keep the route subdivisions modest for the mobile target.
- Leave collision disabled until the mesh has been inspected and tested with the player controller.
- Verify joins, slopes, normals, marker placement, and route width in Unity.
- Profile the assembled crossing and opening route on the Poco C55 after an Android build is available.

## Acceptance checklist
- [ ] Route begins at the far-bank Piece 7 transition patch.
- [ ] Route ends at the intended Industrial Frontier opening area.
- [ ] The route is wide enough for the intended player traversal.
- [ ] No sharp height discontinuities or excessive slopes.
- [ ] Shoulders and edge markers are readable without obstructing traversal.
- [ ] Mesh normals and bounds are inspected.
- [ ] Collision is tested before enabling the route collider.
- [ ] Play Mode traversal is checked.
- [ ] Android performance is profiled on the target device.

## Validation status
Source and documentation have been authored for the existing Unity scaffold. Unity compilation, scene assembly, Play Mode, Android APK generation, and Poco C55 profiling have not been performed.

## Next piece
Piece 9 should establish the first approach-area landmarks and navigation cues that help the player orient themselves after leaving the river crossing.
