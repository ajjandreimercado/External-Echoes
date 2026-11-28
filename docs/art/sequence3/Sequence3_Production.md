# Eternal Echoes — Sequence 3: Castle Ruins Dungeon Production

Date: 2026-11-29 · Status: **awaiting your review** · Built on the approved [Sequence 2 style guide](../sequence2/Sequence2_StyleGuide.md) and palette v2.

**Production is untouched.** `GameScene`, `LastHavenHub`, every prefab, the controls and every gameplay script are unchanged. EditMode tests: **67/67 pass** after the import.

**Changes to existing project files (additive only):**
- 9 sorting layers.
- One extra, opt-in renderer entry in `UniversalRP.asset`. The default renderer is still index 0.

---

## Deliverables at a glance

| # | Deliverable | Where |
|---|---|---|
| 1 | Floor tileset | `library/01_FloorTileset.png` · Unity `Assets/Art/Sprites/Dungeon/Dungeon_Floor.png` (+ `_Glow`) |
| 2 | Wall tileset | `library/02_WallTileset_Faces.png`, `library/02b_WallTops.png` · `Dungeon_Walls.png` (+ `_Glow`) |
| 3 | Architectural library | `library/03_Architecture.png` · `Dungeon_Architecture.png` (+ `_Glow`) |
| 4 | Environmental props | `library/04a_Furniture.png`, `04b_Dungeon.png`, `04c_Decor.png`, `04d_Shadow.png` · `Dungeon_Props.png` |
| 5 | Magical objects | `library/05_Magic.png` (+ animated in `07_Animated.png`) |
| 6 | Six room compositions | Unity captures `screenshots/Room_A…F.png` · design previews `previews/Room_A…F.png`, `previews/Map_Full.png` |
| 7 | Native Aseprite files | `ArtSource/Dungeon/*.aseprite` (6 files, layered, palette v2) |
| 8 | Exported PNGs | `Assets/Art/Sprites/Dungeon/*.png` (exported **from Aseprite**, then checked pixel-for-pixel against the sources) |
| 9 | Unity import documentation | this file, §4 |
| 10 | Screenshots of the assembled test dungeon | `screenshots/` (play-mode captures with real 2D lights) and `screenshots/editmode/` (same views without point lights) |

---

## 1. Asset library

Every asset is on palette v2, uses 16 PPU and the 16×16 grid, has top-left light, and follows the Sequence 2 outline and material rules.

### Floor tileset: 146 tiles
| Group | Assets | Notes |
|---|---|---|
| Standard ancient stone | `Floor_Std0–3`, `Floor_Detail0–1` (tooled slabs) | 32×32 metatiles (4 tiles each). Any metatile tiles seamlessly with any other, and the room builder mixes 6 at random so there's no visible repeat |
| Cracked / Broken / Moss / Damaged / Darkened / Water-damaged / Rubble | `Floor_Cracked0–1`, `Floor_Broken0–1`, `Floor_Moss0–1`, `Floor_Damaged0–1`, `Floor_Dark0–1`, `Floor_Wet0–1`, `Floor_Rubble0–1` | Same stone layout as standard, then aged, so they drop into any metatile slot. Cracks are continuous staircases ending in a lighter chip, moss grows in the mortar, and wet stone shifts to teal around a puddle |
| Decorative / Engraved | `Floor_Deco0–1`, `Floor_Engraved_eye/moon/trident/crown` | 16×16 polished slabs with a carved groove (dark line, lit lip) |
| Decorative border | `Floor_Border_TL…BR` | 9-slice frame; edges repeat on a 16px period. Interior is a checker of engraved and plain slabs |
| Floor transitions | `Floor_ToEarth_*` (stone → earth), `Floor_EarthIsle_*` (stone island in earth), `Floor_Earth` | 9-slice sets with broken stone lips |
| Ancient ritual flooring | `Floor_Ritual` (4×4) | Concentric carved squares, diagonals, gilded star |
| Circular magical flooring | `Floor_MagicCircle` (4×4) | Obsidian disc, antique-gold ring, violet spokes and runes. The runes glow through the unlit `GroundGlow` tilemap |

### Wall tileset: 140 tiles
- **Straight walls:** `Face_Plain0–3`. 16×48 strips (cornice, five 16×8 ashlar courses, plinth); odd courses share a fixed tone, so any strip sits next to any other without a seam.
- **Variants:** `Face_Cracked0–1`, `Face_Mossy0–1`, `Face_Collapsed`, `Face_Pilaster`, `Face_Window` (stained glass, glow), `Face_Alcove` (candles, glow), `Face_Relief`.
- **Wall-end pieces:** `Face_EdgeL/R`.
- **Ornamental / carved:** `Face_Ossuary` (32×48 skull shelves), `Face_Niche` (32×48 hooded statue niche).
- **Doorways and gates:** `Door_Open` (pointed arch, stairs climbing into darkness), `Door_Wood` (iron-strapped door), `Door_Gate` (portcullis), `Door_GateOpen`. Each is 48×48 (3×3 tiles).
- **Wall caps, inner and outer corners:** `WT_*`, a **47-tile blob autotile set** generated from edge and corner masks. It covers every straight cap, side wall, inner corner and outer corner. The room builder picks the right tile automatically.

### Architecture: 12 sprites
- `Pillar_A`, `Pillar_B` (gold-banded).
- `Pillar_BrokenA/B`.
- `Column_Brazier` (decorative column with fire bowl, light).
- `Arch_PostL/R` + `Arch_Top` (freestanding gothic arch; the top sits on the Foreground layer so the player walks *under* it).
- `Rubble_Mound` (collapsed wall).
- `Stairs_Down`.
- `Dais`.
- `Portal_Arch` (runed stone frame).

### Props: 59 sprites
- **Furniture:**
  - `Desk` (book, quill, candle)
  - `Table`
  - `Chair`, `Chair_Toppled`
  - `Bookshelf`, `Bookshelf_Ruined`
  - `Cabinet`, `Cabinet_Open`
- **Dungeon objects:**
  - Barrels and crates: `Barrel`, `Barrel_Broken`, `Crate`, `Crate_Broken`, `Crate_Stack`
  - Cages and chains: `Cage_Skeleton`, `Cage_Empty`, `Chain_Wall8/14`, `Shackles`
  - Weapons and armor: `Weapon_Rack`, `Armor_Pile`, `Armor_Shield`
  - Remains: `Skeleton_Lying`, `Skeleton_Sitting`, `Skull_Pile`
  - Burial: `Coffin`, `Coffin_Open`, `Sarcophagus`, `Sarcophagus_Broken`, `Tombstone0–2`
- **Decoration:**
  - Lights: `Torch_Unlit` (lit torch is animated), `Skull_Sconce`
  - Banners: `Banner_Crimson`, `Banner_Torn`
  - Statues: `Statue_Sentinel`, `Statue_Gargoyle`, `Statue_Mourner`
  - Wall ornaments: `Crest_Shield`, `Plaque_Gold`
  - Webs and roots: `Web_CornerL/R`, `Web_Hanging`, `Roots0–1`
  - Pottery: `Urn`, `Jar`, `Pottery_Broken`
  - Manuscripts: `Book_Open`, `Scroll` (more as decals)
- **Magic:**
  - Crystals: `Crystal_Violet`, `Crystal_Cyan`, `Crystal_Shards`
  - Altar and seal: `Altar` (orb, runner, candles), `Magic_Seal` (chained pentagram)
  - Cursed artifacts: `Cursed_Idol`, `Cursed_Tome`, `Cursed_Chalice`
- **Ground shadows:** `Shadow_S/M/L/XL` (separate sprites, never baked into the art).

### Ground decals: 25 tiles
Moss ×3, cracks ×3, rubble ×3, puddles ×2, blood ×2, scattered papers ×2, bones ×2, soot, wall-foot occlusion (N/W/E), and glowing runes ×4 (magical runes).

### Animated: 6 four-frame loops, rendered unlit
`Anim_Torch`, `Anim_Brazier`, `Anim_Candles`, `Anim_Candelabra`, `Anim_EnergyOrb` (energy formation), `Anim_PortalSwirl`.

---

## 2. Room compositions

All six rooms are one connected, walkable map (corridor → B → C → D → E → F, joined by 3-tile passages). Walls are **auto-tiled from the floor plan**: faces, caps, corners, occlusion strips and colliders. Combat space is kept open in every room.

| Room | Composition | Story |
|---|---|---|
| **A: Exploration corridor** (28×6) | Rhythm of pilasters with mounted torches; two candle alcoves; one collapsed bay with a rubble mound and broken, cracked floor around it; mossy, wet stretch with a puddle | A sentinel's remains slumped beside a dead torch under the collapse |
| **B: Ancient chamber** (22×14) | Two colonnades of three pillars (one fallen), central carved frame of engraved slabs lit by four brazier columns, open arch door flanked by sentinel statues and statue niches, relief panels, banners | Armor and a skeleton left mid-floor in front of the door |
| **C: Forgotten library** (22×14) | Six bookshelves (two ruined) framing twin stained-glass windows and candelabra; four reading desks with chairs; carved runner down the hall; cabinets on the side walls | Scholar's skeleton at a desk, scattered papers and books, a cursed tome on its lectern in the centre |
| **D: Burial chamber** (22×14) | Two rows of four sarcophagi (two broken) with candle clusters, ossuary walls and mourner niches, coffins along both side walls, tombstones, urns, iron cage | Wet and mossy corners, bone scatter, soot by the alcove |
| **E: Magical ritual chamber** (22×14) | Glowing magic circle in a carved frame, energy orb above it, four crystal clusters on the diagonals, altar on a dais under twin stained-glass windows, cursed idol and chalice, chained wall, sealed pentagram | Scorched floor, a skeleton and blood at the circle's edge: an interrupted ritual |
| **F: Portal chamber** (20×14) | Runed portal arch with animated swirl, two brazier columns, processional path (border frame, engraved slabs, ritual square), four mourner statues, cyan crystals, banners, crest and plaque | The way onward |

---

## 3. Aseprite sources (`ArtSource/Dungeon/`)

| File | Canvas | Layers |
|---|---|---|
| `Dungeon_Floor.aseprite` | 256×224 | `standard`, `wear`, `decorative`, `transitions`, `ritual`, `glow` |
| `Dungeon_Walls.aseprite` | 256×144 | `faces_plain`, `faces_special`, `doors_pieces`, `wall_tops`, `glow` |
| `Dungeon_Decals.aseprite` | 256×32 | `organic`, `damage_story`, `occlusion`, `arcane`, `glow` |
| `Dungeon_Architecture.aseprite` | 256×128 | `pillars`, `arches`, `structures`, `glow` |
| `Dungeon_Props.aseprite` | 320×256 | `shadow`, `furniture`, `dungeon`, `decor`, `magic`, `glow` |
| `Dungeon_Animated.aseprite` | 124×48 ×4 frames | `animated`; tag `Loop`; 120/110/130/115 ms |

- **Format:** all are indexed, on palette v2. Nothing is flattened.
- **Glow layers:** the `glow` layer holds the emissive pixels (flames, glass, runes, crystal faces) and is exported separately for Unity's unlit pass.
- **Why outside `Assets/`:** so Unity doesn't import the Aseprite files and the PNGs twice.
- **Lint (`validate`):**
  - Floor, Walls and Decals: **100, clean**.
  - Props, Architecture and Animated: the only findings are deliberate single pixels: 1px cobweb threads, spark particles, and flame tips on the glow layer that join their base art once composited.
- **How the art was made:** painted at 1× by a Python generator, `ArtSource/Dungeon/tools/` (same method as Sequence 2), then loaded layer by layer into Aseprite through the MCP and exported from Aseprite. The `.aseprite` files are the source of truth. The tools only make regeneration repeatable.

---

## 4. Unity import documentation

### Files
| Path | What |
|---|---|
| `Assets/Art/Sprites/Dungeon/Dungeon_*.png` | Base sheets (merged non-glow layers) |
| `Assets/Art/Sprites/Dungeon/Dungeon_*_Glow.png` | Emissive layer, same rects, sprites named `<name>__E` |
| `Assets/Art/Sprites/Dungeon/dungeon_unity.json` | Slicing manifest (rects, pivots, colliders, lights, shadows, sorting) + room layouts |
| `Assets/Art/Tilemaps/Dungeon/*.asset` | 331 Tile assets (walls: Grid collider; floors/decals/glow: none) |
| `Assets/Art/Animations/Dungeon/*.anim/.controller` | 6 looping clips + controllers |
| `Assets/Editor/DungeonArtSetup.cs` | Importer + test-scene builder + capture |
| `Assets/Scenes/DungeonArtTest.unity` | Test scene (**not** in Build Settings) |
| `Assets/Settings/Renderer2D_YSort.asset` | Copy of the 2D renderer with Custom Axis (0,1,0) sorting, used only by the test scene camera |

### Menu commands (`Eternal Echoes ▸ Dungeon Art`), all batch-safe
1. **Import Sprites And Tiles:** slices every sheet and builds Tiles and clips.
2. **Build Test Scene:** copies GameScene into `DungeonArtTest.unity`, removes the old room, paints all six rooms, and places 135 props with colliders, shadows, glow children and 44 Light2D lights.
3. **Capture Screenshots (Play Mode):** writes `docs/art/sequence3/screenshots/`. Run it from play mode, because edit-mode renders skip Light2D point lights.

### Import settings applied
- **Pixels and filtering:**
  - Sprite Mode **Multiple**.
  - **16 PPU**, **Point** filter, **no compression**, no mipmaps, clamp wrap (the existing `PixelArtPostprocessor` enforces the same).
- **Mesh type:** **Full Rect** for tile sheets (no seams), **Tight** for prop sheets.
- **Physics shape:** fallback physics shape off; collisions come only from tiles and box colliders.
- **Slicing:** uses `ISpriteEditorDataProvider` (not the deprecated `spritesheet` API). Sprite IDs are kept stable across re-imports.
- **Pivots:**
  - Tiles are centred.
  - Props sit **8px above their ground contact**, which matches the characters' feet pivot, so Y-sorting compares like with like.
  - Wall decor is centred.
  - Shadows are centred.

### Sorting
| Layer | Contents |
|---|---|
| `Void`, `Ground` (+ unlit `GroundGlow`) | Darkness, floors, magic-circle glow |
| `GroundDecor` | AO strips, decals, flat props (book, scroll, seal, dais, stairs) |
| `Shadows` | Ground shadows (alpha 0.55) |
| `WallsBack` | Faces, caps, side walls; wall decor at order 5–6 (torches, banners, webs, chains) |
| `Default` | Y-sorted together: player, enemies, pillars, statues, furniture, crystals, altar, portal |
| `Foreground` | South wall lip, arch tops |
| `FX`, `Atmosphere` | Reserved for VFX and fog |

- **Default is unchanged:** existing production objects stay on Default, so they keep their current draw order.
- **Y-sorting is opt-in:** it comes from the `Renderer2D_YSort` renderer, which only the test camera uses.

### Collision
- **Walls:**
  - `WallsBack` and `WallsFront` tilemaps use `TilemapCollider2D` merged into a `CompositeCollider2D` on a static body.
  - Wall tiles use **Grid** colliders, so detailed art never changes collision.
- **Props:** each solid prop has a footprint `BoxCollider2D`, so the player can stand behind a pillar and be drawn behind it.
- **Player and enemies:** colliders are untouched.
- **Overrides in the test scene:**
  - The player is moved to the room A spawn and set to Pivot sort point.
  - Both Skeleton Sentinels are moved into rooms B and D.
  - Nothing is changed in the prefabs.

### Lighting (test scene)
- **Global light:** `#cdc6ec` at 0.6.
- **Prop lights:** Light2D point lights from the manifest, ×1.8 boost.
  - Torches, braziers and candles are warm.
  - Crystals, altar, idol and portal are violet or cyan.
- **Flames, glass and runes:** drawn through Sprite-Unlit children, so they glow in the dark.
- **Post-processing:** the existing HD-2D bloom and vignette volume.

### Re-generating
```
python ArtSource/Dungeon/tools/build_all.py <out>    # sheets + rooms + previews
python ArtSource/Dungeon/tools/split_layers.py <out> docs/art/sequence3/build
# then load layers into the .aseprite files via the Aseprite MCP and export, then:
python ArtSource/Dungeon/tools/unity_json.py <out> Assets/Art/Sprites/Dungeon/dungeon_unity.json
```
Then run menu steps 1–3 in Unity.

---

## 5. Verified vs not verified

**Verified**
- Every Aseprite export matches its source pixel for pixel.
- Unity import has no compile errors.
- The test scene builds.
- Play-mode captures render tiles, sorting, props, lights, bloom and vignette.
- EditMode suite: 67/67.

**Not verified**
- Walking the test scene by hand (collision feel, passing behind pillars, standing at the south wall). The colliders and sorting are set up for it but I have not played it.
- On-device performance with about 44 point lights across the map; roughly 6–10 are on screen at once.
- Production `GameScene` still uses the old room art by design. Swapping it in waits for your approval.

## Decisions for you
1. Approve the dungeon art and the six rooms, or name the rooms or assets to revise.
2. After approval: replace GameScene's room with this art set? That means making Y-sort the default renderer and repainting through `RoomArtSetup`, as a separate step.
