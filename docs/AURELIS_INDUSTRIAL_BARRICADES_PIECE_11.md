# Aurelis Graybox — Piece 11: Static Industrial Barricade Clusters

## Purpose
Add a limited set of static industrial barricade clusters to reinforce the perimeter composition. They are environmental props only, not traps, hazards, weapons, or interactive security systems.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/IndustrialBarricadeClusterGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `IndustrialBarricadeClusterGenerator`

## Initial clusters
- River Route Shoulder: (-171, 1.5, -9), three barriers.
- Outer Boundary Bend: (-181, 1.5, 17), two barriers.
- Checkpoint Approach: (-158, 1.5, 12), two barriers.

All anchors and rotations are provisional. Move them after assembling Pieces 7–10 so that no cluster blocks the intended route, bridge landing, landmark, or perimeter opening.

## Generated geometry
Each barrier uses a simple low-poly body and ground foot, with optional side caps. All barriers are combined into one mesh and one renderer. A MeshCollider can be enabled but is disabled by default.

## Scene setup
1. Create `Aurelis_Industrial_Barricades`.
2. Add `IndustrialBarricadeClusterGenerator`.
3. Assign the common industrial graybox material.
4. Align cluster anchors in the assembled scene.
5. Keep collision disabled until the player route is validated.
6. Use **Rebuild Industrial Barricade Clusters** after edits.

## Performance and validation
The mesh is generated only on rebuild. No lights, animation, or per-barrier GameObjects are created. Inspect intersections, normals, and visibility in Unity. Unity compilation, scene assembly, Play Mode, Android APK generation, and Poco C55 profiling remain pending.

## Acceptance checklist
- [ ] Clusters frame spaces without sealing route openings.
- [ ] No overlap with bridge, riverbanks, route, landmarks, or fence runs.
- [ ] Bases sit on the terrain.
- [ ] Mesh normals and bounds are checked.
- [ ] Collider remains disabled unless specifically needed.
- [ ] Player traversal and Android performance are validated.
