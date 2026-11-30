# Play-test: GameScene (2026-11-30 15:59)
Driven in play mode by a virtual gamepad through the existing Input System actions (same path as the on-screen joystick/buttons).

- note: ignored Unity Search indexer startup exception (editor-only, unrelated to the game)
- [PASS] Move right with the stick: x 0.00 -> 3.76
- [PASS] Back wall blocks the player: stopped at y 6.98 (wall face starts at 7.0)
- [PASS] Pillar footprint blocks the player: stopped at x -9.74 (pillar at -10.5; open floor would allow -11.6)
- [PASS] Attack button press runs without errors: 0 errors/exceptions logged so far
- [PASS] Dodge button press runs without errors: 0 errors/exceptions logged so far
- PERF GameScene arena, view centred on spawn: spritesInView=23 (unlit 4) tilemapRenderers=9 distinctMaterials=2 distinctTextures=5 pointLights=6 (on screen 6, shadow-casting 6) particleSystems=6 alive=56/cap 72 shadowCasters=8 environmentTextures=6091KB
- PERF GameScene arena, view at the rear brazier corner: spritesInView=18 (unlit 2) tilemapRenderers=9 distinctMaterials=2 distinctTextures=7 pointLights=6 (on screen 3, shadow-casting 6) particleSystems=6 alive=54/cap 72 shadowCasters=8 environmentTextures=6091KB
- Errors/exceptions logged during the run: 0
