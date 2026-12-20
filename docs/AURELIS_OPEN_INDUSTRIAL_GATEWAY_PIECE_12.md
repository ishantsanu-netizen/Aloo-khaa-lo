# Aurelis Graybox — Piece 12: Open Industrial Gateway

## Purpose
Create one large, static gateway frame to mark the transition from the river approach into the first industrial exploration sector. It is a visual threshold and orientation landmark only; the opening is permanently clear and no gate logic is implemented.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/IndustrialGatewayFrameGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `IndustrialGatewayFrameGenerator`

## Provisional dimensions and anchor
- Anchor: (-151, 1.5, 15), yaw 12 degrees.
- Clear opening width: 8 units.
- Frame height: 7 units.
- Beam depth: 0.8 units.
- Post width: 0.9 units.
- Crown height: 1.2 units.

Align this frame with the Piece 8 route and Piece 9 landmark chain. These coordinates are provisional and may need relocation.

## Scene setup
Create `Aurelis_Industrial_Gateway`, add the component, assign the shared industrial material, and use **Rebuild Industrial Gateway Frame** after changing dimensions. Keep the central span unobstructed. Collider is disabled by default.

## Validation
Check player clearance, camera framing, silhouette readability in night fog, mesh normals, and intersections with nearby pieces. No Unity compilation, scene assembly, Play Mode, APK build, or Poco C55 profiling has occurred.
