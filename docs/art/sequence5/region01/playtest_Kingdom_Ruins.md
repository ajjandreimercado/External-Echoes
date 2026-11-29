# Play-test: Biomes/Kingdom_Ruins (2026-11-29 11:04)
Driven in play mode by a virtual gamepad through the existing Input System actions (same path as the on-screen joystick/buttons).

- note: ignored Unity Search indexer startup exception (editor-only, unrelated to the game)
- [PASS] Move right with the stick: x 0.00 -> 3.59
- [PASS] Diagonal move with the stick: (3.59,-0.10) -> (2.41,1.26)
- [PASS] Castle wall blocks the player: stopped at y 21.98 (wall face starts at 22.0)
- [PASS] Castle gate is solid (no walking into the void): stopped at y 21.98
- [PASS] House footprint blocks the player: stopped at y 6.09 (house front at 6.1)
- [PASS] West forest canopy bounds the map: stopped at x -26.61 (canopy starts at -27.0)
- [PASS] South forest canopy bounds the map: stopped at y -14.49 (canopy starts at -15.0)
- [PASS] Encounter enemies stand on open plaza floor: SkeletonSentinel_1 (1.8,1.3), SkeletonSentinel_2 (1.8,0.5)
- [PASS] Encounter spawn box (|x|<=5.5, |y|<=3) has no static colliders: sampled every 0.5 units
- [PASS] Attack button press runs without errors: 0 errors/exceptions logged so far
- [PASS] Dodge button press runs without errors: 0 errors/exceptions logged so far
- PERF Kingdom, view on the plaza (spawn): spritesInView=33 (unlit 5) tilemapRenderers=9 distinctMaterials=2 distinctTextures=5 pointLights=17 (on screen 4, shadow-casting 0) particleSystems=3 alive=44/cap 62 shadowCasters=3 environmentTextures=4020KB
- PERF Kingdom, view on the wayside shrine: spritesInView=34 (unlit 5) tilemapRenderers=9 distinctMaterials=2 distinctTextures=5 pointLights=17 (on screen 8, shadow-casting 0) particleSystems=3 alive=42/cap 62 shadowCasters=3 environmentTextures=4020KB
- PERF Kingdom, view on the castle gate: spritesInView=31 (unlit 3) tilemapRenderers=9 distinctMaterials=2 distinctTextures=5 pointLights=17 (on screen 3, shadow-casting 0) particleSystems=3 alive=46/cap 62 shadowCasters=3 environmentTextures=4020KB
- Errors/exceptions logged during the run: 0
