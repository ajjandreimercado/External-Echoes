# Eternal Echoes — Sequence 4: Atmosphere, Lighting, Animation & Unity Integration

Date: 2026-11-29 · Status: **awaiting your approval** (Sequence 5 not started)

Every claim marked **tested** below comes from an automated run: an EditMode test, or a play-mode run driven through the existing controls. Results are in `playtest_GameScene.md` and `playtest_LastHavenHub.md`.

## Headline results
- **EditMode: 75/75 pass.** That's 70 + 5 new `AtmosphereTests`; the new wall-collision assertions sit inside `DungeonArenaTests`.
- **Play-tested with the existing player and controls.** A virtual gamepad drives the same Input System actions as the on-screen joystick and buttons. GameScene: 5/5 checks pass. Hub: 5/5 checks pass. No errors or exceptions from the game.
- **Bug found and fixed: arena walls blocked nothing.**
  - **Where:** the walls painted by the editor script, present since Sequence 3, including the M10.2 GameScene swap.
  - **What the test caught:** the play-test walked the player straight through the back wall.
  - **Cause:** `TilemapCollider2D` processes tile changes lazily, so the scene was saved with an empty `CompositeCollider2D`.
  - **Fix:** the builder now processes tile changes and generates the geometry before saving.
  - **Guard:** a regression test checks the saved geometry and solid points on three walls.
  - ⚠️ **The APK built at the end of M10.2 has this bug.** The new APK from this sequence fixes it.

---

## 1. Integrated dungeon environment
- **Where it lives:** GameScene's Castle Ruins arena and all six rooms of `DungeonArtTest`, plus the hub portal.
- **Captures:** `after/GameScene_Full.png`, `after/GameScene_Gameplay.png`, `after/Room_A–F.png`, `after/LastHavenHub_*.png`, all taken in play mode with real 2D lights, particles and animation.
- **One composition change:** a freestanding gothic arch on the arena's south side, outside the combat zone. It shows foreground architecture overlapping the player.

## 2. Lighting configuration
| Source | Light | Behaviour | Shadows |
|---|---|---|---|
| Wall torches (`Anim_Torch`) | Point, `#ea7424`, 1.1 × 1.8 boost, r 3.8 | `LightFlicker` ±14 %, stepped at 12 Hz | **Yes** (0.55 intensity, 0.35 softness) |
| Brazier columns and braziers | Point, `#ea7424`, r 3.0–5.5 | Flicker ±14 % + ember particles | **Yes** |
| Candles, candelabra, desk candle, skull sconce | Point, `#d88a2c`, r 2–3.5 | Flicker ±8 % | No |
| Crystals (violet / cyan) | Point, `#9a5fd6` / `#52c7e0` | `GlowPulse` 2.8 s, 0.75–1.2 × | No |
| Altar, cursed idol/tome/chalice, magic seal | Point, violet | Pulse 3.4 s + rune fragments | No |
| Magic circle | Unlit `GroundGlow` tilemap | Alpha pulse 3.2 s (0.55–1.0) | — |
| Portal | Point violet r 5.5 + floor glow sprite | 0.45 dormant → 1.6 active, eased 0.45 s | No |
| Global light | `#cdc6ec`, 0.6 | Ambient drift ±5 % over 11 s | — |

- **What casts shadows:** only the ground footprint of pillars and statues (8 casters in the arena). Shadows fall on `Ground`/`GroundDecor` only, never on characters or walls.
- **Shadows are opt-in:** every other light has shadows explicitly off, because Unity turns them on by default for new 2D lights.
- **Visibility:**
  - Flames, glass, runes and crystal faces render through unlit children, so they stay readable at any ambient level.
  - Characters remain fully lit by the ambient light (`after/GameScene_Gameplay.png`).

## 3. Animated environmental assets
All sources are in Aseprite; animation frames stay aligned (the same canvas and pivot on every frame).

| Asset | Source | Frames | Timing (ms) | Notes |
|---|---|---|---|---|
| Torch flame | `Dungeon_Animated.aseprite` | 4 | 120/110/130/115 | unlit |
| Brazier fire | `Dungeon_Animated.aseprite` | 4 | 120/110/130/115 | unlit, embers |
| Candle cluster, candelabra | `Dungeon_Animated.aseprite` | 4 | 120/110/130/115 | flames wobble out of phase |
| Energy orb (floating formation) | `Dungeon_Animated.aseprite` | 4 | 120/110/130/115 | |
| Violet / cyan crystal pulse | `Dungeon_Ambient.aseprite` | 4 | 150/120/170/120 | lit base + glow layer, travelling facet light, tip sparks |
| Crimson / torn banner sway | `Dungeon_Ambient.aseprite` | 4 | 150/120/170/120 | 1 px cloth shear from the waist down |
| Hanging chain, hanging cage | `Dungeon_Ambient.aseprite` | 4 | 150/120/170/120 | pendulum shear, pivot at the ceiling hook |
| Portal Dormant | `Portal_Ancient.aseprite` | 4 | 180 each | loop |
| Portal Activate | `Portal_Ancient.aseprite` | 6 | 70 each | one-shot, runes light from the base upward |
| Portal Active | `Portal_Ancient.aseprite` | 6 | 90 each | loop |
| Portal Deactivate | `Portal_Ancient.aseprite` | 5 | 80 each | one-shot, runes dim top-down |

- **Placement:** 3 hanging chains and cages are placed in the arena; 3 more go into the test rooms.
- **Animation format:** clips are sprite-swap AnimationClips; glow children animate on the same clip, in lock-step.

## 4. Particle effects (`Dungeon_Particles.aseprite`)
Every system is sized to exact pixels (`startSize` = sprite pixels ÷ 16), so there are no stretched pixels.

| System | Sprite | Max | Rate/s | Layer | Purpose |
|---|---|---|---|---|---|
| Dust | 1 px mote (1–2 px) | 36 | 3 | Atmosphere | floating dust across the room |
| Fog | 40×18 puff, 7 % alpha | 4 | 0.22 | Atmosphere | subtle low fog drifting east |
| Embers | 3 px ember | 8 per brazier | 3 | FX | rising sparks |
| Crystal sparks | 3 px violet/cyan | 6 | 1.5 | FX | glowing fragments |
| Rune fragments | 3 px runes | 3–8 | 1–2.7 | FX | altar, cursed objects, magic circle |
| Portal motes | 3 px | 16 | 1 → 8 with activation | FX | portal energy |

Arena total: 6 systems, **cap 72 particles, about 50 alive** (tested; budget asserted ≤ 100).

## 5. Portal (hub `ExpeditionPortal` + test room F)
- **Art:** 64×80. Stepped dais with carved rune sockets, twin pillars, pointed voussoir arch with a carved keystone eye, spandrel crystals, gilded band, moss and cracks. The swirl fills the arch down to the dais. Layers: `frame`, `energy`, `glow`.
- **States:** Dormant → Activate → Active → Deactivate → Dormant, driven by a `PortalVisualController`.
  - It turns on within 3.0 units and off beyond 3.75 units, so it can't flicker at the edge.
  - The light, floor glow and particle rate ease with the state.
- **Interaction preserved (tested):** same GameObject, name, position (4,0) and trigger `CircleCollider2D` (radius 1). No solid collider was added.
- **Note:** the portal has no gameplay script today. Nothing consumes its trigger, so entering it doesn't start an expedition. That was true before this sequence and is unchanged.
- **Activation tested:** walking toward the portal with the stick wakes it to Active; walking away returns it to Dormant. Frames: `playtest/Portal_Dormant / Activating / Active / Deactivating.png`.

## 6. Sorting configuration
| Layer (back → front) | Contents |
|---|---|
| Void, Ground (+ unlit GroundGlow) | darkness, floors, magic-circle glow |
| GroundDecor | AO, decals, flat props (skeletons, books), portal floor glow |
| Shadows | ground shadow sprites |
| WallsBack | walls; torches, banners, chains, cages at order 5–6 |
| **Default** (Y-sorted by pivot via `Renderer2D_YSort`, the URP default) | player, enemies, pillars, statues, furniture, crystals, portal |
| Foreground | south wall lip, arch tops |
| FX | embers, sparks, runes, portal motes |
| Atmosphere | fog, dust |

- **Sorting groups:** props with a lit base plus an unlit glow child (crystals, altar, cursed objects, braziers, desk) use a `SortingGroup` so they sort as one unit. Their ground shadow moves out of the group so it stays on the Shadows layer.
- **Tested in play mode:**
  - Behind a pillar: `playtest/Sort_BehindPillar.png`.
  - In front of a pillar: `playtest/Sort_InFrontOfPillar.png`.
  - Behind an arch post: `playtest/Sort_BehindArchPost.png`.
  - Under the foreground arch top: `playtest/Sort_UnderForegroundArch.png`.
  - Ground decor stays beneath the player at the south wall: `playtest/Sort_SouthWallLip.png`.

## 7. Unity scene changes
| Asset | Change |
|---|---|
| `GameScene.unity` | Arena repainted (wall colliders now solid); arch added; atmosphere pass (flicker, pulse, shadows, particles, animated banners/crystals, hanging chains/cage, sorting groups) |
| `LastHavenHub.unity` | `ExpeditionPortal` visuals replaced (sprite, animator, Glow, FloorGlow, PortalLight, PortalMotes, controller); trigger untouched; rest of the hub unchanged |
| `DungeonArtTest.unity` | Same atmosphere pass; room F gets the ancient portal |
| New runtime scripts (visual only) | `Assets/Scripts/Visual/` (`EternalEchoes.Visual` asmdef): `LightFlicker`, `GlowPulse`, `PortalVisualController` |
| New editor scripts | `DungeonAtmosphere.cs` (menu 5), `DungeonPlayTest.cs` (menus 6–7); `DungeonArtSetup.cs` gains glow-synced clips, one-shot clips, collider geometry generation |
| New art | `ArtSource/Dungeon/Dungeon_Ambient`, `Dungeon_Particles`, `Portal_Ancient.aseprite` → PNGs in `Assets/Art/Sprites/Dungeon/` |
| Tests | `AtmosphereTests` (new), `DungeonArenaTests` (+ wall regression), `HubAndUiArtTests` (portal art path → `Portal_Ancient.png`) |

No gameplay script was changed. Collision behaviour matches the design, and it was tested.

## 8. Mobile performance assessment
Measured in play mode in the editor. These are counts, not device timings: Unity doesn't update batch counters for scripted batch renders, and frame time on a desktop doesn't predict a phone.

| Metric | GameScene arena | Hub (portal view) | Assessment |
|---|---|---|---|
| Point lights in scene / on screen | 6 / 3–6 | 5 / 5 | Within the ≤ 12 budget (asserted by test) |
| Shadow-casting lights | 6 (torches + braziers), 8 footprint casters | 4 hub lanterns have Unity's default shadows on but no casters | Hub lanterns: switch shadows off in a later hub pass (they pay nothing while there are no casters) |
| Particle systems / alive / cap | 6 / ~50 / 72 | 1 / 1–8 / 16 | Tiny; all ≤ 3 px except 4 fog puffs |
| Sprites in view | 18–29 | 7 | Low |
| Materials | 2 (Sprite-Lit, Sprite-Unlit) | 2 | Batch-friendly |
| Distinct textures in view | 5–7 sheets | 6 | Each sheet is already an atlas |
| Dungeon texture memory | 2.8 MB (RGBA32, no mips, uncompressed for pixel accuracy) | shared | Small for mobile |
| Overdraw | 4 fog puffs at 7 % alpha + a handful of glow sprites | — | Minimal |
| Animation | ~11 Animators in the arena (sprite swaps) | 1 | Cheap; could move to one shared animator script if profiling ever shows it |

**Recommendations, in order:**
1. **Profile the new APK on the target phone**, checking fps against `MobilePerformanceConfigurator`.
2. **If shadows cost too much there,** turn them off on the two wall torches first (keep the braziers).
3. **Optional batching gain:** pack the dungeon base sheets into one Sprite Atlas and the glow sheets into another, to cut texture switches.

## 9. Before / after
- `before_after/Compare_GameScene_Gameplay.png`: committed game vs now (same player and enemy positions).
- `before_after/Compare_GameScene_Full.png`: whole room.
- `before_after/Compare_Hub_Portal.png`: old disc portal vs the ancient portal.
- **How "before" was made:** the committed (HEAD) versions of GameScene and LastHavenHub, captured the same way. They use the current renderer settings, which change nothing visible for those flat rooms.

## Not verified
- **On a real phone:** frame rate, touch feel and battery. The new APK is for that.
- **Hand play:** I haven't played the game myself; all play testing was scripted input.
- **Sequence 3 screenshot folder:** `docs/art/sequence3/screenshots/Room_*.png` were re-captured during this sequence, so they now show the Sequence 4 state.
