# Play-test: Biomes/Weeping_Forest (2026-11-29 13:12)
Driven in play mode by a virtual gamepad through the existing Input System actions (same path as the on-screen joystick/buttons).

- note: ignored Unity Search indexer startup exception (editor-only, unrelated to the game)
- [PASS] Move right with the stick: x 0.00 -> 3.65
- [PASS] The plank bridge carries the player across the bog: (9.0,0.0) -> (26.61,0.00); bog spans x 11-22
- [PASS] Bridge north rail blocks (no stepping into the bog): (16.5,0.0) -> (16.50,0.99); rail starts at y 1.0
- [PASS] Bridge south rail blocks: (16.5,0.0) -> (16.50,-0.49); rail starts at y -1.0
- [PASS] Bog water is solid from the shore: (9.0,-4.0) -> (10.61,-4.48); water starts at x 11.0
- [PASS] West forest canopy bounds the map: (-25.0,-1.0) -> (-26.61,-1.00); canopy starts at -27.0
- [PASS] South forest canopy bounds the map: (1.0,-12.5) -> (1.00,-14.49); canopy starts at -15.0
- [PASS] North path reaches the weeping shrine: (0.0,9.5) -> (0.00,19.29); shrine glade at y 18+
- [PASS] Encounter enemies stand on open clearing floor: SkeletonSentinel_2 (10.4,-4.0), SkeletonSentinel_1 (10.2,-3.4)
- [PASS] Encounter spawn box (|x|<=5.5, |y|<=3) has no static colliders: sampled every 0.5 units
- [PASS] Attack button press runs without errors: 0 errors/exceptions logged so far
- [PASS] Dodge button press runs without errors: 0 errors/exceptions logged so far
- PERF Forest, view on the stone circle (spawn): spritesInView=28 (unlit 9) tilemapRenderers=9 distinctMaterials=2 distinctTextures=6 pointLights=16 (on screen 4, shadow-casting 0) particleSystems=3 alive=48/cap 62 shadowCasters=0 environmentTextures=5096KB
- PERF Forest, view on the bridge: spritesInView=28 (unlit 9) tilemapRenderers=9 distinctMaterials=2 distinctTextures=8 pointLights=16 (on screen 6, shadow-casting 0) particleSystems=3 alive=49/cap 62 shadowCasters=0 environmentTextures=5096KB
- PERF Forest, view on the hollow-tree grove: spritesInView=59 (unlit 14) tilemapRenderers=9 distinctMaterials=2 distinctTextures=6 pointLights=16 (on screen 4, shadow-casting 0) particleSystems=3 alive=50/cap 62 shadowCasters=0 environmentTextures=5096KB
- Errors/exceptions logged during the run: 0
