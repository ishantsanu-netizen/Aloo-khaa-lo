# Aurelis Graybox — Piece 13: Abandoned Power Station Silhouette

## Purpose
Establish the district's secondary landmark: a large abandoned power station visible beyond the first approach. This is a distant exterior silhouette, not the complete enterable facility. The established cooling towers and turbine-hall mass provide a recognizable skyline target.

## Unity source
- `UnityProject/Assets/_NEXORIA/Scripts/World/PowerStationSilhouetteGenerator.cs`
- Namespace: `Nexoria.World`
- Component: `PowerStationSilhouetteGenerator`

## Initial layout
- Anchor: (-88, 0, 54), yaw 28 degrees.
- Two cooling towers.
- One turbine-hall mass.
- One simple exhaust stack.
- Cooling tower height: 18 units.
- Cooling tower base radius: 4.2 units.
- Turbine hall: 22 × 8 × 12 units.
- Tower radial segments: 10.

Coordinates and dimensions are provisional. Place the station on a suitable terrain shelf after the full terrain and mountain meshes are assembled.

## Scene setup
Create `Aurelis_Power_Station_Silhouette`, add the component, assign the shared industrial material and use **Rebuild Power Station Silhouette**. Keep collision disabled for the distant landmark.

## Scope boundaries
This piece does not create reactor chambers, interior rooms, energy conduits, gameplay hazards, active machinery, lights, or story triggers. Those require separate design and validation.

## Validation
Check terrain contact, silhouette scale from the river reveal, tower normals, mountain overlap, fog visibility, and Android rendering. Unity compilation, scene assembly, Play Mode, APK build, and Poco C55 profiling remain pending.
