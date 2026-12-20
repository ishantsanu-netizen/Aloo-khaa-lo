# Aurelis Graybox — Piece 5: Broken Suspension Bridge

## Purpose
Create the damaged suspension bridge used for the opening river crossing. The bridge is intentionally a stylized graybox landmark: a narrow, incomplete route with a clear central gap and a dramatic silhouette.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/BrokenSuspensionBridgeGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `BrokenSuspensionBridgeGenerator`

## Generated geometry
- Repeated deck planks with seeded missing sections.
- A guaranteed central damaged gap at an editable position.
- Two suspension tower frames.
- Two sagging main cable runs.
- Thin vertical hangers, with optional missing sections.
- One combined static mesh to reduce renderer count.

## Initial graybox settings
- Deck width: 5 units.
- Deck thickness: 0.45 units.
- Plank length: 2.2 units.
- Plank count: 30.
- Random deck damage: 28%.
- Forced gap center: 0.58 along the span.
- Forced gap size: 0.12 of the span.
- Tower height: 10 units.
- Main cable radius: 0.16 units.
- Hanger radius: 0.055 units.
- Seed: 404.

## Scene setup
1. Add a GameObject named `Aurelis_Opening_Bridge`.
2. Add `BrokenSuspensionBridgeGenerator`.
3. Set startPoint and endPoint to the two ends of the reserved river crossing.
4. Align the bridge span across the river and above the water surface.
5. Assign a shared industrial bridge graybox material to the generated MeshRenderer.
6. Use **Rebuild Broken Suspension Bridge** after changing the route or damage settings.

All generated geometry is placed under `Generated_Broken_Suspension_Bridge`. The bridge is built as one mesh and does not create per-plank colliders.

## Gameplay and performance notes
- The narrow surviving deck and central gap establish the visual traversal challenge.
- This generator creates geometry only; character movement, climbing rules, jump tuning, checkpoints, and story triggers are separate gameplay tasks.
- No physics simulation is used.
- No collider is generated in this first pass. Add a deliberately simplified traversal collider after the bridge is placed and tested in the actual scene.
- Final material, lighting, fog, and cinematic camera work are not included.

## Acceptance checklist
- [ ] Bridge spans the river corridor without intersecting the water surface.
- [ ] Tower frames and cables are visible from the opening approach.
- [ ] Deck damage is repeatable with the same seed.
- [ ] The forced gap is visible and leaves a narrow route only if the scene design requires it.
- [ ] Generated mesh normals and bounds are checked in Unity.
- [ ] Confirm the opening traversal is fair and readable in Play Mode.
- [ ] Profile the scene on the Poco C55 target after a Unity build is available.

## Next piece
**Piece 6 — Crossing Approach and Landing Platforms**, connecting both riverbanks to the bridge and defining safe arrival/departure areas.
