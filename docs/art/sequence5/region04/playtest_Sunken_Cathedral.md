# Play-test: Biomes/Sunken_Cathedral (2026-11-29 13:32)
Driven in play mode by a virtual gamepad through the existing Input System actions (same path as the on-screen joystick/buttons).

- note: ignored Unity Search indexer startup exception (editor-only, unrelated to the game)
- [PASS] Move right with the stick: x 0.00 -> 3.78
- [PASS] West causeway crosses the water to the font chapel: (-9.5,3.0) -> (-18.05,2.98); chapel begins at x -15
- [PASS] East causeway crosses the water to the organ chapel: (9.5,3.0) -> (17.74,2.99); chapel begins at x 15
- [PASS] Aisle water channel is solid: (-9.6,-6.0) -> (-9.61,-6.00); water starts at x -10.0
- [PASS] Nave leads up into the apse: (-1.5,2.5) -> (-1.60,19.98); apse begins at y 14
- [PASS] Rose-window wall blocks the player: (-1.8,18.2) -> (-1.80,19.98); wall face starts at 20.0
- [PASS] Nave leads down into the narthex: (0.5,-5.0) -> (0.50,-12.49); narthex begins at y -8
- [PASS] Encounter enemies stand on open nave floor: SkeletonSentinel_1 (6.5,-1.2), SkeletonSentinel_2 (6.6,-1.7)
- [PASS] Encounter spawn box (|x|<=5.5, |y|<=3) has no static colliders: sampled every 0.5 units
- [PASS] Attack button press runs without errors: 0 errors/exceptions logged so far
- [PASS] Dodge button press runs without errors: 0 errors/exceptions logged so far
- PERF Cathedral, view on the crossing (spawn): spritesInView=20 (unlit 0) tilemapRenderers=9 distinctMaterials=1 distinctTextures=5 pointLights=12 (on screen 2, shadow-casting 0) particleSystems=7 alive=51/cap 69 shadowCasters=10 environmentTextures=5657KB
- PERF Cathedral, view on the apse: spritesInView=21 (unlit 5) tilemapRenderers=9 distinctMaterials=2 distinctTextures=5 pointLights=12 (on screen 6, shadow-casting 0) particleSystems=7 alive=51/cap 69 shadowCasters=10 environmentTextures=5657KB
- PERF Cathedral, view on the font chapel: spritesInView=18 (unlit 2) tilemapRenderers=9 distinctMaterials=2 distinctTextures=6 pointLights=12 (on screen 3, shadow-casting 0) particleSystems=7 alive=53/cap 69 shadowCasters=10 environmentTextures=5657KB
- Errors/exceptions logged during the run: 0
