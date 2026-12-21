# District 1 integration readiness

## Source inventory check
All 14 world generator files referenced by Pieces 1–14 were retrieved from the working branch. Each contains the expected Nexoria.World namespace and MonoBehaviour text; raw brace counts balance. Imports observed are UnityEngine and, where used, System.Collections.Generic. These are basic text checks, not a compiler or semantic audit.

GameBootstrap now defaults to Aurelis_District_1_Graybox; SceneFlow checks scene availability in the build list. Existing serialized Inspector values may need updating.

## Next Unity session
1. Create a supported Unity 3D project; record Editor version and render pipeline. Install matching Android build support.
2. Import Assets/_NEXORIA and resolve all compiler errors before assembly.
3. Create Bootstrap and Aurelis_District_1_Graybox; add both to the build list in that order. Verify the bootstrap scene name field.
4. Follow Piece 15 to assemble the terrain, river, banks, crossing, route and silhouettes. Align coordinates in the scene; defaults are provisional.
5. Use shared simple materials. Check normals, seams, scale, route clearance and collider placement.
6. Test rebuilds, scene transition and traversal in Play Mode.
7. Build a Development APK and measure loading, frame time, memory and thermal behaviour on Poco C55. Record results before increasing visual detail.

## Status
Source inventory checks only. No Unity compilation, scene assembly, visual inspection, Play Mode, APK build or device profiling has been performed. This is a 3D graybox, not a finished world. Full integration requires a supported Unity Editor environment. Keep work on foundation/project-shell until creator approval to merge.
