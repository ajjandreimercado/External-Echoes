# Sequence 5, Region 03: The Weeping Forest

Status: built and validated in a separate biome scene, waiting for your approval before Region 04 (Sunken Cathedral).
Scene: `Assets/Scenes/Biomes/Weeping_Forest.unity`. It is not in Build Settings, and GameScene, the hub and the other biome scenes are unchanged.

![Full map](screenshots/Forest_Full.png)

## Direction

The style guide defines no forest, so I set this palette from your purple glowing-forest reference, using only master-palette colours:

| Element | Colours |
|---|---|
| Floor | Dark moss 45–47 under violet leaf litter |
| Trees | Ink-dark wood 58–60 and 1, crowns in slate-violet 2–5 lit to violet 7–8 with a lavender moon rim |
| Curse glow | Violet 9–10, the enemy-side colour |
| Travellers' contrast | Warm lanterns |
| Bog water | Midnight blue 11–13, no teal (reserved for the Sunken Sanctum) |

## What the region contains

| Area | Content |
|---|---|
| Stone circle (spawn and encounters) | Eight standing stones with violet runes, three still lit, around an open clearing scattered with glowing flowers |
| Weeping shrine glade (north) | A hooded maiden statue weeping violet tears, flanked by giant weeping willows and glowcaps, with a violet wisp |
| Hollow-tree grove (west) | A huge hollow tree glowing from inside, a fallen giant trunk, thorn thickets, stumps, a dead traveller, a lantern |
| Bog and bridge (east) | Bog water crossed by a plank bridge with rails, reeds on the banks, a drowned standing stone, a wisp, lanterns at both ends |
| South road | A path out of the wood: signpost, broken fence, grave cross, skeleton |
| Forest | Willows, young willows, violet gnarled trees and dead trees, with tree lines hugging the canopy that bounds all four sides |

## Asset library (new for this region)

| Sheet | Contents |
|---|---|
| `Forest_Ground` (256x96, + glow) | 65 tiles:<br>• forest floor (3, as 2x2 metatiles), trodden path (2), bog water (2, solid)<br>• path-to-floor and bog-to-floor 9-slices, each with 4 inner corners<br>• decals: litter, roots, ferns x2, glowing violet flowers x2, reeds<br>• bridge rail, deck and rail tiles<br>• violet canopy edge |
| `Forest_Flora` (320x144, + glow) | Weeping willow, young willow, gnarled tree, hollow tree (light), fallen giant, stump, thorns x2, glowcaps (light), standing stone (light), broken standing stone, weeping shrine (light), lantern post (light) |
| `Forest_Animated` | `Anim_VioletWisp` (the Kingdom wisp recoloured, with a light) |
| `Forest_Particles` | Violet petal, spore |

**Reused, not redrawn:**
- **From Kingdom:** the oak recoloured violet (gnarled tree), dead tree, bushes, rocks, fallen log, cyan glow mushrooms, signpost, broken fence, wisp frames, firefly particles.
- **From the dungeon:** skeletons, tombstone, ground shadows and the fog particle.

Rejected in review and redrawn:
- the first willows, which read as giant mushrooms (a smooth dome with comb-like strands);
- a too-busy floor;
- two bog textures, one with repeating dark shapes and one with diagonal dither stripes.

## Unity integration

- Sprites are in `Assets/Art/Sprites/Forest/`. The layout is `forest_layout.json`: 4 tilemaps and 154 props.
- **Bog:** the inner water cells are on WallsBack with grid colliders, so the water is solid. Its jagged banks are floor-side transition tiles you can walk on.
- **Bridge:** the deck is floor. The north rail is on WallsBack and the south rail is on WallsFront (Foreground), so the south rail draws in front of the player. Both rails collide, which leaves a 2-tile deck.
- **Menus:** `Eternal Echoes/World/Region 03 - Build | Capture | Play-Test`. Ambient light is 0.60, colour #a899db.
- **Atmosphere:** lanterns flicker; standing stones, the shrine, the hollow tree, glowcaps and wisps pulse. Particles are fireflies, falling violet petals and lavender mist (`MiasmaMax` 8). No shadow-casting lights.
- The shared preview loader now follows each sheet's `dir`, so reused Kingdom props render in previews. The Kingdom layout output is unchanged.

## Validation (run on 2026-11-29)

**Play-test with the existing controls** (virtual gamepad on the same Input System actions as the on-screen joystick): 12/12 checks pass, 0 errors. Full results are in [playtest_Weeping_Forest.md](playtest_Weeping_Forest.md).
- Stick movement works, and the plank bridge carries you across the bog (x 9 to 26.6).
- Both rails, the bog shore and the west and south canopy block you.
- The north path reaches the shrine.
- Encounter enemies stand on open floor, and the spawn box is clear.
- Attack and dodge run without errors.
- Sorting: you hide behind the willow and standing stone, and draw in front of both (`playtest/Forest_Sort_*.png`).

**EditMode:** 87/87 pass. `BiomeSceneTests` now covers 3 biomes: 4 checks x 3 scenes = 12 cases.

**Mobile cost** (per 320x180 view, counted in the editor):

| View | Sprites in view | Point lights on screen | Particles (alive / cap) |
|---|---|---|---|
| Stone circle | 28 | 4 of 16 | 47 / 62 |
| Bridge | 28 | 6 of 16 | 48 / 62 |
| Hollow grove | 59 | 4 of 16 | 48 / 62 |

All views use 2 materials and at most 8 textures, with no shadow-casting lights. Environment textures total 5.1 MB in RAM.

## Quality against the dungeon benchmark

- **Matches:**
  - palette v2 only, with the 1px outline and top-left light plus moon rims;
  - props pivot 8px above ground contact, with footprint colliders;
  - glow on a separate unlit layer;
  - the same lighting model.
- **Weaker, worth a look:**
  1. **Readability:** the forest is dense, and crowns fully hide the player. A tree in the first willow test hid them completely, which is the same risk as Region 01 but stronger here. A visual-only crown fade when the player is behind a tree would fix all exterior biomes at once.
  2. The clearing is a large plain moss floor. This keeps encounters clear.
  3. The bog banks run in straight lines.
  4. Mist puffs show as soft grey blobs over the canopy border in the full-map view.

## Not done yet

- ~~Native `.aseprite` sources~~ **Done 2026-11-29:** `ArtSource/Forest/*.aseprite`, built through the Aseprite AI Artist MCP from the layer images in `build/`. Each one reproduces its Unity sheet pixel for pixel (art + glow, every frame), checked with `ArtSource/Dungeon/tools/source_parity.py`.
- On-device check of the biome scenes.

## Regenerate

```
cd ArtSource/Dungeon/tools
python forest.py <out>
python region_split.py <out> forest_manifest.json ../../../docs/art/sequence5/region03/build
python unity_json_seq4.py <out>/forest_manifest.json ../../../Assets/Art/Sprites/Dungeon/dungeon_unity.json Assets/Art/Sprites/Forest
python forest_layout.py <out> ../../../Assets/Art/Sprites/Dungeon ../../../Assets/Art/Sprites/Forest/forest_layout.json [preview.png]
```

Copy `<out>/<Sheet>_art.png` and `<Sheet>_emissive.png` to `Assets/Art/Sprites/Forest/<Sheet>.png` and `<Sheet>_Glow.png`. After that, run Unity menus `Dungeon Art/1 Import`, then `World/Region 03 - Build`, then `Capture`, then `Play-Test`.
