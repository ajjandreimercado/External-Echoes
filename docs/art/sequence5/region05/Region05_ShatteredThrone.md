# Sequence 5, Region 05: The Shattered Throne

Status: built and validated in a separate biome scene, waiting for your approval. This completes the five Sequence 5 regions. The character, enemy, boss, weapon and UI libraries come next.
Scene: `Assets/Scenes/Biomes/Shattered_Throne.unity`. It is not in Build Settings, and GameScene, the hub and the other biome scenes are unchanged.

![Full map](screenshots/Throne_Full.png)

## Direction

This region follows the style guide's Abyssal Throne (boss arena) row:

| Role | Style guide |
|---|---|
| Structure | "Ink 1–3, marble 37–38 (contrast)" |
| Accent | "Violet 6–10, blood 29 eyes" |
| Light | "Magic violet / deep indigo", Global Light #43325e at 0.45–0.55 |

From your purple-and-red throne reference I added a crimson runner and banners, plus violet windows. Violet is the enemy-side colour in the style guide.

## What the region contains

| Room | Content |
|---|---|
| Throne hall (spawn and boss encounters) | A crimson runner from the antechamber to the dais. The shattered throne sits on its three-step dais before a marble floor, under a wall torn open onto the void, where violet light pours through and red eyes watch. Violet arched windows, crimson banners, marble pilasters, two colonnades of marble columns (some broken), six violet soul braziers, floating marble shards, fallen armour, a dropped crown |
| Hall of the fallen knights (west) | Sentinel statues, a weapon rack, armour piles, broken marble busts, a torn banner, a candelabra |
| Rift hall (east) | Half the floor has fallen into the abyss (solid void with violet mist and stars). Marble shards drift over it, violet crystals grow at the edge, a second wall rift, rubble, skulls |
| Antechamber (south) | Marble-checkered floor, gargoyles, candelabra, the runner's start |

## Asset library (new for this region)

| Sheet | Contents |
|---|---|
| `Throne_Ground` (256x144, + glow) | 85 tiles:<br>• polished obsidian (2 plain, cracked, glowing rift) and marble checker, all as 2x2 metatiles<br>• abyss (2, solid), with an abyss-to-floor 9-slice and 4 inner corners<br>• crimson runner (left, centre and right edges)<br>• decals: blood, marble shards, glowing rift crack, red eyes (glow), ash<br>• ink ashlar faces with marble cornice and plinth (3 plain, cracked, left and right edges), marble pilaster<br>• violet window (2 wide, glass glows), wall rift onto the void (3 wide, glows) |
| `Throne_Props` (256x64, + glow) | Shattered throne on its dais (violet light, void sparks), marble column, broken marble column, broken marble bust, fallen crown |
| `Throne_Animated` (4 frames, + glow) | `Anim_FloatingShard`: a marble chunk bobbing over violet light (light) |
| `Throne_Particles` | Void spark, red ember |

**Reused, not redrawn:**
- **From the crypt:** `Anim_SoulBrazier` (violet flame, casts shadows, soul motes).
- **From the dungeon:** `WT_*` wall tops and AO, `Banner_Crimson` and `Banner_Torn`, `Statue_Sentinel` and `Statue_Gargoyle`, `Armor_Pile` and `Armor_Shield`, `Weapon_Rack`, `Crystal_Violet` (animated, with sparks), `Anim_Candelabra`, `Pillar_BrokenB`, `Rubble_Mound`, `Skull_Pile`, skeletons, cobwebs, shadows, dust and fog.

The ink ashlar and window arches use the dungeon helpers on a 9-step void ramp (ink, indigo, lavender, marble, violet-white). The columns use the dungeon pillar helper in marble.

Fixed in review:
- an obsidian floor whose bright marble inlay looked like bathroom tile;
- a noisy carpet;
- walls too light and lavender for "ink 1–3";
- hatching in the abyss mist and floor studs that read as graph paper;
- a marble chessboard that was too loud;
- a boss-arena centre that was too dark (two braziers added);
- a sorting shot taken where the next column legitimately covered the player (re-shot at the southernmost column).

## Unity integration

- Sprites are in `Assets/Art/Sprites/Throne/`. The layout is `throne_layout.json`: 6 tilemaps and 51 props, on the dungeon `Map` autotiler.
- Abyss cells are on WallsBack with grid colliders.
- The antechamber corridor is 4 rows long, so the autotiler's 3-row wall faces can't cut into the hall floor.
- Menus: `Eternal Echoes/World/Region 05 - Build | Capture | Play-Test`. Ambient light is the style guide proposal, #43325e, at 0.55.
- Atmosphere:
  - the throne pulses and sends up void sparks;
  - shards pulse;
  - soul braziers flicker, cast footprint shadows and send up soul motes;
  - violet crystals animate with sparks;
  - marble columns get shadow casters;
  - the hall has dust and fog.

## Validation (run on 2026-11-29)

**Play-test with the existing controls** (virtual gamepad on the same Input System actions as the on-screen joystick): 10/10 checks pass, 0 errors. Full results are in [playtest_Shattered_Throne.md](playtest_Shattered_Throne.md).
- Stick movement works.
- The carpet leads to the dais, and the dais blocks the player.
- The torn wall is solid.
- The west corridor reaches the knights' hall.
- The east corridor reaches the rift hall, and the abyss stops the player.
- The carpet leads south to the antechamber.
- Encounter enemies stand on open floor, and the spawn box is clear.
- Attack and dodge run without errors.
- Sorting: the player hides behind a marble column and draws in front of it (`playtest/Throne_Sort_*.png`).

**Layout self-check:** every room is reachable, and 0 walkable cells are cut off.

**EditMode:** 95/95 pass. `BiomeSceneTests` now covers all 5 biomes (20 cases).
- **What changed in the tests:** the "modular, not a flat image" check used to require more than 30 distinct ground tiles. The throne deliberately uses 27, so that check failed. It now asserts what modular actually means: at least 20 distinct tiles, each reused about 10 or more times on average. All 5 biomes pass it.

**Mobile cost** (per 320x180 view, counted in the editor):

| View | Sprites in view | Point lights on screen | Particles (alive / cap) |
|---|---|---|---|
| Hall | 26 | 4 of 17 | 66 / 88 |
| Dais | 35 | 7 of 17 | 64 / 88 |
| Rift hall | 28 | 7 of 17 | 66 / 88 |

The 6 soul braziers cast shadows. Up to 10 textures are in view. Environment textures total 6.1 MB in RAM.

## Quality against the dungeon benchmark

- **Matches:**
  - palette v2 only, within the style guide's Abyssal Throne subset;
  - the 1px outline and top-left light;
  - the 3-row wall and cap rule, with shared wall tops;
  - footprint colliders;
  - glow on a separate unlit layer;
  - flame lights paying for shadows.
- **Weaker, worth a look:**
  1. The throne is 4 tiles wide in a 25-tile hall, so it reads small for a final boss. Drawing it at about 1.5x would need a larger sprite.
  2. Six shadow-casting lights is the most of any region. Check the frame time on a device.
  3. The colonnade columns overlap each other's sprites when the player walks between them. This is correct Y-sorting, but it's busy.
  4. The floating shards bob, but the abyss itself doesn't animate.

## Not done yet

- ~~Native `.aseprite` sources~~ **Done 2026-11-29:** `ArtSource/Throne/*.aseprite`, built through the Aseprite AI Artist MCP from the layer images in `build/`. Each one reproduces its Unity sheet pixel for pixel (art + glow, every frame), checked with `ArtSource/Dungeon/tools/source_parity.py`.
- On-device check of the five biome scenes.
- The rest of Sequence 5: character, enemy, boss, weapon and UI libraries, and the asset-management and final-deliverables pass.

## Regenerate

```
cd ArtSource/Dungeon/tools
python throne.py <out>
python region_split.py <out> throne_manifest.json ../../../docs/art/sequence5/region05/build
python unity_json_seq4.py <out>/throne_manifest.json ../../../Assets/Art/Sprites/Dungeon/dungeon_unity.json Assets/Art/Sprites/Throne
python throne_layout.py <out> ../../../Assets/Art/Sprites/Dungeon ../../../Assets/Art/Sprites/Throne/throne_layout.json [preview.png]
```

Copy `<out>/<Sheet>_art.png` and `<Sheet>_emissive.png` to `Assets/Art/Sprites/Throne/<Sheet>.png` and `<Sheet>_Glow.png`. After that, run Unity menus `Dungeon Art/1 Import`, then `World/Region 05 - Build`, then `Capture`, then `Play-Test`.
