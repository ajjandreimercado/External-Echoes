# Sequence 5, Region 04: The Sunken Cathedral

Status: built and validated in a separate biome scene, waiting for your approval before Region 05 (Shattered Throne).
Scene: `Assets/Scenes/Biomes/Sunken_Cathedral.unity`. It is not in Build Settings, and GameScene, the hub and the other biome scenes are unchanged.

![Full map](screenshots/Sanctum_Full.png)

## Direction

This is the one region the Sequence 2 style guide assigns teal to. Its Sunken Sanctum row reads:
- **Structure:** "Teal stone 39–44, midnight 11–13".
- **Accent:** "Moss 45–48, spectral cyan 55–57, pale blue 14–15".
- **Light:** "Crystals cyan / teal". Global light #4d716b at 0.5–0.6.

Its water rule reads "dark body, 1px darker rim (39), 2–3 short horizontal ripple dashes, 1 glint (57)". I followed both. The stained glass and the violet incense smoke over the altar come from your gothic-cathedral reference.

## What the region contains

| Room | Content |
|---|---|
| Nave and crossing (spawn and encounters) | Teal-and-gold rose mosaic on the crossing, clustered gothic pillars (two broken), rotten pews (some snapped), a lectern, candelabra |
| Flooded aisles | Solid water channels down both sides with kelp, barnacled rocks and cyan crystals on the banks, crossed by two stone causeways |
| Apse (north) | Rose window between twin lancets and rib pilasters, the sunken altar with its reliquary of light, incense smoke, haloed saints, candelabra |
| Font chapel (west) | Glowing baptismal font, lancet window, cyan crystal, lectern, a drowned pilgrim |
| Organ chapel (east) | The cathedral organ in the wall, the fallen bell sunk through the floor, a fallen chandelier, rubble |
| Narthex (south) | Where the flood came in: rubble, barnacles, kelp, a cyan wisp |

## Asset library (new for this region)

| Sheet | Contents |
|---|---|
| `Sanctum_Ground` (256x160, + glow) | 108 tiles:<br>• teal flagstones (3 plain, mossy, cracked, wet), all as 2x2 metatiles<br>• water (2, solid), with a water-to-flagstone 9-slice and 4 inner corners<br>• a 4x4 rose mosaic<br>• decals: moss, barnacles, stained-glass shards (glow), kelp, puddle<br>• teal ashlar faces with flood tide-mark and algae (3 plain, cracked, left and right edges), rib pilaster<br>• twin lancet window (2 wide, glass glows), organ (2 wide), rose window (3 wide, glows) |
| `Sanctum_Props` (320x96, + glow) | Clustered pillar and broken pillar, pew and broken pew, sunken altar (cyan light, incense), baptismal font (cyan light), haloed saint, fallen bell, fallen chandelier, lectern, kelp, barnacle rock |
| `Sanctum_Particles` | Bubble, teal mote |

**Reused from the dungeon library, not redrawn:**
- the `WT_*` wall tops and `Decal_AO_*` wall-foot shading;
- `Crystal_Cyan`, which the existing atmosphere rule animates as `Anim_CrystalCyan` with sparks;
- `Anim_Candelabra`, `Anim_Wisp` (cyan), `Rubble_Mound`, `Urn`, `Skeleton_Lying`, the cobwebs;
- the ground shadows, and the `Mote_Dust` and `Fog_Puff0` particles.

The pillar, arch and ashlar helpers were reused by running them on a teal ramp: ink, then teal 39–44, then pale blue 14–15.

Fixed in review: checker dither in the water, hatch noise in the mosaic and pillar stains, a fallen bell that read as a loaf of bread (redrawn upright, half sunk), too many wet flagstones, and water that read as dark floor at play scale (ripples and glints strengthened).

## Unity integration

- Sprites are in `Assets/Art/Sprites/Sanctum/`. The layout is `sanctum_layout.json`: 6 tilemaps and 51 props. It uses the dungeon `Map` autotiler with faces swapped to cathedral ashlar.
- Water cells are on WallsBack with grid colliders. The causeways are stone rows left out of the channel.
- Menus: `Eternal Echoes/World/Region 04 - Build | Capture | Play-Test`. Ambient light is the style guide proposal, #4d716b, at 0.60.
- Atmosphere:
  - the altar pulses and lets out violet incense (`IncenseMax` 5);
  - the font pulses, crystals animate with sparks, candelabra flicker;
  - pillars and saints get footprint shadow casters;
  - the room has dust and fog.

## Validation (run on 2026-11-29)

**Play-test with the existing controls** (virtual gamepad on the same Input System actions as the on-screen joystick): 11/11 checks pass, 0 errors. Full results are in [playtest_Sunken_Cathedral.md](playtest_Sunken_Cathedral.md).
- Stick movement works.
- Both causeways cross the water into the chapels.
- The aisle water is solid.
- The nave leads into the apse and the narthex.
- The rose-window wall blocks the player.
- Encounter enemies stand on open floor, and the spawn box is clear.
- Attack and dodge run without errors.
- Sorting: the player hides behind a clustered pillar and draws in front of it (`playtest/Sanctum_Sort_*.png`).

**Layout self-check:** every room is reachable, and 0 walkable cells are cut off.

**EditMode:** 91/91 pass. `BiomeSceneTests` now covers 4 biomes: 4 checks x 4 scenes = 16 cases.

**Mobile cost** (per 320x180 view, counted in the editor):

| View | Sprites in view | Point lights on screen | Particles (alive / cap) |
|---|---|---|---|
| Crossing | 20 | 2 of 12 | 51 / 69 |
| Apse | 21 | 6 of 12 | 51 / 69 |
| Font chapel | 18 | 3 of 12 | 53 / 69 |

At most 2 materials and 6 textures, and no shadow-casting lights. Environment textures total 5.7 MB in RAM.

## Quality against the dungeon benchmark

- **Matches:**
  - palette v2 only, within the style guide's Sanctum subset;
  - the 1px outline and top-left light;
  - the 3-row wall and cap rule, with shared wall tops;
  - footprint colliders;
  - glow on a separate unlit layer (stained glass, mosaic centre, crystals).
- **Weaker, worth a look:**
  1. The crossing is the darkest spot: 2 lights on screen under the teal ambient. Please check it on a device.
  2. Water is still dark at full zoom-out, which is the style guide's "dark body".
  3. The ripples don't animate yet. The style guide says "animate ripples", and that would need animated tiles, which the import pipeline doesn't support today.
  4. The 10 footprint shadow casters do nothing here, because no light casts shadows.
  5. Pews repeat in identical rows.

## Not done yet

- ~~Native `.aseprite` sources~~ **Done 2026-11-29:** `ArtSource/Sanctum/*.aseprite`, built through the Aseprite AI Artist MCP from the layer images in `build/`. Each one reproduces its Unity sheet pixel for pixel (art + glow, every frame), checked with `ArtSource/Dungeon/tools/source_parity.py`.
- On-device check.

## Regenerate

```
cd ArtSource/Dungeon/tools
python sanctum.py <out>
python region_split.py <out> sanctum_manifest.json ../../../docs/art/sequence5/region04/build
python unity_json_seq4.py <out>/sanctum_manifest.json ../../../Assets/Art/Sprites/Dungeon/dungeon_unity.json Assets/Art/Sprites/Sanctum
python sanctum_layout.py <out> ../../../Assets/Art/Sprites/Dungeon ../../../Assets/Art/Sprites/Sanctum/sanctum_layout.json [preview.png]
```

Copy `<out>/<Sheet>_art.png` and `<Sheet>_emissive.png` to `Assets/Art/Sprites/Sanctum/<Sheet>.png` and `<Sheet>_Glow.png`. After that, run Unity menus `Dungeon Art/1 Import`, then `World/Region 04 - Build`, then `Capture`, then `Play-Test`.
