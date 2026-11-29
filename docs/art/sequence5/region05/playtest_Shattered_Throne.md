# Play-test: Biomes/Shattered_Throne (2026-11-29 13:54)
Driven in play mode by a virtual gamepad through the existing Input System actions (same path as the on-screen joystick/buttons).

- note: ignored Unity Search indexer startup exception (editor-only, unrelated to the game)
- [PASS] Move right with the stick: x 0.00 -> 3.47
- [PASS] The carpet leads to the dais, which blocks the player: (0.5,6.0) -> (0.60,12.49); dais front at y 12.5
- [PASS] The torn wall behind the throne is solid: (3.6,14.2) -> (3.60,15.98); wall face starts at 16.0
- [PASS] West corridor leads into the hall of fallen knights: (-8.0,5.5) -> (-20.89,5.60); hall begins at x -15
- [PASS] East corridor leads into the rift hall and the abyss stops the player: (9.0,5.5) -> (20.61,5.50); abyss starts at x 21
- [PASS] Carpet leads south into the antechamber: (0.5,-3.0) -> (0.60,-15.49); antechamber begins at y -10
- [PASS] Encounter enemies stand on open hall floor: SkeletonSentinel_1 (2.4,12.1), SkeletonSentinel_2 (1.1,-2.8)
- [PASS] Encounter spawn box (|x|<=5.5, |y|<=3) has no static colliders: sampled every 0.5 units
- [PASS] Attack button press runs without errors: 0 errors/exceptions logged so far
- [PASS] Dodge button press runs without errors: 0 errors/exceptions logged so far
- PERF Throne, view on the hall (spawn): spritesInView=26 (unlit 4) tilemapRenderers=9 distinctMaterials=2 distinctTextures=6 pointLights=17 (on screen 4, shadow-casting 6) particleSystems=11 alive=66/cap 88 shadowCasters=17 environmentTextures=6091KB
- PERF Throne, view on the dais: spritesInView=35 (unlit 8) tilemapRenderers=9 distinctMaterials=2 distinctTextures=9 pointLights=17 (on screen 7, shadow-casting 6) particleSystems=11 alive=64/cap 88 shadowCasters=17 environmentTextures=6091KB
- PERF Throne, view on the rift hall: spritesInView=28 (unlit 6) tilemapRenderers=9 distinctMaterials=2 distinctTextures=10 pointLights=17 (on screen 7, shadow-casting 6) particleSystems=11 alive=66/cap 88 shadowCasters=17 environmentTextures=6091KB
- Errors/exceptions logged during the run: 0
