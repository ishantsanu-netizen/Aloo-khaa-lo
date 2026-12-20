# Aurelis Graybox — Piece 7: Bank-side Transition Terrain

## Purpose
Create two low-poly terrain aprons beyond the Piece 6 approach decks. The aprons provide a readable transition from the bridge crossing into the first district-side ground area. They are deliberately separate from the global terrain foundation and riverbank generators.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/BankTransitionTerrainGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `BankTransitionTerrainGenerator`

## Generated geometry
- One configurable transition patch beyond the near-bank approach.
- An optional mirrored/offset patch for the opposite bank.
- A low-poly grid with configurable length and width subdivisions.
- Deterministic small edge variation and a subtle centre rise.
- Optional MeshColliders, disabled by default.

## Initial settings
- Near edge: (-32, -2, -28) to (-32, -2, 28).
- Far edge: (-54, -1.5, -38) to (-54, -1.5, 38).
- Length segments: 8.
- Width segments: 4.
- Edge noise: 0.8 units.
- Centre rise: 0.5 units.
- Opposite bank generation: enabled.
- Opposite offset: (64, -2, 0).
- Seed: 404.
- Colliders: disabled.

## Scene setup
1. Create a GameObject named `Aurelis_Bank_Transition_Terrain`.
2. Add `BankTransitionTerrainGenerator`.
3. Keep this component in the same local coordinate frame as the Piece 5 bridge and Piece 6 crossing approaches.
4. Adjust the four edge points so the near edge meets the outer end of each Piece 6 approach deck and the far edge meets the intended district ground.
5. Assign the shared graybox terrain material to both generated MeshRenderers.
6. Use **Rebuild Bank Transition Terrain** after editing the edge points.

## Alignment and limitations
- The default points are provisional layout coordinates, not verified scene alignment.
- The opposite patch uses a configurable offset; change it to match the actual bridge axis and second bank.
- The generator does not sample or conform to TerrainFoundationGenerator or RiverbankGenerator heights.
- The patch is static geometry. It does not implement player traversal, pathfinding, checkpoints, story triggers, or terrain sculpting.

## Performance and validation
- Low default grid density; no per-frame mesh updates.
- Colliders remain off until inspected and tested with the player controller.
- Confirm there are no gaps, floating edges, or intersections with the Piece 6 decks in Unity.
- Inspect normals, material assignment, and collision in the Editor.
- Profile the assembled crossing on the Poco C55 after an Android build is available.

## Acceptance checklist
- [ ] Near edge meets the outer edge of the corresponding Piece 6 approach.
- [ ] Far edge blends into the first district ground route.
- [ ] Opposite-bank patch is correctly positioned and oriented.
- [ ] No visible gaps or excessive overlap at either join.
- [ ] Mesh normals and bounds are inspected in Unity.
- [ ] Collision is tested before enabling colliders.
- [ ] Play Mode traversal is checked.
- [ ] Android performance is profiled on the target device.

## Validation status
Source and documentation have been authored for the existing Unity scaffold. Unity compilation, scene assembly, Play Mode, Android APK generation, and Poco C55 profiling have not been performed.

## Next piece
Piece 8 should define the first readable route corridor from the far-bank transition into the Industrial Frontier's opening exploration space.
