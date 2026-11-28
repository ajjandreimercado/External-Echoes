# Eternal Echoes — Sequence 2: Official Visual Style Guide

Date: 2026-11-29 · Status: **proposed, awaiting your approval** · Builds on [Sequence 1 audit](../sequence1/Sequence1_Audit.md)

Nothing in `Assets/`, `ProjectSettings/` or any scene, prefab or script was changed. The master palette file `Assets/Art/Source/EternalEchoes_Palette.aseprite` is also untouched; it changes only after you approve this guide.

**Deliverable files**
| File | What it is |
|---|---|
| `EternalEchoes_StyleReference.aseprite` | The 9 reference sheets as one indexed Aseprite file on palette v2. One frame per sheet, tagged by name. Drawn and checked through the Aseprite MCP. `validate`: score 100, 0 off-palette, 0 stray pixels, 0 soft alpha |
| `sheets/01_Palette.png` … `sheets/09_LightingVFX.png` | 4× exports for viewing |
| `EternalEchoes_Palette_v2.gpl` | Palette v2 with names (GIMP/Aseprite/Lospec format) |
| `build/ref_*.png` | 1× sources the sheets were painted from |

---

## 0. What we take from your inspirations

| Ref | Take | Leave |
|---|---|---|
| Grey dungeon tileset (1) | Content vocabulary: flagstone variants (cracked, mossy, bloodied), arched door and portcullis, pillars, barred window, wall-top shadow band | Its soft, painterly, blurred rendering. It reads as generated art (smooth gradients, noise texture) and breaks our hard-edge pixel rules |
| Teal crypt rooms (2) | **The quality bar.** Very low ambient, warm candle pools, heavy gothic wall silhouette (arches, ossuary niches, cobwebs), floors full of rubble and broken sarcophagi that tell a story, characters about 2 tiles tall | Its single teal cast for the whole game. Teal becomes the Sunken Sanctum biome only |
| Pit and cliff autotiles (3) | Shape language for chasms and broken floor edges: dark crystalline drop-offs with jagged lips, inner and outer corners | Its daylight greys |
| Gothic props (4) | Prop vocabulary: lacquered coffins with crimson trim, gargoyles, candelabra, stained glass, banners, bookshelves, bones and skulls, organ, throne | Any specific prop copied as-is. Everything is redrawn at our scale and on our palette |
| Red-cloaked character sheet (5) | Animation vocabulary (stand/talk, cast, guard, cloak follow-through), a strong two-colour silhouette (dark body + red cloth) | The character design. Our hero stays our own: dark hair, red scarf, blue tunic. Jump and guard are not game mechanics, so they are excluded |

---

## 1. Official visual style guide

**One line:** *A ruined gothic kingdom seen from a 3/4 top-down camera, drawn as clean, deliberate 16-bit pixel art. The world is dark, cool and quiet; light is rare, warm and meaningful.*

**Pillars**
1. **Ancient:** heavy masonry, worn edges, cracks that end in chips, moss in the crevices, never pristine.
2. **Abandoned:** every room has evidence of what happened (a fallen sentinel by a shrine, toppled sarcophagi, an unfinished letter). Story props cluster; they are never scattered evenly.
3. **Alive:** flicker, drifting dust, candle pools, crystals that breathe light, cloth that moves. Small motion everywhere, big motion only in combat.
4. **Readable first:** the hero, enemies and interactables always win the value contest against the environment.

**Avoid (the "generic pixel art" list)**
- Random speckle as texture, 1px confetti, dithering used as a fill. Texture comes from planes and repeated 2–3px stamps.
- Pillow shading, brightness-only ramps, black shadows.
- Decoration spread evenly across the floor. Use quiet floor areas plus dense story clusters.
- A perfectly regular tile grid. Use variants, decals and 2×2 metatiles.
- Every material shiny. Only metal, gold, glass, crystal and wet surfaces get speculars.

**Value plan (per screen)**
| Band | Values (palette idx) | Who lives there |
|---|---|---|
| Void | 1–2, 33 | Beyond walls, pits, doorway depths |
| Environment low | 30, 34, 35 (dungeon floor, mortar) | 60% of screen area |
| Environment mid | 31, 36 (walls, props) | Architecture |
| Focus | Full ramp + outline `#120c1c` | Hero, enemies, NPCs, pickups, interactables |
| Light | 19, 20, 10, 57, 25 | Flames, magic cores, speculars. The only things that bloom |

---

## 2. Colour palette (v2, 62 colours + transparent)

**Compatibility rule:** indices **1–32 are the approved master palette and are frozen**. Every existing sprite stores palette indices, so changing them would recolour shipped art. All new colours are appended at **33–62**. Sheet: `sheets/01_Palette.png` (a gold corner marks new colours).

### Requested colours → HEX → use
| Role | Name | HEX (idx) | Ramp | Use |
|---|---|---|---|---|
| **Primary** | Midnight blue | `#1d2a44` (11) | 11–15 | Cool shadow on stone at night, Sanctum water depth, steel darks, night sky |
| | Deep indigo | `#2e2246` (3) | 1–5 | The world's shadow colour: ambient shade, doorway and alcove depths, enemy shading. `#1f1630` (2) is the void |
| | Dark violet | `#4a2a7a` (6) | 6–10 | Cursed/void shadows, crystal bases, enemy robes |
| | Charcoal | `#26262f` (34), `#191920` (33) | stone | Mortar, deepest crevices, iron darks, floor contact shadow (AO) |
| | Desaturated stone grey | `#5d6170` (31) | 33,34,30,35,31,36,32,37,38 | Castle masonry, floors, pillars |
| **Secondary** | Royal purple | `#6e3fae` (7) | 6–10 | The old kingdom's heraldry, portal, magic mid-tones, the Haven tree |
| | Lavender | `#c48ef0` (9), `#ecd2ff` (10) | 6–10 | Crystal lit faces, spell cores, magic highlights |
| | Antique gold | `#8a6a34` (50) | 49, 50, 51 (+19, 20) | Trims, candelabra, relics, UI frames, royal ornament |
| | Muted crimson | `#7a1a2a` (27) | 26–29 | Banners, coffin trim, dried blood. `#b82e36` (28) stays the hero's scarf |
| | Moss green | `#4a6232` (47) | 45–48 | Moss in crevices, vines, verdigris urns, Sanctum vegetation |
| **Lighting** | Torch orange | `#ea7424` (52) | 16, 52, 18, 19, 20 | Flames (outer orange → amber → gold → pale core `#fff0a8`) |
| | Magical violet | `#9a5fd6` (8) | 6–10 | Enemy magic, void crystals, cursed light |
| | Pale blue | `#b4cde0` (15) | 12–15, 25 | Spectral memories, moonlit metal, wisps |
| | Cool lavender | `#8f88bd` (53), `#cdc6ec` (54) | 3, 5, 53, 54 | Moonlight shafts, ambient rim light, cobwebs, ghosts |

### Full index map
| Idx | Family | Colours |
|---|---|---|
| 1–5 | Ink / deep indigo | `#120c1c` (outline) `#1f1630` `#2e2246` `#43325e` `#5c4a7d` |
| 6–10 | Violet → lavender | `#4a2a7a` `#6e3fae` `#9a5fd6` `#c48ef0` `#ecd2ff` |
| 11–15 | Midnight → pale blue | `#1d2a44` `#2f4466` `#4b6a8f` `#7798b8` `#b4cde0` |
| 16–20 | Torch / warm | `#5a2e1a` `#9a5223` `#d88a2c` `#f2c14e` `#fff0a8` |
| 21–24 | Skin / leather | `#6b3f3a` `#a8675a` `#e0a585` `#f4d3b5` |
| 25 | Bone light | `#e8e4d8` |
| 26–29 | Crimson | `#3e0f1e` `#7a1a2a` `#b82e36` `#e45a4a` |
| 30–32 | Stone | `#3a3d4a` `#5d6170` `#8d90a0` |
| **33–38** | Charcoal / stone / marble | `#191920` `#26262f` `#4a4d5c` `#767a89` `#b3b5bf` `#d9d8d6` |
| **39–44** | Sanctum teal stone | `#0f1a1d` `#182a2d` `#243d3e` `#355552` `#4d716b` `#739a8f` |
| **45–48** | Moss | `#1d2a1f` `#2e4229` `#4a6232` `#74893f` |
| **49–51** | Antique gold | `#4f3b1e` `#8a6a34` `#c2a05a` |
| **52** | Torch orange | `#ea7424` |
| **53–54** | Cool lavender | `#8f88bd` `#cdc6ec` |
| **55–57** | Spectral cyan | `#23799a` `#52c7e0` `#c4f3fb` |
| **58–60** | Old wood | `#2a1b17` `#45291e` `#6b432c` |
| **61–62** | Bone shadow | `#a69e88` `#6f6858` |

**Faction rule:** *player side = spectral cyan + gold* (slash, skills, memories, heal). *Enemy side = violet + red* (bolts, curses, eyes). Combat reads at a glance on a phone.

### Biome palettes (subsets of the master; no extra colours)
| Biome | Scene | Structure | Accent | Light (key / ambient) | Global Light 2D (proposal) |
|---|---|---|---|---|---|
| **Castle Ruins** (Area 1) | GameScene | Stone 33–38, ink 1–4 | Crimson banners 26–28, antique gold 49–51, moss sparse | Torch 52/18–20 / indigo-lavender | colour `#8f88bd`, intensity 0.55–0.65 |
| **Sunken Sanctum** (Area 2) | Sanctum layout | Teal stone 39–44, midnight 11–13 | Moss 45–48, spectral cyan 55–57, pale blue 14–15 | Crystals cyan / teal | colour `#4d716b`, 0.5–0.6 |
| **The Last Haven** (hub) | LastHavenHub | Old wood 58–60, 16–17, stone 34–36 | Lantern gold 18–20, royal purple 7–9 (tree, portal) | Lanterns / dusk lavender | colour `#cdc6ec`, 0.65–0.75 |
| **Abyssal Throne** (boss arenas) | Boss rooms | Ink 1–3, marble 37–38 (contrast) | Violet 6–10, blood 29 eyes | Magic violet / deep indigo | colour `#43325e`, 0.45–0.55 |

The current scenes use 0.45 (dungeon) and 0.55 (hub); M9.6 notes they read too dark. The values above are starting points to confirm on device.

---

## 3. Material rendering guide

Light comes from the **top-left** on every material. "Planes" means one ramp entry per facing direction. Speculars appear only where the gloss class allows them. Sheets: Stone, Wood, Metal, Crystal & Glass.

| Material | Ramp (idx) | Texture / clusters | Shading | Highlight | Colour treatment |
|---|---|---|---|---|---|
| **Stone** (castle) | 33,34,30,35,31,36,32,37 | Blocks with a 1px bevel: lit top-left edge, shaded bottom-right edge, flat face. Texture only as a rare 2–3px pit or chip in the mid band. Cracks are short, branch once, and end in a lighter chip | Plane grouping: top face lightest, front mid, side dark, base darkest. AO: the 2 courses nearest the floor drop one step | None (matte) | Cool lavender-grey shadows, faintly warm lit planes. Floor sits one band below walls |
| **Marble** | 37, 38, 32 (+53 veins) | Large clean slabs, thin light grout (32), **one** diagonal vein per slab in cool lavender 53 with a softer partner line 36 | Big flat areas, 1px bevel | 1–2px polished glint (38) at the top-left corner only | Coolest, brightest stone. Used for royal and boss spaces |
| **Wood** | 58, 59, 60, 17 (+16, 22) | Planks 5px + 1px gap, staggered joints, 2–3 **broken** grain strokes per plank, never full length; nail pixels at joints; knots rare | Top row lit, bottom row shade, raise contrast at joins | None (matte) | Shadows shift toward crimson-brown (58/16), never grey |
| **Metal: iron** | 33, 34, 30, 31, 32, 37 | Bars 2px (lit left, dark right), rivets as single 37 pixels on bands | Broad soft light, low contrast | None / tiny | Dull, slightly warm darks |
| **Metal: steel** | 11–15, 25 | Sharp 3–4 band layout (sky / horizon dark / ground reflection) | Hard band edges, high contrast | 1–2px spec 25 + reflected-light rim 31 | Blue-cool lights, darker warm entry at the bottom |
| **Metal: antique gold** | 49, 50, 51, 19, 20 | Engraved lines in 49 inside the shading | Hard bands | Pale spec 20 (never white), warm bounce 18 | Brown-orange darks, golden body; **gold is not orange** |
| **Fabric** | Crimson 26–29, violet 6–9, blue 11–14 | Large folds as 2–3 clusters; hems 1px darker; worn edges by notching the silhouette, not by speckle | Soft: terminator follows folds; cloth hangs and lags in animation | None | Each faction keeps its cloth family (hero red, cult violet, royal blue + gold trim) |
| **Moss** | 45, 46, 47, 48 | Grows **in crevices and mortar first**, then creeps onto edges; organic blobs ≥3px; top pixel lit (47/48), underside 45 | Top-lit clusters | None | Muted, never bright green; biome-weighted (rare in Castle, common in Sanctum) |
| **Vegetation** (roots, dead twigs, vines) | Antique gold 49–51 (dead), moss 45–48 (living) | Branching 1px lines with a coloured selective outline (49), never black | Lit upper edge | None | Dead plants in gold-brown (ref 2's yellow twig); living in moss |
| **Magical crystal** | Violet 2, 6–10 / cyan 11, 55–57 | Prisms with **flat facets, one value per facet**: lit left face, dark right face, base darkest; ridge highlight from the tip down | Facets, not gradients | 1 point light + ridge line | Outline in its own darkest hue (2 or 11), **never black**. Casts a coloured light pool (Light2D in game; at most 2 baked rings on the sprite) |
| **Glass** | 13, 14, 15, 57, 25 | **Contour only**: bright upper-left rim, darker lower-right rim, 1–2 small curved highlights; the interior shows what is behind it. Stained glass: lead lines (1) + panes with an L-shaped light corner | Shade away from the highlight | Short white-cyan spec 57/25 | Liquids inside (crimson potion, cyan memory) are opaque; empty glass is not |
| **Bone** | 62, 61, 25 | Two-lobed knobs, 2×2 dark eye sockets on skulls | Light / mid / shadow rows | None (matte) | **Cream, not white**; shadows taupe → violet-brown |
| **Water** | Teal 39–42, midnight 11–13, highlights 14, 57 | Dark body, 1px darker rim (39), 2–3 short horizontal ripple dashes, 1 glint; reflections as broken horizontal bands | Darker toward the deep centre | 1px glint 57 | Puddles in the Castle; standing water and channels in the Sanctum. Animate ripples, not the whole surface |

---

## 4. Pixel-art production specifications

Established project dimensions are **kept**. Changing them would break pivots, colliders, the pixel-perfect camera, tests and every finished sprite (consequences at the end of this section).

| Spec | Standard |
|---|---|
| Base pixel scale | 1 art pixel = 1 game pixel. Reference resolution **320×180**, integer-scaled by the Pixel Perfect Camera. No rotated, scaled or sub-pixel sprites |
| Pixels Per Unit | **16** everywhere (tiles, characters, props, VFX) |
| Tiles | **16×16** grid. Floors are designed as **32×32 metatiles** (2×2) so stones span tiles. Wall blocks 15×7 on a 16×8 pitch (divides the tile, wraps cleanly) |
| Back wall | **3 tiles (48px) face + 8px cap** (approval needed, see risks). Side walls: 8px cap strip + 1px edge. Front (bottom) wall: 8px lip on the Foreground layer |
| Characters / NPCs / enemies | **32×32 canvas**. Ink about 16 wide × 24–27 tall, chibi about 2.25 heads |
| Bosses | **48×48 canvas**. Fill about 40–44px tall (currently about 31px) |
| Props | 16×16, 16×32, 32×32, 16×48 (pillars). Footprint on the grid; only the top may exceed it |
| VFX | 16×16 (sparks, bolts), 24×24 or 32×32 (slash, skill bursts) |
| Sprite sheets | Source of truth is the `.aseprite` file, one per asset. Unity imports it directly; tags become clips. PNG sheets are exported only for review or other tools: horizontal per tag, 0px padding in source, 2px padding in any Unity atlas |
| Outline | **1px `#120c1c`** on characters, enemies, NPCs, interactables and pickups. **Selective outline** (darkest shade of the object's own ramp) on large props, crystals, plants. **No outline** on tiles and floor decals |
| Shading | 3 tones + highlight per material; terminator ends abruptly; no pillow shading; dither only in 1–3px transitions or for large light falloff |
| Ramps | Hue-shifted: shadows toward indigo or violet (cool), highlights toward warm. Every ramp in §2 is already shifted. Never darken by brightness only |
| Highlight placement | Top-left planes. Speculars only on metal, gold, glass, crystal and wet surfaces, max 2px (4px on 32+). None on stone, wood, bone or cloth |
| Cluster density | Per 16×16 tile: ≤6 colours, every cluster ≥2–3px, at most 1 deliberate single-pixel accent. Per screen: about 60% quiet floor; story props in 2–3 clusters; ≤8 decals |
| Colour count | Characters ≤16 colours, 16px props ≤8, tiles ≤6, bosses ≤24 |
| Animation alignment | Feet line **2px above the canvas bottom** (y = 29 on 32px, y = 45 on 48px). Pivot a **quarter canvas above the feet** (8px / 12px). The ground contact point never drifts between frames; cluster layout stays stable (no flicker); timing in ms with held contact poses |
| Directional art | Down / Side / Up rows; left = Side + `flipX` |

**If you ever wanted bigger tiles or PPU (not recommended):**
- Switching to 32 PPU or 32px tiles halves the on-screen size of every existing sprite, or forces a 640×360 reference resolution.
- All 5 enemies, the hero, 3 tilesets and the UI would need redrawing.
- The feet pivot rule, foot colliders (0.75×0.5 at y −0.25), encounter spawn offsets, camera framing and `ArtPipelineTests` / `PlayerAnimationTests` would all change.
- The detail target is reachable at 16px through metatiles, layered decals and multi-tile props.

---

## 5. Environmental depth specification

**Projection:** 3/4 top-down. Floors are seen from above, walls show their face plus a lit top cap, objects show their top and front. Depth comes from layering, Y-sorting, ground shadows, AO strips and 2D light, never from 3D.

| # | Layer (proposed sorting layer) | Contents | Sorting |
|---|---|---|---|
| 0 | `Void` | Darkness beyond walls, pit depths | Fixed |
| 1 | **Ground** (`Ground`) | Floor tilemap: flagstones, planks, water | Fixed |
| 2 | **Ground decoration** (`GroundDecor`) | Decal tilemap: cracks, moss, blood, puddles, rugs, rubble scatter, pit edges | Fixed, above Ground |
| 3 | `Shadows` | Character and prop ground shadows (ellipse sprites), AO under walls | Fixed |
| 4 | `WallsBack` | Back and side wall faces + caps, engaged pillars, alcoves, windows, doors in the back wall | Fixed. Characters never pass behind it because colliders stop them |
| 5 | **Interactive objects + characters** (`Entities`) | Props, pillars, chests, coffins, NPCs, hero, enemies, pickups | **One sorting layer, Y-sorted together** (Custom Axis 0,1,0, sort point = pivot) |
| 6 | **Foreground architecture** (`Foreground`) | Front wall lip, arch tops spanning walkways, overhead beams, hanging chains or banners near the camera | Always above Entities |
| 7 | **Atmospheric effects** (`FX` + `Atmosphere`) | Slash and hit VFX, projectiles, damage numbers; then fog sheets, dust motes, light shafts | FX above Foreground; Atmosphere top-most world layer |
| — | UI | Screen-space canvas (existing) | — |

Interactive objects and characters must share **one** Y-sorted layer. If they were separate layers, a character could never walk behind a chest or in front of a pillar.

**Passing behind and in front:**
1. **Pivot at the footprint:** every Entity's pivot sits at the bottom centre of its ground contact (pillars: centre of the base plinth; characters: the existing feet pivot). Y-sorting compares those points.
2. **Collider = footprint only:** a pillar's collider covers its base (bottom 16×8). The character can stand north of the base, and the pillar's upper shaft then draws over them correctly.
3. **Tall structures that span walkways** (arches, gates, doorframes) are split: side posts in `Entities`, the top lintel or arch in `Foreground`. The hero walks under the arch, never over it.
4. **Front wall:** only an 8px lip on `Foreground`, so feet are hidden and the body stays visible at the room's bottom edge. Never a full-height front wall.
5. **Multi-sprite objects** (a table with a candle, a shrine) use a `SortingGroup` so they sort as one.
6. **Ground shadows** are separate sprites on `Shadows`, never baked into characters (existing Art invariant), so lights and sorting stay correct.

See `sheets/06_Architecture.png`: freestanding pillar marked Y-sort / pivot at base, front lip marked Foreground.

---

## 6. Character visual guidelines

Standard: the existing hero (`sheets/08_CharacterShading.png`).

- **Construction order:** silhouette → flat base colours → shading → outline/details. The silhouette must read as a solid fill of `#120c1c` at 1×.
- **Proportions:** chibi, about 2.25 heads. Head 11–12px wide, body 12–15px; feet on the feet line. NPCs and regular enemies share the scale. Bosses are drawn **≥1.5× the hero** (target about 44px on 48×48).
- **Ramps per material (hero):** hair ink 2–5 · skin 21–24 · scarf crimson 26–29 · tunic midnight 11–14 · leather 16–17, 21–22 · metal 30–32 + 25.
- **Light:** top-left key. Characters keep full-range contrast and are the most saturated thing in their area.
- **Readability fixes for dark enemies:**
  - Add a **cool-lavender rim (53)** inside the outline on the top-left edges.
  - Make the **eyes emissive** (20 or 29), so the Shadow Stalker survives a 0.5 ambient light.
  - The sheet shows before and after.
- **Faction colour:** hero and allies cyan + gold accents; cult and undead violet, red eyes, bone.
- **Animation set (no new mechanics):** existing Idle, Walk, Attack, Dodge, Hurt, Dead × directions, plus the Sequence 1 gaps: **Run, Skill-cast, NPC Talk, enemy Hurt**. Cloth (scarf, robes, capes) uses follow-through 1–2 frames behind the body, as in the cloak reference. Jump and guard are excluded because they are not game mechanics.
- **Ground shadow:** 12×4 (32px characters) / 20×6 (bosses), palette 33, alpha set on the SpriteRenderer, never in the pixels.

---

## 7. Asset naming conventions

Existing names are never renamed (clips, controllers and tests depend on them).

| Kind | Pattern | Example |
|---|---|---|
| Files | PascalCase, one asset per file, category folder | `Characters/Hero.aseprite`, `Environment/CastleTiles.aseprite` |
| Area-specific | `<Area><Thing>` | `CastlePillar`, `SanctumWaterTiles`, `HavenLantern` |
| Shared props | `<Thing>` | `Barrel`, `Coffin`, `Candelabra` |
| Effects | `Effects/<Name>` | `Effects/GroundShadow`, `Effects/SlashArc`, `Effects/HitSpark` |
| Animation tags | `Action` or `Action_Direction` | `Run_Side`, `Skill_Down`, `Talk`, `Hurt` |
| Tileset tags | Existing `Floor`, `WallFace`, `WallCap` + new `FloorAlt`, `FloorDecal`, `WallSide`, `WallCorner`, `WallLip`, `Doorway`, `PitEdge` | |
| Variants | `_A/_B` suffix on tags, never numbered files | `FloorAlt_A` |
| Style references | `docs/art/sequenceN/…`, never under `Assets/` | this folder |

---

## 8. Reference sheets

All in `EternalEchoes_StyleReference.aseprite` (tag = sheet) and exported to `sheets/`.

| # | Sheet | Shows |
|---|---|---|
| 01 | Palette | All 62 colours by family, with new ones marked |
| 02 | Stone | Castle flagstones (metatile), 16×8 ashlar wall with cap and plinth, marble, wear states (intact / cracked / broken / mossy), Sanctum teal stone, wall foot with moss in crevices, rubble pile, and **noise vs planes** (what not to do) |
| 03 | Wood | Plank floor, arched door in a stone frame with iron straps and ring, crate, barrel, bookshelf, table with candle and note, lacquered coffin with crimson trim, rotten planks, debris |
| 04 | Metal | Portcullis, chains, antique-gold candelabra, steel shield with gold trim, sword, chalice, coins, iron brazier with fire, gold trim and studded iron bands, **iron vs steel vs gold** spheres, barred window |
| 05 | Crystal & Glass | Violet and cyan crystal clusters lighting a dark floor, standalone clusters, shards, stained-glass lancet, potions, glass orb, broken glass |
| 06 | Gothic architecture | 3-tile back wall with cap and plinth, engaged pillars casting shadow, pointed arch door with stairs into darkness, candle alcove, stained-glass window, cobweb, front lip (Foreground), freestanding and broken pillars (Y-sort), side wall |
| 07 | Decoration | 12 story props (skull, bones, web, candles, urn, shards, books, note, moss, roots, blood, puddle) and an in-context vignette: *a fallen sentinel at a votive shrine* |
| 08 | Character shading | Silhouette → flat → shaded → in-game; hero material ramps; feet line and pivot alignment across 7 frames; Shadow Stalker readability fix; boss scale goal |
| 09 | Lighting & VFX | Night room with torch, violet magic, moonlight shaft and spectral wisp; player slash, hit spark, enemy bolt, skill burst; the four light ramps; faction colour rule |

These are **style references**, not production tiles. They prove the rules, palette and materials. Production assets in Sequence 3 add more variants, damage states and animation.

---

## 9. Unity import recommendations

Proposed for Sequence 3+, not applied.

1. **Keep** `AsepriteImportDefaults` / `PixelArtPostprocessor`: 16 PPU, Point filter, **no compression**, feet pivot for characters (guarded by `ArtPipelineTests`).
2. **Mesh type:** Full Rect for tiles and decals (no seams), Tight for characters and props (less overdraw).
3. **Tiles:** wall tiles use `colliderType = Grid` plus a `CompositeCollider2D`, so detailed wall art never changes collision. Decal tiles: `colliderType = None`.
4. **Sorting:** create the sorting layers in §5, and set Renderer2D Transparency Sort Mode to **Custom Axis (0, 1, 0)**. SpriteRenderer sort point = Pivot. One change, then the Sequence 1 gameplay checklist.
5. **Batching:** one Sprite Atlas v2 per area (tiles + props), padding 2, no rotation, no tight packing for tiles, compression none.
6. **Lighting:**
   - Keep Sprite-Lit-Default.
   - No normal maps (the art is hand-shaded).
   - Emissive parts (flames, crystal cores, enemy eyes) go on a small **child sprite with Sprite-Unlit-Default**, so they glow in the dark.
   - Bloom threshold tuned so only light-band colours (19, 20, 10, 57, 25) bloom.
   - Point lights capped at about 6–8 per screen.
7. **Import mode:** `.aseprite` layers merged per frame (current behaviour). Tilesets stay "one tile per frame inside a tag", read by `RoomArtSetup`.
8. **Palette rollout:** in Sequence 3, append indices 33–62 to `Assets/Art/Source/EternalEchoes_Palette.aseprite` only. Existing sprites are unaffected because indices 1–32 are unchanged.

---

## 10. Asset acceptance criteria (objective)

Every production asset must pass **all** of these before it is sent for approval:

| # | Criterion | How it is checked |
|---|---|---|
| A1 | **Palette:** 0 off-palette colours; colour count within §4 caps | `validate` palette + `palette` analyze |
| A2 | **Scale:** canvas is one of the standard sizes; 16 PPU; no mixed pixel pitch | `sprite_info`, `look` preview at scale 1 |
| A3 | **Readable at gameplay resolution:** silhouette reads as a flat fill at 1×; subject reads on its biome floor at the biome's ambient light | `look` preview scale 1 over a floor sample; on-device screenshot for key assets |
| A4 | **Aligned:** feet line / pivot per §4; tiles wrap on both axes (3×3 blit test); props sit on the 16px grid | `look` ascii + 3×3 blit |
| A5 | **No blur:** 0 semi-transparent pixels, no soft AA ramps, no generated-art tells | `validate` antialiasing/strays; by-eye checks from the rulebook (tells G1–X7) |
| A6 | **Shading:** one top-left light; no pillow shading; ≤1 orphan pixel per object; no banding on the art itself | `validate` strays/banding + `look` ascii |
| A7 | **Unity-compatible:** imports with project defaults and no warnings; tags match the clip contract; no renamed existing tags/files; EditMode tests pass | Unity import + EditMode suite |
| A8 | **Direction-consistent:** matches the biome palette, material rules (§3), outline rule and value plan (§1) | Side-by-side with the relevant reference sheet |

---

## Decisions I need from you before Sequence 3

1. **Approve palette v2:** indices 33–62 appended; 1–32 frozen.
2. **Approve the art direction and standards** above (3-tile back wall, sorting layers + Y-sort, outline rules, biome palettes).
3. **Light levels:** use the biome Global Light proposals as the starting point (this also resolves the M9.6 "too dark" note), or keep the current 0.45 / 0.55.

On approval I will record DEC-007 (visual direction + palette v2) in the brain and propose the Sequence 3 milestone in the roadmap.
