# Plan: swap the Castle Ruins art into GameScene (M10.2)

Status: **executed 2026-11-29.** Results in the section at the end; on-device sign-off pending.

## What the code says (facts this plan rests on)
- **Every encounter spawns around the origin.** `DungeonRoomManager` calls `StartEncounter(encounter, Vector2.zero)`, so enemies spawn at **world origin (0,0) + offsets**. The offsets in the encounter assets are: Starter (4.5, 1.5), (5.5, −2); Ruined Warden (5, 0); Abyssal Sovereign (5.5, 0); Sunken Sanctum (−2.5, 1.5), (2.5, 1.5), (0, 3).
- **Rooms in a run are logical.** Every room node of a run reuses the one painted room, so GameScene needs **one combat arena centred on the origin**, not the six-room test map.
- **No camera bounds.** `PixelPerfectCameraFollow` has no clamping, so a different room size needs no camera change.
- **Tests that pin the current room:**
  - `RoomArtTests` (GameScene case) expects tilemaps named `Floor` and `Walls` with `.aseprite` sprites.
  - `FirstEncounterTests` expects `Player`, `PlayerHUDCanvas`, `Main Camera` and **2 SkeletonSentinel roots**.
- **The hub is painted by the same script.** `RoomArtSetup` paints both GameScene and LastHavenHub, and the hub keeps its Haven art. The Haven biome is a later sequence.

## The swap, step by step
1. **Arena layout (art):**
   - Add an `Arena` room to the generator: about a 24×14 floor centred on the origin, castle walls auto-tiled as in the test scene.
   - Composition in the spirit of rooms A and B: pillars and statues along the walls, a carved frame at the centre, torches and braziers.
   - A **guaranteed clear combat zone**: no solid prop within 7 tiles horizontally and 4 tiles vertically of the origin, which covers every spawn offset plus a margin.
   - The player spawn stays where it is today, and a check confirms it lands on floor.
2. **Scene painting (editor script):**
   - Split `DungeonArtSetup` into a reusable `PaintLayout(scene, layout, origin)`.
   - Add a **Paint GameScene Arena** command that removes the old `Room` root from GameScene and paints the arena.
   - Change `RoomArtSetup` so it only paints the hub, so the two scripts never fight over GameScene.
   - Old Castle tiles stay in the project for rollback.
3. **Rendering, made project-wide:**
   - Make `Renderer2D_YSort` the URP default (`m_DefaultRendererIndex = 1`), so both scenes Y-sort.
   - Set `SpriteSortPoint.Pivot` on the **Player, enemy and Elder prefabs**. This is visual only; there are no gameplay fields involved.
   - The hub's existing props are already pivoted at their feet, so their sorting improves. I'll confirm with a hub capture.
4. **Lighting:** GameScene global light goes from 0.45 to **0.6 `#cdc6ec`**, with prop lights at the tested 1.8× boost and about 8–10 lights in the arena. This also addresses the M9.6 "too dark" note.
5. **Tests:**
   - Update the GameScene case of `RoomArtTests` to the new structure (`Ground` and `WallsBack` tilemaps, a composite wall collider, PNG sprites from `Assets/Art/Sprites/Dungeon`).
   - The hub case stays as it is.
   - Add `DungeonArenaTests`:
     - Every spawn offset and the player spawn sit on a floor cell that is free of prop colliders.
     - No tile is missing its sprite.
     - Lights on screen stay within the budget.
6. **Verification:**
   - Full EditMode suite.
   - Play-mode captures of GameScene and LastHavenHub.
   - **Android APK build** for your on-device check. That one sign-off can close both M9.6 and M10.2.

## Not in this swap (later work)
- **Per-room-type visuals during a run** (library, burial, ritual rooms appearing as you progress). This needs a small runtime hook on `OnRoomEntered` to repaint or toggle prefab rooms, which is a gameplay-adjacent change, so it gets its own milestone.
- **Sunken Sanctum and Haven art:** those are future sequences (TASK-003 theming belongs there).

## Risks
| Risk | Mitigation |
|---|---|
| Y-sort as default changes draw order in the hub | Pivot sort points on characters; hub capture before and after |
| A spawn point lands inside a prop collider | `DungeonArenaTests` checks every offset |
| Mobile frame rate with more lights and post-processing | Light cap per arena; on-device check before sign-off |
| Rolling back | Old tiles and `RoomArtSetup` remain; revert the commit and re-run *Paint Rooms* |

Estimated scope: one editor-script change, one generator layout, two test files, and three asset-setting changes (URP default renderer, three prefab sort points). No gameplay scripts change.

## Result (2026-11-29)
- **GameScene:** the old room is removed and replaced by the arena: 24×14 floor, 27 props, 6 prop lights, global light 0.6 `#cdc6ec`.
- **Player and Sentinels:** positions unchanged. The Player is at (0,0); the Sentinels are at (5.5, −2) and (4.5, 1.5), on open floor.
- **Rendering:**
  - `Renderer2D_YSort` is now the URP default renderer.
  - 8 prefabs and 8 hub sprites switched to Pivot sort point (one field each).
- **Hub painting:** `RoomArtSetup` paints only the hub.
- **Tests:** EditMode **70/70**. That's 67 − the retired GameScene `RoomArtTests` case + 4 new `DungeonArenaTests`.
- **Captures:** `screenshots/GameScene_Full.png`, `GameScene_Gameplay.png`, `LastHavenHub_Full.png`, `LastHavenHub_Gameplay.png` (play mode, real lights).
- **APK:** rebuilt for the device check.
