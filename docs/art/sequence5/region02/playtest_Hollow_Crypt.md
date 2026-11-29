# Play-test: Biomes/Hollow_Crypt (2026-11-29 11:34)
Driven in play mode by a virtual gamepad through the existing Input System actions (same path as the on-screen joystick/buttons).

- note: ignored Unity Search indexer startup exception (editor-only, unrelated to the game)
- [PASS] Move right with the stick: x 0.00 -> 3.47
- [PASS] Ossuary wall blocks the player: stopped at y 4.99 (wall face starts at 5.0)
- [PASS] Sealed chapel gate is solid: (0.5,17.5) -> (0.50,19.98); gate face starts at 20.0
- [PASS] Central burial wall blocks the south aisle: (-25.5,-3.5) -> (-25.50,-2.02); wall face starts at -2.0
- [PASS] West corridor leads into the burial gallery: (-8.0,-0.5) -> (-15.61,-0.40); gallery begins at x -13
- [PASS] East corridor leads into the catacomb: (9.0,-0.5) -> (18.74,-0.50); catacomb begins at x 14
- [PASS] North corridor leads into the effigy chapel: (0.5,4.5) -> (0.60,15.09); chapel begins at y 12
- [PASS] South corridor leads to the entrance: (0.5,-5.5) -> (0.50,-14.27); entrance begins at y -11
- [PASS] Encounter enemies stand on open hall floor: SkeletonSentinel_2 (8.8,1.3), SkeletonSentinel_1 (8.0,1.5)
- [PASS] Encounter spawn box (|x|<=5.5, |y|<=3) has no static colliders: sampled every 0.5 units
- [PASS] Attack button press runs without errors: 0 errors/exceptions logged so far
- [PASS] Dodge button press runs without errors: 0 errors/exceptions logged so far
- PERF Crypt, view on the ossuary hall (spawn): spritesInView=42 (unlit 6) tilemapRenderers=9 distinctMaterials=2 distinctTextures=6 pointLights=17 (on screen 6, shadow-casting 5) particleSystems=7 alive=53/cap 65 shadowCasters=7 environmentTextures=4539KB
- PERF Crypt, view on the effigy chapel: spritesInView=26 (unlit 4) tilemapRenderers=9 distinctMaterials=2 distinctTextures=6 pointLights=17 (on screen 4, shadow-casting 5) particleSystems=7 alive=55/cap 65 shadowCasters=7 environmentTextures=4539KB
- PERF Crypt, view on the burial gallery: spritesInView=18 (unlit 2) tilemapRenderers=9 distinctMaterials=2 distinctTextures=5 pointLights=17 (on screen 3, shadow-casting 5) particleSystems=7 alive=52/cap 65 shadowCasters=7 environmentTextures=4539KB
- Errors/exceptions logged during the run: 0
