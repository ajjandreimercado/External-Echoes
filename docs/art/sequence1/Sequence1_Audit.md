# Eternal Echoes — Sequence 1: Technical Audit & Visual Baseline

Date: 2026-11-29 · Inspection only. Nothing in `Assets/`, `ProjectSettings/` or `Packages/` was changed.

Evidence in this folder:
- `contact_sheet.png` — every sprite frame in the project, decoded straight from the `.aseprite` sources (4× scale).
- `room_unlit_view.png` — a rebuilt 320×180 camera view of the GameScene room made from the real tiles and props, placed exactly as `RoomArtSetup.cs` places them. It has **no 2D lighting**: it is a stand-in, because no gameplay screenshot came with the request.

> **Baseline caveat:** the brief mentions a gameplay screenshot, but none was attached. Section 4 is based on the sprites, the rebuilt room view and the concept sheet (`genOS/brain/references/concept-key-art.webp`). Send the screenshot and I will check section 4 against it before Sequence 2.

---

## 1. Technical audit of the existing project

### Engine and rendering
| Item | Current state |
|---|---|
| Unity | 6000.5.4f1 (`ProjectSettings/ProjectVersion.txt`) |
| Pipeline | URP 17.5.0, 2D Renderer (`Assets/Settings/UniversalRP.asset`, `Renderer2D.asset`). HDR on, MSAA 1, render scale 1 |
| Colour space | Linear |
| Post-processing | Global Volume `HD2D Volume` → `HD2DVolumeProfile.asset`: Bloom (threshold 0.85, intensity 0.7, half-res) and Vignette (0.32, violet) |
| Materials | `Assets/Art/Materials/` is empty. Every sprite uses the default Sprite-Lit material. No normal maps or secondary textures |
| Transparency sort | Renderer2D sort mode **Default** (axis set to Y, but that axis is only used in Custom Axis mode). **There is no Y-sorting today** |
| Sorting layers | Only `Default`. Floor −20, walls −10, wall props −5/−6, characters, crates and pickups all 0 |
| Layers / tags | Unity built-ins only. No custom physics layers |

### Scenes (build order)
1. `GameScene.unity` — one static 26×16 tile room (Grid, Floor and Walls Tilemaps with a `TilemapCollider2D` on Walls), 4 torches with point lights, 2 banners, 3 crates, Global Light 2D (0.45, cool violet), HD2D Volume, `MobilePerformance`, EventSystem, plus instances of `Player`, `PlayerHUDCanvas` and `SkeletonSentinel`.
2. `LastHavenHub.unity` — one 28×16 room, 4 lanterns with lights, 2 crates, Elder Veylan, Expedition Portal, `StorySystems`, Global Light 0.55, plus the Player and HUD instances.
- `SampleScene.unity` — Unity template, not in the build.

All room art is painted by the editor script `Eternal Echoes/Setup/Paint Rooms` (`Assets/Editor/RoomArtSetup.cs`). "Rooms" in a run are logical: `DungeonRoomManager` moves through `RoomNode`s on the same painted room.

### Camera
- Orthographic size 5.625, Pixel Perfect Camera with 16 assets PPU and a 320×180 reference resolution, grid snapping on, no crop. That shows 20×11.25 tiles.
- Follow script: `PixelPerfectCameraFollow`.

### Player (`Assets/Prefabs/Player/Player.prefab`)
- Rigidbody2D (Dynamic, gravity 0, interpolated, rotation frozen). Foot BoxCollider2D 0.75×0.5 at y −0.25, plus a 0.625×0.875 body collider.
- Scripts: `PlayerMovement`, `PlayerAnimator`, `HealthComponent`, `StaminaComponent` (this is the "energy" system), `DamageFlashFeedback`, `PlayerCombat` (attack and skill through `CombatAbilitySO`), `PlayerDodge` (i-frames, `DodgeConfigSO`), `TransformSetRegistrar`, `KnockbackReceiver`.
- Animator: `Assets/Art/Animations/Player/PlayerAnimatorController.controller`, with blend trees on `MoveX`/`MoveY`. Clips come from the Aseprite tags through `AsepriteAnimation`. Left-facing is the side clip with `flipX`.

### Input and HUD (`Assets/Prefabs/UI/PlayerHUDCanvas.prefab`)
- Canvas: Screen Space Overlay, Scale With Screen Size, 1280×720, match 0.5. `SafeAreaFitter` applied.
- Virtual joystick: Input System `OnScreenStick` (movement range 45) bound to `<Gamepad>/leftStick`.
- Buttons: `OnScreenButton` for Attack (`buttonSouth`), Dodge (`buttonWest`), Skill (`buttonNorth`) and Pause (`start`). `PausePanel`.
- HUD: Portrait, HealthBar and StaminaBar (`ResourceBarUI`, Fill images).
- Gameplay reads `InputReader` / `GameInputActions` only, never devices (DEC-002).

### Physics 2D
Gravity is −9.81, but every body uses gravity scale 0. The layer collision matrix is all-on (everything collides with everything). Queries hit triggers.

### Sprite import
- `.aseprite` files import directly through the Unity Aseprite Importer 5.0.3, using defaults from `Assets/Editor/AsepriteImportDefaults.cs`: point filter, no compression, 16 PPU, and a custom canvas pivot for characters (feet + a quarter canvas).
- PNGs use `PixelArtPostprocessor`.
- Guarded by `ArtPipelineTests`.

### Systems already working
These are recorded as done in `genOS/brain/50_ROADMAP.md`, M1–M8 plus M9.1–M9.5:

8-direction movement · melee attack · dodge with i-frames · health, stamina and skills · damage flash and knockback · five enemy archetypes and two bosses with AI · pooled encounters · procedural room sequence · run upgrades · expedition death/reset · story flags, dialogue engine, memories, quests and endings · hub with NPC · offline save and permanent upgrades · safe-area touch UI and pause · pooled audio · mobile performance tuning · Android APK build · final Aseprite art wired in.

The brain records EditMode at 67/67. That count includes parameterised cases; I counted 63 `[Test]` attributes. **I did not run the tests in this session.**

### Known gaps already logged (brain backlog)
- TASK-002: enemy Death clips never play, because pooled enemies are deactivated immediately.
- TASK-003: GameScene always paints Castle tiles; Sanctum tiles exist but are not used.
- TASK-004: dialogue and upgrade-choice panels have frame art but no on-screen view.
- M9.6: on-device art sign-off is still open. The last report said scenes read very dark.

---

## 2. Existing asset inventory

All art sources are 8-bit indexed `.aseprite` files on the 33-colour master palette. Each has one layer.

| Category | Asset | Canvas | Frames / tags | Notes |
|---|---|---|---|---|
| **Player** | `Characters/Hero` | 32×32 | 45 frames: Idle, Walk, Attack, Dodge, Hurt × Down/Side/Up, plus Dead | Ink 16×27. One layer `body`, no rig. **No Run and no Skill-cast animation** |
| **NPC** | `Characters/ElderVeylan` | 32×32 | Idle (2) | Only NPC. No talk or gesture animation |
| Test fixture | `Characters/_PipelineFixture` | 32×32 | Idle (2) | Used by tests. Keep |
| **Enemies** | SkeletonSentinel, ShadowStalker, VoidAcolyte | 32×32 | 12 each: Idle 2, Move 4, Attack 3, Death 3 | Side-facing only. Stalker ink 20×18, very dark |
| **Bosses** | RuinedWarden, AbyssalSovereign | 48×48 | 12 each, same tags | Ink only 23×31 and 23×32, **barely taller than the hero (27px)** |
| **Environment tiles** | CastleTiles, SanctumTiles, HavenTiles | 16×16 | Floor ×4, WallFace ×2, WallCap ×1 each | 7 tiles per set. No edges, corners, side walls, doors or decals |
| **Props** | Torch (3-frame flicker), Lantern, Banner, Crate | 16×16 | — | |
| **Hub** | ExpeditionPortal | 32×32 | Idle (4) | Flat round swirl, no frame or base |
| **Items** | MemoryOrb | 16×16 | Idle (4) | |
| **Effects** | EnemyProjectile | 16×16 | Idle (2) | Only effect in the game |
| **UI** | ButtonAttack 28², ButtonDodge 22², ButtonSkill 22², ButtonPause 16², JoystickBase 40², JoystickKnob 18², HudBarFrame 66×8, HudHealthFill / HudStaminaFill 64×6, HudPortrait 24², DialogueBox 80×24, UpgradeCard 32×44 | — | | DialogueBox and UpgradeCard are not used in game yet (TASK-004) |
| Stray | `Sprites/test_pixel_sprite.png`, `UI/UIWhiteSquare.png` | | | test sprite looks unused (not checked for references); white square is a UI helper |
| Palette | `Source/EternalEchoes_Palette.aseprite` | 16×16 | 33 entries | Approved 2026-11-28 |

### Missing
- **Environment:** floor edge and transition tiles, wall side and corner pieces, wall front/bottom edge, 3-tile-tall back wall, doorway/arch, stairs, pillars, broken pillars, rubble, cracks and moss decals, carpet/runner, altar, statue, chains, bookshelf/cabinet, barrels, chests (treasure rooms), bones, candles, candelabra, cobwebs, gate/portcullis, wall windows, darkness falloff edge.
- **Architecture:** room exits and doors, the entrance the player arrives through, pillar bases and capitals, arches, a raised dais for boss rooms, wall alcoves for torches, ceiling-edge shadow strip.
- **Characters:** Hero Run, Hero Skill-cast, Hero Attack combo 2/3 (if combat adds one), enemy Hurt, enemy up/down facings (optional), Elder talk, more hub NPCs (the concept shows several villagers).
- **Effects:** ground shadow (required by the Art invariants but never drawn), sword slash arc, hit spark, dodge dust/afterimage, skill VFX, enemy telegraph, death dissolve (exists in enemy Death tags, but TASK-002 hides it), heal/pickup sparkle, portal particles, damage numbers.

### Improve rather than replace
| Asset | Keep | Improve |
|---|---|---|
| Hero | Silhouette, red scarf, hair, palette, all 16 tags and their names | Clearer face on the down view, stronger scarf motion on walk, add Run and Skill tags |
| Enemies (32px) | Designs, tags, frame counts | ShadowStalker: lighter rim and glowing eyes so it reads on dark floors. Add a Hurt tag |
| Bosses | Designs and tags | Redraw larger inside the existing 48×48 canvas (use ~44px of height), so the canvas, pivot and colliders stay valid |
| Castle/Sanctum/Haven tiles | Colour identity of each set | Rebuild floors as larger irregular flagstones with low-contrast mortar. Extend each set with new tags. Do not overwrite the current 7 tiles |
| Torch, Lantern, Banner, Crate | All | Small cleanup only |
| ExpeditionPortal | Swirl animation | Put it inside an upright stone arch frame (new canvas, see risks) |
| HUD buttons, bars, joystick | All, plus touch sizes | Later pass: icon detail, pressed states |

---

## 3. Gameplay preservation checklist

Run this after every Sequence-2+ change. Items marked * are covered by an existing EditMode test.

- [ ] *EditMode suite passes (baseline recorded as 67/67)
- [ ] *Player moves 8 directions. Animator picks Down/Side/Up, with left as flipX (`PlayerMovementTests`, `PlayerAnimationTests`)
- [ ] *Attack, Dodge and Skill buttons fire through `OnScreenButton` → `InputReader` (`PlayerCombatTests`, `PlayerDodgeTests`)
- [ ] *Dodge grants i-frames. Stamina drains and regenerates (`PlayerDodgeTests`, `CombatHealthTests`)
- [ ] *Health and Stamina bars track their components (`PlayerHUDTests`)
- [ ] *Touch target sizes and safe area are unchanged (`MobileUITests`)
- [ ] *Import settings stay at 16 PPU, point filter, uncompressed, feet pivot (`ArtPipelineTests`)
- [ ] *Every enemy prefab references a final sheet. No placeholder references (`EnemyArtTests`, `PlaceholderFreeTests`)
- [ ] *Room sequence, encounters, boss and expedition reset all work (`Dungeon*`, `MiniBoss`, `ExpeditionLifecycle` tests)
- [ ] *Hub: Elder dialogue, portal starts a run, memory pickups, save/load (`LastHavenHubTests`, `PersistenceIntegrationTests`)
- [ ] Wall colliders still block at the same cells, with no new gaps or snags (manual: walk every wall)
- [ ] Player and enemies cannot walk into new props or pillars that look solid (manual)
- [ ] Draw order is correct: the hero goes behind pillars and props when north of them and in front when south (manual, once Y-sort exists)
- [ ] Camera framing: the hero stays centred and nothing important is hidden behind the HUD at 16:9 and 20:9 (manual, on device)
- [ ] Frame rate holds the `MobilePerformanceConfigurator` target on device, with lights and post-processing on (manual, APK)
- [ ] APK builds with `AndroidBuildPipeline` and installs (manual)

---

## 4. Visual quality assessment

Based on `room_unlit_view.png`, the contact sheet and the concept sheet.

| Area | Verdict | Detail |
|---|---|---|
| **Environment repetition** | Weak | 3 floor tiles fill about 95% of the room, plus a rare 4th (5%). All share the same 8px brick bond, so the floor reads as one wallpaper. No decals, rubble or wear |
| **Floor** | Weak | The pattern reads as a *wall* (stacked brick, dark mortar every 8px), not floor flagstones. Contrast is high, which creates visual noise that competes with the characters. Neutral grey (palette 30–32) clashes with the violet/blue mood of the concept |
| **Walls** | Weak | The back wall is only 2 tiles (32px) tall, barely taller than the hero (27px), so the room feels like a low fence. Sides and bottom use the flat `WallCap` tile with no front face, corners or depth |
| **Architecture** | Missing | No doors, pillars, arches, alcoves or level changes. The concept shows bookshelves, altars, carpets, pillars and torch alcoves |
| **Lighting** | Partial | The setup is right: cool global light, warm point lights, bloom and vignette. But ambient 0.45 crushes the darker sprites. Torches sit only on the top wall, so the room centre is flat. Lights do not pick out props or floor detail |
| **Character design** | Good base | The hero is on-model with the concept (dark hair, red scarf, blue tunic, chibi proportions) and the outline is clean. The face reads small. Run and skill poses are missing |
| **NPC design** | Good but thin | Elder Veylan is readable, but there is only one NPC with a 2-frame idle. The hub feels empty next to the concept |
| **Enemies / bosses** | Mixed | Skeleton and Acolyte read well. Shadow Stalker disappears on dark floors. Bosses lack scale, so they do not feel like bosses |
| **Portal** | Weak | A flat purple disc with no frame, base or upright form. In the 3/4 view it reads as a floor decal, not a gateway |
| **UI** | Functional | Consistent palette and gold frames, close to the concept. Missing compared with the concept: numeric HP, currency, level, quest tracker, minimap (these are feature gaps, not just art) |
| **Visual depth** | Weak | No ground shadows (required by the Art invariants), no Y-sorting, no foreground layer, no wall shading. Everything sits on one plane |
| **Mobile readability** | Mixed | The hero reads clearly. Floor contrast is too high and enemy contrast too low. Torch glow is the brightest thing on screen and pulls the eye to the wall instead of the action |

**Preserve:** the master palette and its ramps, the 16 PPU pixel-perfect setup, character canvases and pivots, hero and enemy designs and tags, the 1px `#120c1c` outline on characters, the top-left key light, the cool-ambient/warm-light scheme, bloom and vignette, HUD layout and touch sizes.

**Improve:** floor tiles (biggest win), wall height and side/corner pieces, architectural props, ground shadows, Y-sorting, Shadow Stalker contrast, boss scale, portal form, ambient light level, and light placement through the room.

---

## 5. Proposed pixel-art specification

This keeps every invariant in `genOS/brain/systems/Art.md`. Rows marked **NEW** are proposals that need your approval.

| Spec | Value |
|---|---|
| Global scale | 1 art pixel = 1 screen pixel at 320×180, integer-scaled by the Pixel Perfect Camera. No sub-pixel or rotated sprites |
| Pixels Per Unit | **16** (unchanged) |
| Characters / NPCs / regular enemies | 32×32 canvas (unchanged). Target ink about 16 wide × 24–27 tall, roughly 2 heads tall. Head about 11–12px |
| Bosses | 48×48 canvas (unchanged). **NEW:** draw to fill about 40–44px tall so bosses are 1.5× the hero |
| Projectiles / small VFX | 16×16. **NEW:** slash and skill VFX 32×32 |
| Tiles | 16×16 (unchanged). **NEW:** design floors as 2×2 (32×32) flagstone clusters split into 4 tiles, for larger, less grid-like shapes |
| Wall height | **NEW:** back wall face 3 tiles (48px) plus a 1-tile cap. Side walls 1 tile wide with an inner-edge shade. Bottom wall gets a short front lip so the player can see over it |
| Props | 16×16, 16×32 (torch alcove, banner, bookshelf), 32×32 (altar), 16×48 (pillar). Pivot at the base footprint |
| Outline | Characters, enemies, NPCs, interactables, pickups: 1px `#120c1c` (unchanged). **NEW:** tiles have no outline (shapes come from value only). Large props use a coloured outline (selout): darkest shade of their own ramp, with `#120c1c` only on the ground-contact edge |
| Shading | 3–4 tones per material (shadow, base, light, highlight), hue-shifted: shadows toward violet/blue, highlights toward warm gold. No soft gradients, no anti-aliasing on characters, dithering only on large surfaces |
| Value hierarchy | **NEW:** floor stays in the low-mid value band (palette 2–4 / 11–13); walls one step lighter at the top edge; characters keep full contrast and the brightest highlights; reserve palette 19–20 and 9–10 for lights, magic and pickups |
| Light direction | Key light from the top-left, shadow side bottom-right (unchanged). Ground shadow is a separate ellipse sprite: 12×4 for 32px characters, 20×6 for bosses, palette 1 at about 50% alpha |
| Animation timing | ms per frame, held contact poses (as now). Idle 2–4f, walk 4–6f, run 6f, attack 3–4f plus a VFX sprite |
| Sheet standard | Import `.aseprite` directly (no PNG export for Unity). One file per asset. Tags are the clip contract. Spritesheet plus JSON export only for review or external tools |

### Naming conventions (existing pattern, extended)
- Files: PascalCase, one per asset, in a category folder: `Characters/Hero.aseprite`, `Environment/CastleTiles.aseprite`, `Effects/GroundShadow.aseprite`.
- Tags: `Action` or `Action_Direction` (`Walk_Side`, `Run_Down`). Tile tags: `Floor`, `WallFace`, `WallCap`. **NEW** tags in the same files: `FloorAlt`, `FloorDecal`, `WallSide`, `WallCorner`, `WallLip`, `Doorway`.
- Area props: `<Area><Prop>` when area-specific (`CastlePillar`), plain `<Prop>` when shared (`Barrel`).
- Never rename an existing file or tag: clips, controllers and tests depend on them.

---

## 6. Proposed global palette

**Keep indices 0–32 exactly as approved.** Existing indexed sprites store indices, so any change there recolours shipped art. Add new colours at 33+ only.

Current master (approved 2026-11-28):

| Ramp | Indices | Colours |
|---|---|---|
| Transparent | 0 | — |
| Ink / night violet | 1–5 | `#120c1c #1f1630 #2e2246 #43325e #5c4a7d` |
| Arcane violet | 6–10 | `#4a2a7a #6e3fae #9a5fd6 #c48ef0 #ecd2ff` |
| Steel / night blue | 11–15 | `#1d2a44 #2f4466 #4b6a8f #7798b8 #b4cde0` |
| Torch / gold | 16–20 | `#5a2e1a #9a5223 #d88a2c #f2c14e #fff0a8` |
| Skin / leather | 21–24 | `#6b3f3a #a8675a #e0a585 #f4d3b5` |
| Bone | 25 | `#e8e4d8` |
| Blood / banner red | 26–29 | `#3e0f1e #7a1a2a #b82e36 #e45a4a` |
| Neutral stone grey | 30–32 | `#3a3d4a #5d6170 #8d90a0` |

**Proposed additions (8 colours → 41 total), each for one job:**

| Idx | Colour | Purpose |
|---|---|---|
| 33–35 | `#232233` `#34344a` `#4a4a63` | **Slate stone ramp**: violet-tinted dungeon floor, replacing flat grey 30–32 on floors (grey stays for metal and rubble) |
| 36–37 | `#1f3a3a` `#3f6b5c` | **Moss / verdigris**: Sunken Sanctum identity, wall moss, aged bronze |
| 38–40 | `#2a8fb0` `#5fd3e8` `#c8f6ff` | **Spectral cyan**: player-side magic (skill VFX, memory glow, skill button), matching the concept's blue skill effects |

Readability rule this enables: **player side = cyan and gold, enemy side = violet and red.** Combat stays readable at a glance on a phone.

### Secondary (area) sub-palettes, drawn from the master
- **Castle (Area 1):** slate 33–35 · ink 1–4 · torch 16–20 · banner red 27–29 · grey 30–32
- **Sunken Sanctum (Area 2):** steel blue 11–14 · moss 36–37 · violet 6–8 · cyan 38–39 (sparingly)
- **The Last Haven (hub):** wood 16–17, 21–22 · lantern gold 18–20 · slate 33–35 · arcane violet 7–9 (portal and tree)
- **Bosses / void:** ink 1–3 · arcane violet 6–10 · red eye 29

---

## 7. Proposed dungeon asset production list

Priority order, biggest visual gain per hour first. P1 alone should change how the game looks the most.

**P1 — Castle room overhaul**
1. CastleTiles: new `FloorAlt` set (8 flagstone tiles from 2×2 clusters, slate ramp) + `FloorDecal` (cracks, chips, moss, bones, debris: 6–8 transparent overlay tiles)
2. CastleTiles: `WallFace` rows 1–3 (48px tall wall with a torch alcove variant), `WallCap` top, `WallSide` L/R, `WallCorner` ×4, `WallLip` (bottom edge)
3. `Doorway` (top-wall arch, 3 tiles wide) + sealed variant, for room transitions
4. `Effects/GroundShadow` (12×4 and 20×6)
5. Pillars: `CastlePillar` 16×48 whole + broken. Rubble pile 16×16 ×2

**P2 — Dressing and readability**
6. Props: Barrel, Chest (closed/open, treasure rooms), Candelabra (lit, 2-frame), Bookshelf 16×32, Carpet runner (tileable 3-tile set), Cobweb corner, Chains
7. ShadowStalker contrast pass (rim plus eye glow) and enemy `Hurt` tags
8. Hero `Run_*` (×3 directions) + `Skill_*` cast (×3) + `Effects/SlashArc` 32×32

**P3 — Boss rooms and other areas**
9. Boss dais and altar 32×32, larger-drawn RuinedWarden and AbyssalSovereign (same 48×48 canvas)
10. SanctumTiles extension (same tag set as Castle, plus water edge and moss)
11. HavenTiles extension: cobble, wood, door, windows. More hub NPCs (2–3 villagers, 32×32 Idle)
12. Portal in a stone arch, hit spark, dodge dust, skill VFX, pickup sparkle

---

## 8. Recommended Unity integration strategy

1. **Additive only.** New colours go at palette index 33+. New tiles, props and animations go in as **new tags or new files**. Existing tags, files and frame indices stay as they are, so current clips, controllers and tests keep working.
2. **Keep the editor-script pipeline.** Room art comes from `RoomArtSetup.cs` (a menu command). Extend it: read the new tags, paint a third wall row, side walls and corners, then a decal Tilemap (sorting order between floor and walls) with seeded random placement. This stays deterministic and re-runnable. Consider `RuleTile` (from `com.unity.2d.tilemap.extras`, already installed) for wall edges.
3. **Sorting first, before tall props.** Add sorting layers `Floor`, `FloorDecal`, `Shadows`, `Walls`, `Entities`, `Foreground`, `VFX`. Set the Renderer2D transparency sort to **Custom Axis (0, 1, 0)**. Put pillars, props and characters on `Entities` with bottom pivots so Y-sorting works. One change, then the full checklist.
4. **Ground shadows** as a child `SpriteRenderer` on the Player and enemy prefabs, added by the existing setup scripts (`PlayerAnimationSetup`, `EnemyPrefabSetup`), on the `Shadows` layer.
5. **Wall colliders:** set wall `Tile.colliderType = Grid` (the current tiles default to Sprite shape) and add a `CompositeCollider2D`, so new wall art with transparent edges does not change collision.
6. **Lighting pass after the art lands:** raise ambient (about 0.6–0.7 dungeon, to settle on device), put torches in wall alcoves *and* a few floor braziers in the room centre, and give the ShadowStalker eyes a tiny light or a bright eye colour.
7. **Per-asset loop:** draw in Aseprite (live) → `look`/`validate` → send you the image → wire through the setup script → EditMode tests → editor capture → batch the APK check per priority group.
8. **Brain bookkeeping on approval:** record this as a new milestone (suggested **M10 — Visual Overhaul**) in `50_ROADMAP.md`, and the palette additions as a decision, since both widen approved scope (genOS rules). Close or fold the open M9.6 device sign-off first so the two don't overlap.

---

## 9. Compatibility risks

| Risk | Where | Mitigation |
|---|---|---|
| Changing palette indices 0–32 recolours every shipped sprite | All indexed `.aseprite` | Append-only palette |
| Renaming or removing tags breaks clips and controllers | `AsepriteAnimation`, `PlayerAnimationSetup`, `EnemyArt`, tests | Never rename. Add new tags |
| `RoomArtSetup` hard-codes **4** floor frames (index 3 as the rare tile) and exactly **2** wall-face rows | `RoomArtSetup.cs` lines ~103–105 | Adding frames to the existing `Floor`/`WallFace` tags changes the output. Use new tags plus a script update |
| Wall collision follows the tile *sprite* shape | `TilemapCollider2D` on Walls | Collider type Grid + composite before new wall art |
| Taller back wall (3 rows) shrinks the walkable area, moving spawn and room bounds | Spawn offsets in `EncounterConfigSO` assets (applied by `RoomEncounterController`), room size 26×16 | Grow the room by 1 row or re-check every spawn offset. Run the Dungeon tests |
| Turning on Y-sorting changes the draw order of everything at sorting order 0 | All prefabs and scenes | Do it as its own step and walk the checklist |
| Changing a character canvas size breaks the feet pivot, collider alignment and `ArtPipelineTests` | Importer defaults, prefabs | Keep 32×32 and 48×48. Grow ink, not canvas |
| Portal in an arch needs a taller canvas (32×48) | `LastHavenHubSetup.ApplyArt`, portal trigger | New file `ExpeditionPortalArch`, keep the trigger size, re-run the hub setup |
| Many point lights and bloom cost frame rate on low-end Android | URP 2D lights | Cap lights per screen (about 6–8), keep bloom half-res, measure on device |
| Re-running setup scripts rebuilds the HUD and rooms | `PlayerHUDSetup` → `MobileUIPolishSetup`; `LastHavenHubSetup` → `RoomArtSetup` | Follow the documented re-run order in `Art.md` |
| Opening the project in the old 6000.3 editor rewrites `packages-lock.json` | Known issue | Use 6000.5.4f1 only |
| Uncommitted deletions of `Assets/Resources/PerformanceTestRun*.json` | Git working tree | Your call (gitignore suggested earlier). Left untouched |

---

## Aseprite MCP — verified capabilities

**Primary: Aseprite AI Artist (`plugin:aseprite`)**
`preflight` returned *ready* in **live** mode: Aseprite 1.3.18.6-dev, extension 0.8.4, features `draw_batch, recolor, validate, tileset, reference, filmstrip`. `Banner.aseprite` was open, and I left it untouched.

| Need | Tool / op (confirmed in tool schemas) |
|---|---|
| Create sprites | `sprite_manage` op `new` (rgb / indexed / grayscale, size), `open`, `resize_canvas` (anchored), `set_properties`, slices (9-patch centre, pivot) |
| Edit sprites | `draw` batched ops: pixels, line, polyline, rect, ellipse, fill, replace, dither, banded gradient, clear, blit, text, **grid** (ASCII art), image (1× PNG). Palette-locked by default. Plus `recolor`, `transform`, `select`, `cel` (schemas not loaded, names and the `recolor` feature confirmed) |
| Layers | `layer`: list, create, rename, delete, reorder, set (visibility/opacity/blend/lock), group, ungroup, merge, duplicate (also into another open sprite), activate. Batchable |
| Animation frames | `frame`: list, add (count), duplicate (linked cels), delete, set_duration (per-frame ms), activate, reorder. `tag`: list, create, update, delete (direction, repeats) |
| Sprite sheets | `export` op `spritesheet`: horizontal / vertical / rows / columns / packed, `byTag`, JSON atlas, padding, trim, integer scale. Op `frames` writes numbered PNGs |
| Palettes | `palette`: get (with usage), set, preset (about 2000 built-in), load (.gpl/.hex/.pal/.png), ramp (hue-shifted), analyze, extract |
| Export PNG | `export` op `png` (frame, layers, scale) |
| Save native | `sprite_manage` `save` / `save_as`. `export` op `aseprite` (copy) |
| Tilesets | `tileset`: create_layer, stamp, **pack** (mockup → deduplicated tileset), get, export to Tiled / Godot / JSON. **No Unity-native export.** Unity reads `.aseprite` directly instead |
| QA | `sprite_info`, `look` (preview / ascii / filmstrip), `read_pixels`, `validate`, `reference` (import reference art) |

**Do not use:** GIF export (known to hang the live window, per the brain's known issues).

**Secondary: pixel-plugin (`pixel-mcp`):** tools listed (create_canvas, draw_*, layers, frames, tags, palette, export_spritesheet, save_as, …) but **not tested in this session**. Its Windows fix lives in the plugin cache and reverts on update (known issue).

**Not for final art:** SpriteCook, Autosprite and the other image generators are connected, but DEC-004 rules out AI image generators for final assets.

---

## Not verified in this session
- No gameplay screenshot was supplied. The room view is rebuilt from the real tiles without lighting.
- EditMode tests not run. Scenes not played. No device check.
- pixel-plugin MCP not exercised.

**Awaiting your approval before Sequence 2.** Open questions: (1) approve the 8 palette additions? (2) approve the 3-tile wall height and Y-sorting change? (3) close M9.6 first, or fold it into the new overhaul milestone?
