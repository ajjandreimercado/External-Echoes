# Sequence 5, Region 01: The Forgotten Kingdom

Status: built and validated in a separate biome scene, waiting for your approval before Region 02 (Hollow Crypt).
Scene: `Assets/Scenes/Biomes/Kingdom_Ruins.unity`. It is not in Build Settings, and GameScene and the hub are unchanged.

![Full map](screenshots/Kingdom_Full.png)

## What the region contains

| Area | Content |
|---|---|
| Castle exterior | Battlemented castle wall (plain, arrow-slit and ivy faces), two round towers, a gate made from the reused dungeon `Door_Open` tiles, torn banners |
| Ruined royal structures | Royal courtyard with the ruined fountain, the king's statue, a mourner statue, broken pillars, urns and lamp posts |
| Ruined village | Six houses in three states (ruined, collapsed, abandoned), a well, market stalls, a broken cart, barrels, crates and fences |
| Abandoned streets | Main street to the gate, a village plaza (spawn and encounter area) and an east street ending in broken paving |
| Overgrown pathways | A dirt path west to the shrine clearing and a trail south into the forest, with jagged grass transitions |
| Ancient shrines | Wayside shrine with candlelight, old graves, glow mushrooms, ghost bells and a wisp |
| Forest reclamation | Overgrown, twisted (glowing) and dead trees, bushes, logs, rocks, leaf litter, roots, and tree lines along the forest canopy that bounds the map |

## Asset library (new for this region)

| Sheet | Contents |
|---|---|
| `Kingdom_Ground` (256x208, + glow) | 125 tiles: cobble (3 variants, plus grass-cracked, broken and puddle variants as 2x2 metatiles), grass x3, dirt x2, four 9-slice transition sets, **8 inner-corner tiles** (added this pass so L-junctions read correctly), decals (tufts, ghost bells, roots, leaves), castle faces x4 (3 rows each), battlement, canopy |
| `Kingdom_Structures` (320x304, + glow) | 24 props: 3 houses, castle tower, fountain, shrine, king statue, well, market stall, cart, lamp post, signpost, fences x3, trees x3, bushes x2, log, rocks x2, glow mushrooms |
| `Kingdom_Particles` | Firefly (warm), firefly (cyan), leaf |
| `Kingdom_Animated` | `Anim_Wisp` (4 frames, with a light) |

**Reused from the dungeon library, not redrawn:** `Door_Open` gate tiles, `Banner_Torn`, `Statue_Mourner`, `Pillar_BrokenA`, `Rubble_Mound`, `Barrel`, `Crate`, `Crate_Stack`, `Crate_Broken`, `Urn`, `Pottery_Broken`, `Tombstone0-2`, the `Shadow_*` ground shadows and the `Fog_Puff0` particle.

## Unity integration

- Sprites are in `Assets/Art/Sprites/Kingdom/`, appended to `dungeon_unity.json` with a new per-sheet `dir` field. Tiles and clips share the environment library folders (`Assets/Art/Tilemaps/Dungeon`, `Assets/Art/Animations/Dungeon`), and every name carries a `Kingdom_` or `Castle_` prefix.
- The layout is data, not an image: `Assets/Art/Sprites/Kingdom/kingdom_layout.json` holds 4 tilemaps (Ground, GroundDecor, WallsBack with grid colliders, WallsFront for the south canopy) and 160 props.
- `Eternal Echoes/World/Region 01 - Build Forgotten Kingdom Scene` copies GameScene, so the player, camera, HUD and encounter system come along unchanged, and paints the layout with the same `PaintLayout` the arena uses. Visual layers stay separate: ground, decor, shadows, walls, Y-sorted props, foreground, FX and atmosphere.
- Atmosphere for exterior scenes is a new branch in `DungeonAtmosphere`: lamp and shrine flicker, pulsing glow on twisted trees, mushrooms and wisps, plus fireflies, falling leaves and a faint green miasma. There are no hanging cages and no indoor dust.
- Moonlit global light: intensity 0.68, colour #bdbdeb.
- Gameplay code is untouched. The only C# changes are editor tooling and the visual atmosphere rules.

## Validation (run on 2026-11-29)

**Play-test with the existing controls**, using a virtual gamepad on the same Input System actions as the on-screen joystick: 11/11 checks pass, 0 errors. Full results are in [playtest_Kingdom_Ruins.md](playtest_Kingdom_Ruins.md).
- Stick movement (straight and diagonal), castle wall and gate block the player, house footprint blocks the player, west and south forest canopy bound the map.
- Encounter enemies stand on open floor, and the encounter spawn box (|x| <= 5.5, |y| <= 3) has no static colliders.
- Attack and dodge presses run without errors.
- Sorting: the player hides behind tree crowns and houses and draws in front of trunks (`playtest/Kingdom_Sort_*.png`).

**EditMode:** 79/79 pass. 4 are new (now parameterised over every biome in `BiomeSceneTests`):
- the scene is built from modular tiles and props, with solid bounds;
- the player and every encounter spawn stand on open floor;
- light and particle budgets hold, and effects use the right layers;
- the scene is not in Build Settings.

**Mobile cost** (per 320x180 view, counted in the editor; batch counts need the device Profiler):

| View | Sprites in view | Point lights on screen | Shadow-casting lights | Particles (alive / cap) |
|---|---|---|---|---|
| Plaza | 33 | 4 of 17 | 0 | 44 / 62 |
| Shrine | 34 | 8 of 17 | 0 | 42 / 62 |
| Castle gate | 31 | 3 of 17 | 0 | 46 / 62 |

All views use 2 materials and 5 textures. Environment textures total 4.0 MB in RAM (RGBA32, no mips).

## Quality against the dungeon benchmark

- **Matches:** palette v2 only, the same 1px outline and top-left light, props pivot 8px above ground contact, footprint colliders, glow on a separate unlit layer, the same lighting model and post-processing.
- **Weaker than the dungeon and worth a look:**
  1. The plaza is a large open cobble field. This keeps encounters clear, but it reads repetitive at full zoom. Gameplay views are fine.
  2. There are only 3 house designs, used twice each, and `PaintLayout` cannot mirror props yet.
  3. The canopy border is a single repeating tile, softened by the tree lines.
- **Readability risk on mobile:** the player is fully hidden behind tree crowns (see `Kingdom_Sort_BehindTree.png`). The common fix is a visual-only crown fade when the player is behind a tree. I have not added it because it is new runtime behaviour.

## Not done yet

- ~~Native `.aseprite` sources~~ **Done 2026-11-29:** `ArtSource/Kingdom/*.aseprite`, built through the Aseprite AI Artist MCP from the layer images in `build/`. Each one reproduces its Unity sheet pixel for pixel (art + glow, every frame), checked with `ArtSource/Dungeon/tools/source_parity.py`.
- On-device check of this scene.

## Regenerate

```
cd ArtSource/Dungeon/tools
python kingdom.py <out>                       # sheets + kingdom_manifest.json
python region_split.py <out> kingdom_manifest.json ../../../docs/art/sequence5/region01/build
python unity_json_seq4.py <out>/kingdom_manifest.json ../../../Assets/Art/Sprites/Dungeon/dungeon_unity.json Assets/Art/Sprites/Kingdom
python kingdom_layout.py <out> ../../../Assets/Art/Sprites/Dungeon ../../../Assets/Art/Sprites/Kingdom/kingdom_layout.json [preview.png]
```

Copy `<out>/*_art.png` and `*_emissive.png` to `Assets/Art/Sprites/Kingdom/<Sheet>.png` and `<Sheet>_Glow.png`, then join the wisp frames into a strip to make `Kingdom_Animated.png`. After that, run Unity menus `Dungeon Art/1 Import`, then `World/Region 01 - Build`, then `Capture`, then `Play-Test`.
