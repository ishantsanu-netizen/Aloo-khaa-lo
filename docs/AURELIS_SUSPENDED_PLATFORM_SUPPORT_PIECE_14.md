# Aurelis Graybox — Piece 14: Suspended Industrial Platform Support

## Purpose
Add one distant elevated platform silhouette supported by industrial pylons and broad structural braces. It introduces the district's signature suspended-platform language and gives the skyline a strong vertical landmark.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/SuspendedPlatformSupportGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `SuspendedPlatformSupportGenerator`

## Provisional dimensions
- Anchor: (-118, 16, 34), yaw 18 degrees.
- Deck: 20 × 10 × 1.1 units.
- Support height: 16 units.
- Support width: 0.9 units.
- Four pylons and two broad underside braces.

The position is a visual placeholder only. Confirm that the structure is supported by the terrain/mountain composition and does not intersect the power-station silhouette or block the opening reveal.

## Scene setup
Create `Aurelis_Suspended_Platform_Support`, add the component, assign the common industrial material, and use **Rebuild Suspended Platform Support**. Keep collision disabled; this is a skyline silhouette, not a playable platform yet.

## Scope boundaries
No player access, lifts, cables with physics, moving platforms, enemies, lights, or platform interiors are implemented. Those belong to later validated gameplay and environment passes.

## Validation
Inspect scale from the river reveal, pylon terrain contact, silhouette overlap, normals, and mobile rendering. Unity compilation, scene assembly, Play Mode, APK build, and Poco C55 profiling remain pending.
