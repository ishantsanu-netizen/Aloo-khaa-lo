# Aurelis Graybox — Piece 9: Industrial Approach Landmarks and Navigation Cues

## Purpose
Add a small chain of recognizable industrial wayfinding structures beyond the river crossing. The landmarks help the player read the opening route at night and establish the corporate-controlled character of the Industrial Frontier. They are visual orientation aids only; they do not introduce new story events or gameplay systems.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/IndustrialApproachLandmarksGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `IndustrialApproachLandmarksGenerator`

## Landmark set
1. **River Approach Beacon** — the first marker after the crossing.
2. **Industrial Checkpoint Marker** — a taller marker that suggests controlled access deeper into the district.
3. **Frontier Sector Marker** — a larger silhouette that helps establish the direction of the next exploration space.

Each landmark is assembled into one combined mesh, with a low plinth, mast, sign plate, top beacon block and optional simple direction chevron. All landmarks share one optional material, keeping the generated geometry to one renderer and one draw call when the assigned material uses a single pass.

## Provisional anchor positions
- River Approach Beacon: (-165, 1.5, -6), yaw 18 degrees.
- Industrial Checkpoint Marker: (-176, 2, 3), yaw 42 degrees.
- Frontier Sector Marker: (-166, 2, 18), yaw 330 degrees.

These coordinates are provisional and must be aligned against the actual Piece 7 bank transition and Piece 8 route in the Unity scene.

## Initial settings
- Base width: 1.8 units.
- Base height: 0.55 units.
- Mast width: 0.28 units.
- Sign height: 0.75 units.
- Beacon size: 0.65 units.
- Direction chevrons: enabled per landmark by default.
- MeshCollider: disabled by default.
- Shared material: assign the district's common industrial graybox material.

## Scene setup
1. Create a GameObject named `Aurelis_Industrial_Approach_Landmarks`.
2. Add `IndustrialApproachLandmarksGenerator`.
3. Keep the component in the same local coordinate frame as Pieces 6–8, or apply matching parent transforms.
4. Assign the same simple industrial graybox material used by the route. Use a restrained emissive accent only if it is supported by the project's mobile material setup; avoid adding a real-time Light to every beacon.
5. Use **Rebuild Industrial Approach Landmarks** after changing anchor positions, yaw, or dimensions.
6. Check that the markers remain visible through the intended night fog without becoming brighter than the environment's main focal points.

## Technical notes
- Geometry is combined into one mesh at rebuild time; it is not regenerated every frame.
- The generated mesh has no texture dependency and uses a single material slot.
- No separate primitive GameObjects or per-marker lights are created.
- Collision is optional and disabled by default. Keep it disabled unless the player needs to stand on or physically interact with these structures.
- The optional direction chevron is a simple geometric cue, not a verified route arrow. Adjust each landmark's yaw in the scene to match the intended route direction.

## Scope boundaries
This piece does not implement navigation UI, minimap markers, pathfinding, checkpoint logic, access control, enemy placement, dialogue, or story triggers. The checkpoint-like appearance is environmental dressing only and does not imply a new story decision.

## Performance and validation
- Keep the three-marker chain as the initial scope.
- Inspect mesh normals, silhouette readability, route alignment, and fog visibility in Unity.
- Confirm that the assigned material renders correctly on Android.
- Unity compilation, scene assembly, Play Mode, Android APK generation, and Poco C55 profiling remain pending.

## Acceptance checklist
- [ ] All three landmarks appear at the intended approach locations.
- [ ] Their bases sit on the terrain without floating or sinking.
- [ ] Sign plates and chevrons point in the intended direction.
- [ ] The markers are readable in the night/fog composition.
- [ ] No excessive light sources or unnecessary renderers are introduced.
- [ ] Mesh normals and bounds are inspected.
- [ ] Collision remains disabled unless explicitly needed.
- [ ] The route and landmark chain are traversable and visually coherent in Play Mode.
- [ ] Android performance is profiled on the Poco C55.

## Next piece
Piece 10 can establish the first industrial perimeter boundary language—fences, barricades and controlled gaps—once the opening route and landmark alignment are reviewed.
