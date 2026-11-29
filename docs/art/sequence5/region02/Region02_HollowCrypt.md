# Sequence 5, Region 02: The Hollow Crypt

Status: built and validated in a separate biome scene, waiting for your approval before Region 03 (Weeping Forest).
Scene: `Assets/Scenes/Biomes/Hollow_Crypt.unity`. It is not in Build Settings, and GameScene, the hub and the Kingdom scene are unchanged.

![Full map](screenshots/Crypt_Full.png)

## Direction

The Sequence 2 style guide describes the crypt reference as "very low ambient, warm candle pools, heavy gothic wall silhouette (arches, ossuary niches, cobwebs), floors full of rubble and broken sarcophagi", and reserves teal for the Sunken Sanctum. So the Hollow Crypt uses:
- **Structure:** charcoal stone 33–37, ink 1–4 and bone 25/61/62.
- **Light:** warm candle 18–20/52, plus violet 6–10 soul-light. Violet is the enemy-side colour in the style guide.
- **Not used:** teal.

To keep it from reading as more of the castle dungeon:
- **Walls** are rough-hewn bedrock with soot under the overhang, instead of dressed ashlar.
- **Signature wall pieces:** loculi burial shelves, a wall built of skulls and femurs (ossuary), and a sealed gate with an iron portcullis.
- **Floors** are long grave slabs with crosses and inscriptions, giving way to catacomb earth full of bones.

## What the region contains

| Room | Content |
|---|---|
| Ossuary hall (spawn and encounters) | Ossuary walls, skull-candle alcoves, four bone pillars, two violet soul braziers, coffins, bone heaps, a glowing floor sigil |
| Effigy chapel (north) | The sealed gate between ossuary walls, a knight's effigy tomb flanked by sarcophagi, gilded reliquaries, soul braziers, weeping angels |
| Burial gallery (west) | Loculi on the outer wall and on both faces of a free-standing central burial wall, shrouded biers in both aisles, skull candles, coffins |
| Collapsed catacomb (east) | Fallen north-east corner (cracked and root-split faces, rubble), broken sarcophagi on surviving paving, a cage, bones, a brazier |
| Entrance (south) | Graves of the last keepers: iron crosses, tombstones, a candle |

## Asset library (new for this region)

| Sheet | Contents |
|---|---|
| `Crypt_Ground` (256x176, + glow) | 101 tiles:<br>• grave slabs (3 plain, 2 engraved, cracked, broken-open grave) and catacomb earth (2, plus bones), all as 2x2 metatiles<br>• slab-to-earth 9-slice with 4 inner corners<br>• decals: bones x2, wax, dried blood, rubble, glowing violet sigil<br>• hewn-rock faces (2 plain, cracked, roots, left and right edges), skull-candle alcove, loculi (2 wide), ossuary (2 wide), sealed gate (3 wide) |
| `Crypt_Props` (256x64, + glow) | Bone pillar, bone heap, shrouded bier, effigy tomb, reliquary (violet light), weeping angel, grave cross, shroud remains (floor decal) |
| `Crypt_Animated` (4 frames, + glow) | `Anim_SoulBrazier` (violet flame, light, casts shadows, rising soul motes) and `Anim_SkullCandles` (warm flicker, light) |
| `Crypt_Particles` | Soul mote, ash |

**Reused from the dungeon library, not redrawn:**
- the whole `WT_*` wall-top autotile set and the `Decal_AO_*` wall-foot shading;
- `Coffin`, `Coffin_Open`, `Sarcophagus`, `Sarcophagus_Broken`, `Skull_Pile`, `Skeleton_Lying`, `Skeleton_Sitting`, `Cage_Skeleton`, `Tombstone0-2`;
- `Urn`, `Pottery_Broken`, `Pillar_BrokenB`, `Rubble_Mound`, `Web_CornerL/R`, `Web_Hanging`, `Roots0/1`, `Anim_Candles`;
- the `Shadow_*` ground shadows, and the `Mote_Dust` and `Fog_Puff0` particles.

Two things were dropped in review: a coffin stack that read as a chest of drawers (the dungeon coffins are reused instead), and a first-pass angel that read as a blob (redrawn).

## Unity integration

- Sprites are in `Assets/Art/Sprites/Crypt/`, appended to `dungeon_unity.json` with `dir`. The layout is `Assets/Art/Sprites/Crypt/crypt_layout.json`: 6 tilemaps (Void, Ground, GroundAO, GroundDecor, WallsBack, WallsFront) and 71 props.
- The layout is built on the dungeon `Map` autotiler: 3-row wall faces, wall tops and wall-foot AO come from the floor mask, then the faces are swapped to crypt rock. The central burial wall is a 4-row hole in the floor mask, so the same autotiler gives it faces and a cap.
- `Eternal Echoes/World/Region 02 - Build Hollow Crypt Scene` copies GameScene, so the player, camera, HUD and encounters come along unchanged, and paints the layout. Ambient light is 0.50, colour #8f88bd.
- Atmosphere rules added for crypt props:
  - soul braziers flicker and cast footprint shadows (5 lights), with rising soul motes;
  - skull candles flicker and reliquaries pulse;
  - bone pillars and angels get footprint shadow casters;
  - the floor sigils pulse;
  - the room keeps the dungeon's dust and fog, with no hanging cages.
- Shared tooling this pass:
  - `layout_common.py` holds the transitions, metatile names, export and preview for every region. `kingdom_layout.py` now uses it, and its output is byte-identical to before.
  - `region_split.py` replaces `kingdom_split.py`. Its Kingdom output is identical.
  - `WorldBiomeSetup` holds one entry per region.
  - `BiomeSceneTests` replaces `KingdomBiomeTests` and runs every check on both biomes.

## Validation (run on 2026-11-29)

**Play-test with the existing controls** (virtual gamepad on the same Input System actions as the on-screen joystick): 12/12 checks pass, 0 errors. Full results are in [playtest_Hollow_Crypt.md](playtest_Hollow_Crypt.md).
- Stick movement works.
- The ossuary wall, the sealed chapel gate and the central burial wall all block the player.
- All four corridors lead into their rooms: gallery, catacomb, chapel and entrance.
- Encounter enemies stand on open floor, and the spawn box has no static colliders.
- Attack and dodge run without errors.
- Sorting: the player hides behind bone pillars and draws in front of them and in front of the burial wall (`playtest/Crypt_Sort_*.png`).

**Layout self-check:** every room is reachable from spawn, and 0 walkable cells are cut off by props.

**EditMode:** 83/83 pass, including 8 biome cases (4 tests x 2 scenes).

**Mobile cost** (per 320x180 view, counted in the editor):

| View | Sprites in view | Point lights on screen | Particles (alive / cap) |
|---|---|---|---|
| Ossuary hall | 42 | 6 of 17 | 53 / 65 |
| Effigy chapel | 26 | 4 of 17 | 55 / 65 |
| Burial gallery | 18 | 3 of 17 | 52 / 65 |

All views use 2 materials and at most 6 textures. Shadow-casting lights: 5 (the soul braziers only), with 7 footprint shadow casters. Environment textures total 4.5 MB in RAM.

## Quality against the dungeon benchmark

- **Matches:**
  - palette v2 only, with the 1px outline and top-left light;
  - the 3-row wall and cap rule, and the shared wall-top autotiles;
  - props pivot 8px above ground contact, with footprint colliders;
  - glow on a separate unlit layer;
  - the same lighting model, with flame lights paying for shadows.
- **Lighting call:** the first build at the style guide's "very low" ambient (0.42) left half of each room unreadable at phone size. I raised it to 0.50, widened the brazier and candle pools, and added 3 lights. It is still the darkest region so far. Please check it on a device.
- **Weaker, worth a look:**
  1. The effigy knight on the tomb is small and low-contrast.
  2. Dust and fog particles fill the whole map rectangle, so a few motes float over the black void between rooms. You only see this in the full-map capture.
  3. The chapel floor is large and fairly empty around the tomb.
  4. As in Region 01, props cannot be mirrored yet.

## Not done yet

- ~~Native `.aseprite` sources~~ **Done 2026-11-29:** `ArtSource/Crypt/*.aseprite`, built through the Aseprite AI Artist MCP from the layer images in `build/`. Each one reproduces its Unity sheet pixel for pixel (art + glow, every frame), checked with `ArtSource/Dungeon/tools/source_parity.py`.
- On-device check of both biome scenes.

## Regenerate

```
cd ArtSource/Dungeon/tools
python crypt.py <out>
python region_split.py <out> crypt_manifest.json ../../../docs/art/sequence5/region02/build
python unity_json_seq4.py <out>/crypt_manifest.json ../../../Assets/Art/Sprites/Dungeon/dungeon_unity.json Assets/Art/Sprites/Crypt
python crypt_layout.py <out> ../../../Assets/Art/Sprites/Dungeon ../../../Assets/Art/Sprites/Crypt/crypt_layout.json [preview.png]
```

Copy `<out>/<Sheet>_art.png` and `<Sheet>_emissive.png` to `Assets/Art/Sprites/Crypt/<Sheet>.png` and `<Sheet>_Glow.png`. After that, run Unity menus `Dungeon Art/1 Import`, then `World/Region 02 - Build`, then `Capture`, then `Play-Test`.
