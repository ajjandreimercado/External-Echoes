# Art

## Purpose
Own the visual spec and asset pipeline so every sprite drawn in Aseprite drops into Unity at the right size, pivot and palette, matching the approved concept.

## Status
`active`

## Responsibilities
- Art spec: sizes, pivots, palette, frame layout, naming.
- Aseprite source files (imported directly by the Aseprite Importer; tags become AnimationClips).
- Sprite import settings (`PixelArtPostprocessor` for PNG, `AsepriteImportDefaults` for `.aseprite`).

## Dependencies
- [[ProjectFoundation]] (pixel-perfect camera: 16 PPU, 320×180 reference)
- Consumers: [[Movement]] (player animator), [[Enemies]], [[Dungeon]], [[UI]], [[Story]]

## Runtime References
- Visual target: `genOS/brain/references/concept-key-art.webp`
- Master palette (approved 2026-11-28): `Assets/Art/Source/EternalEchoes_Palette.aseprite` (load it into every new sprite)
- Game sprites: `.aseprite` saved straight into `Assets/Art/Sprites/**` (Characters, Enemies, Environment, Items, Effects, UI); import defaults in `Assets/Editor/AsepriteImportDefaults.cs`, guarded by `ArtPipelineTests`
- Tags become clips through `AsepriteAnimation` (root-bound copies under `Assets/Art/Animations/**`). Wiring: `PlayerAnimationSetup` (hero blend trees), `EnemyArt` (enemies + `EnemyAnimator`), `RoomArtSetup` (tilemaps, props, lights, HD-2D volume `Assets/Settings/HD2DVolumeProfile.asset`), `LastHavenHubSetup.ApplyArt` (Elder, portal, memory orb), `PlayerHUDSetup` (HUD)
- GameScene room = Castle Ruins arena from `Assets/Art/Sprites/Dungeon/dungeon_arena.json`, painted by `DungeonArtSetup` menu "4 Paint GameScene Arena" (origin-centred: encounters spawn at (0,0) + offsets; combat zone kept clear, guarded by `DungeonArenaTests`). `RoomArtSetup` now paints only LastHavenHub
- All prefab/hub SpriteRenderers sort by Pivot (`DungeonArtSetup.ApplyPivotSorting`); prefab setup scripts do not set it, so re-run step 4 after them (DungeonArenaTests fails otherwise)
- Sequence 4 (M10.3): visual-only runtime scripts in `Assets/Scripts/Visual/` (LightFlicker, GlowPulse, PortalVisualController); `DungeonAtmosphere` (menu 5) applies lights/shadows/particles/animation/sorting groups and the ancient portal (`ArtSource/Dungeon/Portal_Ancient.aseprite`); `DungeonPlayTest` (menus 6-7) drives the player with a virtual gamepad and writes `docs/art/sequence4/playtest_*.md`. Re-run order after repainting: menu 4 (arena) or 2 (test scene), then 5
- Particle systems use sprite mode sized in world units: startSize = sprite pixels / 16, one sprite size per system
- Re-run order after a HUD rebuild: `PlayerHUDSetup` then `MobileUIPolishSetup`. After a new hub scene: `LastHavenHubSetup` then `RoomArtSetup`
- Art generators are scratch Python; the `.aseprite` files are the source of truth
- Visual standard (DEC-007): `docs/art/sequence2/Sequence2_StyleGuide.md`; palette v2 `docs/art/sequence2/EternalEchoes_Palette_v2.gpl` (indices 1–32 frozen, 33–62 added)
- Dungeon environment (M10.1): layered sources `ArtSource/Dungeon/*.aseprite` (outside `Assets/` so Unity does not double-import) + regen tools in `ArtSource/Dungeon/tools/`; PNG exports + `dungeon_unity.json` in `Assets/Art/Sprites/Dungeon/`; `Assets/Editor/DungeonArtSetup.cs` slices sheets (ISpriteEditorDataProvider), builds Tiles/clips and the test scene `Assets/Scenes/DungeonArtTest.unity`
- World regions (Sequence 5, M10.4+): one biome at a time. Region sheets live in `Assets/Art/Sprites/<Region>/` (sheet `dir` field in `dungeon_unity.json`), layouts are data (`<region>_layout.json`), and biome scenes in `Assets/Scenes/Biomes/` are GameScene copies painted by `WorldBiomeSetup` via `DungeonArtSetup.PaintLayout` (gameplay untouched, not in Build Settings until approved). Shared layout helpers `ArtSource/Dungeon/tools/layout_common.py` and `region_split.py`; interior regions reuse the dungeon `Map` autotiler. Region 01: `kingdom*.py`, scene `Kingdom_Ruins.unity`. Region 02: `crypt*.py`, scene `Hollow_Crypt.unity` (no teal: reserved for the Sunken Sanctum). Region 03: `forest*.py`, scene `Weeping_Forest.unity` (solid bog on WallsBack; bridge rails on WallsBack/WallsFront). Region 04: `sanctum*.py`, scene `Sunken_Cathedral.unity` (style guide Sanctum palette; `TEAL9` ramp lets the dungeon pillar/arch/ashlar helpers draw in teal). Region 05: `throne*.py`, scene `Shattered_Throne.unity` (Abyssal Throne palette, `VOID9` ramp; solid abyss on WallsBack)
- Character library (M10.9, done 2026-11-30): edits go through the Aseprite AI Artist MCP into preview copies `ArtSource/Characters/<Name>_preview.aseprite`, shown to the human, then saved over `Assets/Art/Sprites/...`. Frame scripts live in `ArtSource/Characters/tools/` (`enemy_frames.py`, per-enemy scripts, `boss_redraw.py`, `corrupted_knight.py`, `cursed_archer.py`, `ancient_guardian.py`, `npc_elder_veylan.py`, `npc_blacksmith.py`, `npc_archivist.py`, `player_fx.py`). Enemy tag layout: Idle 1-2, Move 3-6, Attack 7-9, Death 10-12, Hurt (regular) / Damage (bosses) 13-14. NPC layout: 32×32 (`Idle 1-2`, `Talk 3-6`) + 24×24 gold-framed portraits in `Assets/Art/Sprites/UI/`. Player FX in `Assets/Art/Sprites/Effects/` (`PlayerSlashArc`, `PlayerHitSpark`, `PlayerDodgeTrail`). Faction colours: player effects cyan + gold, enemy effects violet + red (style guide)
- Weapons & Equipment library (M10.10, done 2026-11-30): 10 `16×16` Palette v2 `.aseprite` icons drawn via Aseprite AI Artist MCP (`ArtSource/Items/*_preview.aseprite` → `Assets/Art/Sprites/Items/`): 6 weapons (`Weapon_IronSword`, `Weapon_EchoBlade` 4f `Idle`, `Weapon_Greatsword`, `Weapon_ShadowDaggers`, `Weapon_VoidStaff` 4f `Idle`, `Weapon_SoulScythe` 4f `Idle`) and 4 armor/relic/consumable items (`Armor_KnightHelm`, `Armor_KiteShield`, `Relic_EchoAmulet` 4f `Idle`, `Item_CrimsonFlask`). Guarded by `ArtPipelineTests.ItemsAseprite_ImportAtSpec` (16 PPU, Point, Uncompressed, Center pivot, `Idle` clips)
- UI library (M10.11, done 2026-11-30): 10 Palette v2 `.aseprite` assets drawn via Aseprite AI Artist MCP (`ArtSource/UI/*_preview.aseprite` → `Assets/Art/Sprites/UI/`, existing HUD/touch sprites untouched): 6 `16×16` icons (`Icon_Heart`, `Icon_Stamina`, `Icon_EchoShard`, `Icon_Memory`, `Icon_Quest`, `Icon_Skull`) and 4 chrome/slot assets (`Panel_GothicFrame` 32×32 9-slice, `Slot_Inventory` 24×24, `Slot_InventorySelected` 24×24 4f `Idle`, `Icon_Settings` 16×16). Guarded by `ArtPipelineTests.UILibraryAseprite_ImportAtSpec`
- Sorting layers (additive, Default unchanged): Void, Ground, GroundDecor, Shadows, WallsBack, **Default** (Y-sorted entities), Foreground, FX, Atmosphere. Y-sort lives in `Assets/Settings/Renderer2D_YSort.asset` (URP renderer index 1), the URP **default renderer** since M10.2

## Invariants
- 16 PPU everywhere, point filter, no compression (the pixel-perfect camera depends on it).
- Tiles 16×16. Hero, NPCs and regular enemies 32×32 canvas. Bosses 48×48. Projectiles 16×16.
- Feet sit 2px above the canvas bottom; the pivot is a quarter-canvas above the feet (8px on 32px, 12px on 48px). This matches the old centred placeholders, so foot colliders (0.75×0.5 at y −0.25), spawns and camera framing stay correct.
- One master palette (dark fantasy: purple, blue, violet, muted gold, plus skin and red accent); every sprite stays on it.
- Directional art: down / up / side rows; left = side + `flipX` (already in `PlayerAnimator`).
- Final art is AI-drawn in Aseprite and human-approved per asset (DEC-004): the human sees every sprite as an image before it is wired into the game.
- Style is HD-2D / 2.5D pixel-art JRPG (DEC-005): chibi proportions kept the same on every character, clean deliberate clusters, no anti-aliasing, no smooth gradients, transparent backgrounds.
- One key light from the top-left on every asset; shadow side bottom-right. Outline: 1px near-black purple (`#120c1c`) on every sprite.
- Ground shadows are separate sprites, never baked into character art, so characters sit correctly under 2D lights.
- 2.5D depth comes from presentation (2D lights, ground shadows, layered Tilemaps, bloom/vignette), never from 3D models.
- Entity props pivot 8px above their ground contact (same rule as characters) so Y-sorting compares like with like; footprint-only box colliders; wall tiles use Grid colliders so detailed wall art never changes collision.
- Painted tilemap colliders must run `TilemapCollider2D.ProcessTilemapChanges()` + `CompositeCollider2D.GenerateGeometry()` before the scene is saved, or the saved composite is empty and walls block nothing (guarded by DungeonArenaTests)
- Appending frames after the last tag in Aseprite stretches that tag (Death grew to 10-14): always reset existing tags after adding frames, and keep feet rows fixed so pivots and colliders do not move.
- Back walls are 3 tiles (48px) of face below a wall-top cap; wall tops/corners come from the 47-tile `WT_*` autotile set derived from the floor mask.

## Notes
- Concept is 3/4 top-down with chibi proportions (~2 heads tall), dark outlines, warm torch/gold accents against cool purple.
- Concept boss "The Forgotten King" (reaper) is the look reference for Abyssal Sovereign.

## Future Changes
- URP 2D lights and bloom/vignette post-processing are required by DEC-005; budget them against mobile performance (M9.4 torches, M9.6 full pass).
