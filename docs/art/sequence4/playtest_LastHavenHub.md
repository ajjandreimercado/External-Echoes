# Play-test: LastHavenHub (2026-11-30 15:55)
Driven in play mode by a virtual gamepad through the existing Input System actions (same path as the on-screen joystick/buttons).

- note: ignored Unity Search indexer startup exception (editor-only, unrelated to the game)
- [PASS] Portal trigger collider preserved: trigger=True radius=1
- [PASS] Portal dormant while the player is far: distance 6.50
- [PASS] Walking up with the stick activates the portal: distance 1.50
- [PASS] Walking away deactivates the portal: distance 7.50
- PERF LastHavenHub, view on portal: spritesInView=7 (unlit 2) tilemapRenderers=2 distinctMaterials=2 distinctTextures=6 pointLights=5 (on screen 5, shadow-casting 4) particleSystems=1 alive=5/cap 16 shadowCasters=0 environmentTextures=6091KB
- [PASS] Hub back wall blocks the player (existing hub room): stopped at y 4.99
- Errors/exceptions logged during the run: 0
