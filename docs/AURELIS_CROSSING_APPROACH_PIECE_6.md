# Aurelis Graybox — Piece 6: Crossing Approach and Landing Platforms

## Purpose
Connect both ends of the Piece 5 broken suspension bridge to the riverbanks. Each end receives a broad landing platform and a narrower approach deck extending away from the river. Four simple corner markers make the landing footprint readable during graybox navigation.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/CrossingApproachGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `CrossingApproachGenerator`

## Generated geometry
- One broad landing platform at each bridge endpoint.
- One narrower bank approach deck extending outward from each landing.
- Four low-detail corner markers per landing, configurable or disabled.
- A single combined static mesh.
- Optional combined MeshCollider, disabled by default.

## Initial graybox settings
- Bridge start point: (-32, 0, 0).
- Bridge end point: (32, -2, 0).
- Landing width: 11 units.
- Landing length: 12 units.
- Landing thickness: 0.8 units.
- Approach length: 16 units.
- Approach width: 7 units.
- Approach thickness: 0.65 units.
- End-side approach vertical offset: 0.25 units.
- Corner marker size: 0.55 units.
- Corner marker height: 1.1 units.
- Combined collider: off.

## Scene setup
1. Create a GameObject named `Aurelis_Crossing_Approaches`.
2. Add `CrossingApproachGenerator`.
3. Copy the exact `startPoint` and `endPoint` values from the Piece 5 bridge component.
4. Keep the generator in the same local coordinate frame as the bridge, or transform both parent objects identically.
5. Assign a shared industrial graybox material to the generated MeshRenderer.
6. Use **Rebuild Crossing Approaches** after changing endpoint or dimension values.

## Alignment notes
- The landing platforms are centered on the bridge endpoints.
- The approach decks extend away from the river, not toward the bridge span.
- The end-side approach includes a small configurable vertical offset to begin matching the lower far-bank endpoint.
- Adjust the endpoint elevations and approach offset to meet the actual bank surfaces once the scene is assembled.
- This component does not automatically inspect or conform to terrain height.

## Gameplay and performance notes
- This generator creates static geometry only. It does not implement player movement, jump assistance, climbing, checkpoints, story triggers, or bridge repair.
- No per-frame mesh updates or physics simulation are used.
- Collider generation is optional and off by default. Prefer a simplified collision layout after the scene is inspected in Unity.
- Final materials, lighting, terrain blending, water-edge dressing, and cinematic camera work are later tasks.

## Acceptance checklist
- [ ] Both landing platforms meet the bridge endpoints.
- [ ] Both approach decks extend onto their respective banks.
- [ ] No approach deck floats above or intersects the bank terrain after placement.
- [ ] Landing markers are visible and do not obstruct the intended route.
- [ ] Mesh normals and bounds are inspected in Unity.
- [ ] Collision is tested with the actual player controller before enabling the combined collider.
- [ ] The crossing is readable and fair in Play Mode.
- [ ] Profile the complete crossing on the Poco C55 target after an Android build is available.

## Validation status
Source has been authored for the existing scaffold. Unity compilation, scene placement, Play Mode traversal, Android build, and Poco C55 profiling have not yet been performed.

## Next piece
Piece 7 should establish the first bank-side transition terrain and readable route from the landing platforms into the opening district approach.
