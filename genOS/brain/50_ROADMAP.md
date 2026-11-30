# Roadmap

Authoritative long-term development roadmap and **sole source of truth for milestone definitions**.
AI-owned. See `AGENTS.md` → Ownership.

**This file owns:** milestone IDs, objectives, deliverables, completion criteria, dependencies, and lifecycle status.  
**This file does not own:** live session execution state (that is `20_PROGRESS.yaml` only).

Do not copy milestone criteria into Progress or Backlog. Progress stores only `current_milestone` (ID) plus execution RAM.

**Status values:** `planned` | `active` | `done` | `cancelled`

---

## Index

| ID | Parent | Status | Title |
|----|--------|--------|-------|
| M1 | — | done | Project Foundation |
| M1.1 | M1 | done | Install Unity 6 LTS + Android modules |
| M1.2 | M1 | done | Create Universal 2D (URP) project + Git |
| M1.3 | M1 | done | Configure Android build settings |
| M1.4 | M1 | done | Configure pixel-art rendering |
| M1.5 | M1 | done | Organize project folders |
| M1.6 | M1 | done | Configure Input System |
| M1.7 | M1 | done | Create initial game scene |
| M1.8 | M1 | done | Verify Android build |
| M2 | — | done | Player |
| M2.1 | M2 | done | ScriptableObject Core Primitives & InputReader |
| M2.2 | M2 | done | Player 8-Directional Movement & Camera Follow |
| M2.3 | M2 | done | Player Sprite & Animation State Machine |
| M2.4 | M2 | done | Health, Stamina & Damage/Death Foundation |
| M2.5 | M2 | done | Melee Attack & Skill Ability |
| M2.6 | M2 | done | Dodge Roll with i-frames |
| M2.7 | M2 | done | Mobile Touch Controls & Player HUD |
| M3 | — | done | Enemies |
| M3.1 | M3 | done | Enemy Data Architecture & RuntimeTarget Anchor |
| M3.2 | M3 | done | Base Enemy AI State Machine & Melee Enemy |
| M3.3 | M3 | done | Combat Feedback, Hit/Death & Pooling Reset |
| M3.4 | M3 | done | First Enemy Encounter in GameScene |
| M4 | — | done | Roguelite Loop |
| M4.1 | M4 | done | Enemy Object Pool & Encounter Wave Config |
| M4.2 | M4 | done | Procedural Room Sequence & Dungeon Flow |
| M4.3 | M4 | done | Temporary Run Upgrades & Random Selection |
| M4.4 | M4 | done | First Mini-Boss Archetype & Boss Encounter |
| M4.5 | M4 | done | Expedition Run Lifecycle & Death/Reset Loop |
| M5 | — | done | Story |
| M5.1 | M5 | done | Story Flags, Memories & Quest State Registry |
| M5.2 | M5 | done | Data-Driven Dialogue & Choice Engine |
| M5.3 | M5 | done | Collectible Memories & First Narrative Quest |
| M5.4 | M5 | done | The Last Haven Hub Scene & NPC Interaction |
| M6 | — | done | Progression & Save |
| M6.1 | M6 | done | Local Offline Save System |
| M6.2 | M6 | done | Permanent Upgrades & Unlockable Equipment |
| M6.3 | M6 | done | Progression & Save Integration |
| M7 | — | done | Mobile Polish |
| M7.1 | M7 | done | Safe-Area Touch UI & Pause Menu |
| M7.2 | M7 | done | Pooled Audio & SFX Pipeline |
| M7.3 | M7 | done | Mobile Frame-Rate & Battery Tuning |
| M7.4 | M7 | done | Full-Game Android APK Verification |
| M8 | — | done | Content Expansion |
| M8.1 | M8 | done | Fast & Ranged Enemy Archetypes + Area 2 |
| M8.2 | M8 | done | Second Boss & Expanded Upgrade/Memory Pool |
| M8.3 | M8 | done | Multiple Endings & NPC Storyline Finale |
| M9 | — | active | Art Integration |
| M9.1 | M9 | done | Art Spec, Palette & Import Pipeline |
| M9.2 | M9 | done | Player Hero Sprite & Directional Animation |
| M9.3 | M9 | done | Enemy & Boss Sprites |
| M9.4 | M9 | done | Environment Tilesets & Room Painting |
| M9.5 | M9 | done | NPC, Item, Prop & UI Art |
| M9.6 | M9 | active | Full-Game Art Verification |
| M10 | — | active | Visual Overhaul (handcrafted gothic environments) |
| M10.1 | M10 | done | Castle Ruins Dungeon Environment (Sequence 3) |
| M10.2 | M10 | active | Swap Castle Ruins Arena into GameScene |
| M10.3 | M10 | active | Atmosphere, Lighting, Animation & Ancient Portal (Sequence 4) |
| M10.4 | M10 | done | World Expansion: Region 01 The Forgotten Kingdom (Sequence 5) |
| M10.5 | M10 | done | World Expansion: Region 02 The Hollow Crypt (Sequence 5) |
| M10.6 | M10 | done | World Expansion: Region 03 The Weeping Forest (Sequence 5) |
| M10.7 | M10 | done | World Expansion: Region 04 The Sunken Cathedral (Sequence 5) |
| M10.8 | M10 | done | World Expansion: Region 05 The Shattered Throne (Sequence 5) |
| M10.9 | M10 | done | Character & Enemy Library (Sequence 5) |
| M10.10 | M10 | done | Weapons & Equipment Library (Sequence 5) |
| M10.11 | M10 | done | UI Library (Sequence 5) |
| M11 | — | done | Main Menu, Opening Story & Playable Game Loop |
| M11.1 | M11 | done | Main Menu Scene & Title/Button Sprites |
| M11.2 | M11 | done | Opening Story Cutscene & On-Screen Dialogue UI |
| M11.3 | M11 | done | Live Hub Loop (Elder Dialogue, Portal Transition, Quest Banner) |
| M11.4 | M11 | done | Live Expedition Loop, Upgrade Cards UI & Return-to-Hub Flow |

---

## Suggested sequence

Strictly M1 → M9 in order. One task at a time. Each phase requires human confirmation before the next begins ([[30_DECISIONS]] DEC-003).

---

## M1 — Project Foundation

- **Status:** done
- **Objective:** A clean, correctly configured Unity 6 URP 2D project that builds for Android, ready for gameplay work.
- **Success criteria:**
  - Unity 6 LTS installed with Android Build Support (SDK/NDK, OpenJDK).
  - URP 2D project exists under version control (Git, with Unity `.gitignore`).
  - Android is the active build target, landscape-only orientation.
  - Pixel-art rendering configured (Pixel Perfect Camera, point filtering, no compression artifacts on sprites, consistent PPU).
  - Folder structure matches [[00_PROJECT]] architecture.
  - Input System is the active input handler with a base input actions asset.
  - An initial scene exists and opens without errors.
  - An Android build (APK) is produced and launches on a device or emulator.
- **Children:** M1.1–M1.8
- **Done when:** All M1 children are `done` and the human confirms before M2 starts.
- **Systems:** [[ProjectFoundation]], [[Input]]

### M1.1 — Install Unity 6 LTS + Android modules
- **Status:** done
- **Objective:** Unity Hub + Unity 6 LTS editor with Android Build Support, Android SDK & NDK Tools, OpenJDK; Visual Studio integration.
- **Completion criteria:** Editor launches; Android module listed as installed in Unity Hub.
- **Dependencies:** none

### M1.2 — Create Universal 2D (URP) project + Git
- **Status:** done
- **Objective:** New project from the Universal 2D template; Git repository initialized with a Unity-appropriate `.gitignore`.
- **Completion criteria:** Project opens with the URP 2D Renderer active; first commit made.
- **Dependencies:** M1.1

### M1.3 — Configure Android build settings
- **Status:** done
- **Objective:** Android platform active; landscape orientation; package name, minimum API level, IL2CPP + ARM64.
- **Completion criteria:** Settings applied and documented in [[ProjectFoundation]].
- **Dependencies:** M1.2

### M1.4 — Configure pixel-art rendering
- **Status:** done
- **Objective:** Pixel Perfect Camera, sprite import preset (point filter, no compression, agreed PPU), reference resolution.
- **Completion criteria:** Test sprite renders crisp without shimmer at multiple aspect ratios.
- **Dependencies:** M1.2

### M1.5 — Organize project folders
- **Status:** done
- **Objective:** Create the Assets/ folder structure from [[00_PROJECT]].
- **Completion criteria:** Folders exist and are committed.
- **Dependencies:** M1.2

### M1.6 — Configure Input System
- **Status:** done
- **Objective:** Input System package active; base input actions asset (Move, Attack, Dodge, Skill, Pause) with Gamepad/Touch and Keyboard&Mouse schemes.
- **Completion criteria:** Active Input Handling = Input System; actions asset exists.
- **Dependencies:** M1.2

### M1.7 — Create initial game scene
- **Status:** done
- **Objective:** Bootstrap/initial scene with camera configured for pixel art and a 2D global light.
- **Completion criteria:** Scene plays in Editor with zero console errors.
- **Dependencies:** M1.4, M1.6

### M1.8 — Verify Android build
- **Status:** done
- **Objective:** Produce an APK and run it on a device or emulator.
- **Completion criteria:** App launches in landscape and shows the initial scene.
- **Dependencies:** M1.3, M1.7

---

## Future program milestones (stubs)

Children are defined when each phase becomes active.

### M2 — Player
- **Status:** done
- **Objective:** Movement, camera, animations, combat, dodge, mobile controls.
- **Children:** M2.1–M2.7
- **Done when:** All M2 children are `done` and the human confirms before M3 starts.
- **Systems:** [[Movement]], [[Combat]], [[Input]], [[UI]]

#### M2.1 — ScriptableObject Core Primitives & InputReader
- **Status:** done
- **Objective:** Foundational SO primitives (`FloatVariable`, `GameEvent`, `GameEventListener`) and `InputReader` SO bridging `GameInputActions` to decoupled events.
- **Completion criteria:** Core assembly compiles; EditMode unit tests pass.
- **Dependencies:** M1.6

#### M2.2 — Player 8-Directional Movement & Camera Follow
- **Status:** done
- **Objective:** Player prefab, `PlayerMovement` (Rigidbody2D 8-directional), `PlayerStatsSO`, and pixel-snapped camera follow.
- **Completion criteria:** Player moves smoothly in 8 directions and camera follows without pixel shimmer.
- **Dependencies:** M2.1, M1.7

#### M2.3 — Player Sprite & Animation State Machine
- **Status:** done
- **Objective:** Temporary labelled 16×16 sprite sheet, `AnimatorController` (`Idle`, `Walk`, `Attack`, `Dodge`, `Hurt`, `Dead`), and `PlayerAnimator`.
- **Completion criteria:** Movement and state transitions drive animations cleanly.
- **Dependencies:** M2.2

#### M2.4 — Health, Stamina & Damage/Death Foundation
- **Status:** done
- **Objective:** `IDamageable`, `HealthComponent`, `StaminaComponent`, SO HUD channels, damage flash feedback, and death/respawn handling.
- **Completion criteria:** Health/stamina update SO channels; taking lethal damage triggers death event.
- **Dependencies:** M2.1, M2.2

#### M2.5 — Melee Attack & Skill Ability
- **Status:** done
- **Objective:** `PlayerCombat` (cooldown-gated melee hitbox, knockback) and base stamina-consuming Skill ability.
- **Completion criteria:** Attack and Skill trigger on input, respect cooldowns/stamina, and deal damage to `IDamageable` targets.
- **Dependencies:** M2.3, M2.4

#### M2.6 — Dodge Roll with i-frames
- **Status:** done
- **Objective:** `PlayerDodge` directional dash with stamina cost, cooldown, and temporary invulnerability frames.
- **Completion criteria:** Dodge grants i-frames for configured duration and respects cooldown/stamina.
- **Dependencies:** M2.2, M2.4

#### M2.7 — Mobile Touch Controls & Player HUD
- **Status:** done
- **Objective:** Landscape UI `Canvas`, left virtual joystick (`OnScreenStick`), touch action buttons (`Attack`, `Dodge`, `Skill`, `Pause`), and Health/Energy HUD bars bound to SO variables.
- **Completion criteria:** Touch controls drive player actions on Android; HUD reflects SO values with zero gameplay logic in UI scripts.
- **Dependencies:** M2.4, M2.5, M2.6

### M3 — Enemies
- **Status:** done
- **Objective:** Enemy AI, damage, health, combat feedback, first enemy encounter.
- **Children:** M3.1–M3.4
- **Done when:** All M3 children are `done` and the human confirms before M4 starts.
- **Systems:** [[Enemies]], [[Combat]]

#### M3.1 — Enemy Data Architecture & RuntimeTarget Anchor
- **Status:** done
- **Objective:** `EnemyStatsSO`, `TransformRuntimeSet` (singleton-free player targeting), and reusable `KnockbackReceiver`.
- **Completion criteria:** Enemies assembly compiles; EditMode unit tests pass.
- **Dependencies:** M2.4

#### M3.2 — Base Enemy AI State Machine & Melee Enemy
- **Status:** done
- **Objective:** `EnemyAI` state machine (`Idle`, `Chase`, `WindupAttack`, `Dead`), `[PLACEHOLDER]` 16×16 sprite, and `SkeletonSentinel.prefab`.
- **Completion criteria:** Enemy detects player via `TransformRuntimeSet`, chases, telegraphs, and executes melee attack.
- **Dependencies:** M3.1

#### M3.3 — Combat Feedback, Hit/Death & Pooling Reset
- **Status:** done
- **Objective:** Wire `HealthComponent`, `DamageFlashFeedback`, `KnockbackReceiver`, and `ResetEnemy()` pooling hook on Enemy prefab.
- **Completion criteria:** Enemy takes damage, flashes, receives knockback, dies cleanly, and resets state for pooling.
- **Dependencies:** M3.2

#### M3.4 — First Enemy Encounter in GameScene
- **Status:** done
- **Objective:** Place initial test encounter in `GameScene.unity` and verify Player ↔ Enemy combat loop.
- **Completion criteria:** Encounter plays cleanly with zero errors; EditMode tests pass.
- **Dependencies:** M3.3

### M4 — Roguelite Loop
- **Status:** done
- **Objective:** Dungeon rooms, encounter generation, rewards, upgrade selection, first mini-boss.
- **Children:** M4.1–M4.5
- **Done when:** All M4 children are `done` and the human confirms before M5 starts.
- **Systems:** [[Dungeon]], [[Roguelite]]

#### M4.1 — Enemy Object Pool & Encounter Wave Config
- **Status:** done
- **Objective:** `EnemyPool` (pooling via `EnemyLifecycle.ResetEnemy()`), `EncounterConfigSO`, and `RoomEncounterController`.
- **Completion criteria:** Pool reuses inactive enemies; `RoomEncounterController` fires `OnRoomCleared` when all enemies die.
- **Dependencies:** M3.3

#### M4.2 — Procedural Room Sequence & Dungeon Flow
- **Status:** done
- **Objective:** `RoomType` (`Combat`, `Treasure`, `MiniBoss`), seeded `DungeonRunGenerator`, and `DungeonRoomManager`.
- **Completion criteria:** Seeded generator produces valid room sequence ending in Mini-Boss; manager advances rooms cleanly.
- **Dependencies:** M4.1

#### M4.3 — Temporary Run Upgrades & Random Selection
- **Status:** done
- **Objective:** `RunUpgradeSO`, `RunUpgradeTracker` (run-only modifiers), and 3-choice random upgrade selector.
- **Completion criteria:** Random upgrade selection picks distinct upgrades and applies/clears run modifiers cleanly.
- **Dependencies:** M4.2

#### M4.4 — First Mini-Boss Archetype & Boss Encounter
- **Status:** done
- **Objective:** `RuinedWardenStats.asset`, `[PLACEHOLDER]` sprite, `RuinedWarden.prefab`, and Boss encounter config.
- **Completion criteria:** Mini-boss spawns in Boss room, fights player, and fires victory event on death.
- **Dependencies:** M4.1, M4.2

#### M4.5 — Expedition Run Lifecycle & Death/Reset Loop
- **Status:** done
- **Objective:** `ExpeditionManager` (run start, room progression, `PlayerDiedEvent` / victory reset).
- **Completion criteria:** Death or victory resets run state cleanly without touching persistent data.
- **Dependencies:** M4.2, M4.3, M4.4

### M5 — Story
- **Status:** done
- **Objective:** Hub environment, NPC dialogue, memory collection, story flags, first narrative quest.
- **Children:** M5.1–M5.4
- **Done when:** All M5 children are `done` and the human confirms before M6 starts.
- **Systems:** [[Story]], [[Progression]]

#### M5.1 — Story Flags, Memories & Quest State Registry
- **Status:** done
- **Objective:** `StoryStateTracker`, `MemoryFragmentSO`, `QuestDefinitionSO`, and `ExportState`/`ImportState` for persistence.
- **Completion criteria:** Story flags, memories, and quest stages track and round-trip cleanly in EditMode tests.
- **Dependencies:** M4

#### M5.2 — Data-Driven Dialogue & Choice Engine
- **Status:** done
- **Objective:** `DialogueSequenceSO` (flag-gated choices & rewards) and `DialogueRunner`.
- **Completion criteria:** Dialogue advances lines, filters choices by story flags, and grants flags on selection.
- **Dependencies:** M5.1

#### M5.3 — Collectible Memories & First Narrative Quest
- **Status:** done
- **Objective:** `MemoryPickup` world trigger and `Quest_FallenCrown` progression.
- **Completion criteria:** Collecting a memory in-world unlocks it in `StoryStateTracker` and advances quest state.
- **Dependencies:** M5.1, M5.2

#### M5.4 — The Last Haven Hub Scene & NPC Interaction
- **Status:** done
- **Objective:** `Assets/Scenes/LastHavenHub.unity` with PixelPerfectCamera, Global Light 2D, Player, Elder NPC, and Expedition Portal.
- **Completion criteria:** Hub scene loads cleanly and NPC dialogue interaction works.
- **Dependencies:** M5.2, M5.3

### M6 — Progression & Save
- **Status:** done
- **Objective:** Permanent upgrades, equipment, unlockables, save system.
- **Children:** M6.1–M6.3
- **Done when:** All M6 children are `done` and the human confirms before M7 starts.
- **Systems:** [[Progression]], [[SaveSystem]]

#### M6.1 — Local Offline Save System
- **Status:** done
- **Objective:** `EternalEchoes.SaveSystem` (`PersistentSaveData`, atomic `JsonSaveStorage`).
- **Completion criteria:** Save, load, and delete round-trip cleanly offline without run-state contamination.
- **Dependencies:** M5

#### M6.2 — Permanent Upgrades & Unlockable Equipment
- **Status:** done
- **Objective:** `PermanentUpgradeSO`, `EquipmentItemSO`, and `ProgressionManager`.
- **Completion criteria:** Currency purchases upgrade levels and unlocks/equips equipment cleanly.
- **Dependencies:** M6.1

#### M6.3 — Progression & Save Integration
- **Status:** done
- **Objective:** `GamePersistenceCoordinator` bridging `ProgressionManager` + `StoryStateTracker` ↔ `JsonSaveStorage`.
- **Completion criteria:** Full persistent state round-trips through JSON storage in EditMode tests.
- **Dependencies:** M5.1, M6.2

### M7 — Mobile Polish
- **Status:** done
- **Objective:** Android builds, touch UI refinement, performance testing, audio, VFX, bug fixing.
- **Children:** M7.1–M7.4
- **Done when:** All M7 children are `done` and the human confirms before M8 starts.
- **Systems:** [[UI]], [[Audio]]

#### M7.1 — Safe-Area Touch UI & Pause Menu
- **Status:** done
- **Objective:** `SafeAreaFitter` for notched Android screens and `PauseMenuController` on `PlayerHUDCanvas.prefab`.
- **Completion criteria:** Safe-area anchors compute cleanly; pause toggles overlay and `Time.timeScale` cleanly.
- **Dependencies:** M2.7

#### M7.2 — Pooled Audio & SFX Pipeline
- **Status:** done
- **Objective:** `EternalEchoes.Audio` (`SoundCueSO`, `AudioPoolPlayer`) for mobile-friendly SFX and music playback.
- **Completion criteria:** Pooled `AudioSource`s play cues without runtime allocation churn.
- **Dependencies:** M1.5

#### M7.3 — Mobile Frame-Rate & Battery Tuning
- **Status:** done
- **Objective:** `MobilePerformanceConfigurator` (`60 FPS` target, `vSyncCount = 0`, `NeverSleep`).
- **Completion criteria:** Performance settings apply cleanly on mobile and pass EditMode tests.
- **Dependencies:** M7.2

#### M7.4 — Full-Game Android APK Verification
- **Status:** done
- **Objective:** Build and verify updated `EternalEchoes.apk` with all M2–M7 systems.
- **Completion criteria:** APK builds cleanly, passes `verify_android_build.ps1`, and launches on device if attached.
- **Dependencies:** M7.1, M7.2, M7.3

### M8 — Content Expansion
- **Status:** done
- **Objective:** More dungeon areas, enemies, bosses, NPC storylines, multiple endings.
- **Children:** M8.1–M8.3
- **Done when:** All M8 children are `done` and the human confirms final project milestone completion.
- **Systems:** [[Enemies]], [[Dungeon]], [[Story]]

#### M8.1 — Fast & Ranged Enemy Archetypes + Area 2
- **Status:** done
- **Objective:** `ShadowStalker` (fast melee), `VoidAcolyte` + `EnemyProjectile` (ranged caster), and Area 2 (`SunkenSanctumLayout.asset`).
- **Completion criteria:** Ranged enemy fires projectiles cleanly; Area 2 encounter & layout pass EditMode tests.
- **Dependencies:** M7

#### M8.2 — Second Boss & Expanded Upgrade/Memory Pool
- **Status:** done
- **Objective:** `AbyssalSovereign` boss prefab/encounter wired into `SunkenSanctumLayout.asset`, plus 2 new memories and 2 new run upgrades.
- **Completion criteria:** Second boss and expanded content pools pass EditMode tests.
- **Dependencies:** M8.1

#### M8.3 — Multiple Endings & NPC Storyline Finale
- **Status:** done
- **Objective:** `EndingDefinitionSO`, `EndingEvaluator` (3 endings), and expanded `Elder_FinaleDialogue.asset`.
- **Completion criteria:** Ending evaluator deterministically resolves all 3 endings from persistent story flags.
- **Dependencies:** M5.2, M8.2

### M9 — Art Integration
- **Status:** active
- **Objective:** Replace every placeholder sprite with final pixel art drawn in Aseprite, matching `brain/references/concept-key-art.webp` (DEC-004). Audio is out of scope (see Backlog TASK-001).
- **Children:** M9.1–M9.6
- **Done when:** No `*Placeholder.png` is referenced by any scene, prefab or setup script; all EditMode tests pass; the human approves the in-game look.
- **Systems:** [[Art]], [[Movement]], [[Enemies]], [[Dungeon]], [[UI]]

#### M9.1 — Art Spec, Palette & Import Pipeline
- **Status:** done
- **Objective:** Lock sizes, pivots, palette and frame layout in [[Art]]; master palette file; import rule for 32px character sheets with feet pivot; `.aseprite` sources under `Assets/Art/Source`.
- **Completion criteria:** Palette approved by human; EditMode test verifies import settings (16 PPU, point filter, no compression) and feet pivot for character sheets.
- **Dependencies:** M8

#### M9.2 — Player Hero Sprite & Directional Animation
- **Status:** done
- **Objective:** Hero (dark hair, red scarf/cape, sword) as a 32×32 sheet: idle, walk, attack, dodge, hurt, dead in down/up/side rows (left = side + flipX); Animator blend trees on existing `MoveX`/`MoveY`.
- **Completion criteria:** Human approves the hero; EditMode test confirms each directional state has 3 clips with >1 frame (dead excepted); existing PlayerAnimation tests pass.
- **Dependencies:** M9.1

#### M9.3 — Enemy & Boss Sprites
- **Status:** done
- **Objective:** Skeleton Sentinel, Shadow Stalker, Void Acolyte (+ projectile) at 32×32; Ruined Warden and Abyssal Sovereign at 48×48; idle/move/attack/death, side-facing with existing `flipX`.
- **Completion criteria:** Human approves each; enemy prefabs reference final sheets; enemy tests pass.
- **Dependencies:** M9.1

#### M9.4 — Environment Tilesets & Room Painting
- **Status:** done
- **Objective:** 16×16 tilesets for Area 1 (ruined castle), Area 2 (Sunken Sanctum) and The Last Haven; room setup paints floor/wall Tilemaps; torches and props with URP 2D lights (DEC-005).
- **Completion criteria:** Each room type renders floor + walls in GameScene and LastHavenHub; Dungeon tests pass.
- **Dependencies:** M9.1

#### M9.5 — NPC, Item, Prop & UI Art
- **Status:** done
- **Objective:** Elder NPC, memory orb, expedition portal, HUD (portrait, HP/stamina bars, buttons, joystick), upgrade cards, dialogue box.
- **Completion criteria:** Human approves; HUD and Mobile UI tests pass; touch target sizes unchanged.
- **Dependencies:** M9.1

#### M9.6 — Full-Game Art Verification
- **Status:** active (awaiting human review and on-device sign-off)
- **Objective:** Delete placeholder files; HD-2D lighting and post-processing pass (bloom, vignette) within the mobile budget; full visual pass in Editor and on Android APK.
- **Completion criteria:** No placeholder references; all EditMode tests pass; APK builds and the human signs off on device.
- **Dependencies:** M9.2–M9.5

### M10 — Visual Overhaul
- **Status:** active
- **Objective:** Replace the repetitive environment art with handcrafted dark-gothic environments to the Sequence 2 standards (`docs/art/sequence2/Sequence2_StyleGuide.md`, DEC-007), one biome at a time, each human-approved before the next.
- **Children:** M10.1, M10.2, M10.3, M10.4, M10.5, M10.6, M10.7, M10.8, M10.9, M10.10, M10.11
- **Done when:** Each approved biome replaces its production room art without changing gameplay; EditMode tests pass; human signs off on device.
- **Systems:** [[Art]], [[Dungeon]]

#### M10.1 — Castle Ruins Dungeon Environment (Sequence 3)
- **Status:** done (human approved 2026-11-29)
- **Objective:** Floor, wall, architecture, prop, magic and animated libraries as layered Aseprite sources (`ArtSource/Dungeon/`) with PNG exports, six composed rooms (corridor, pillared chamber, library, burial, ritual, portal) in the separate test scene `Assets/Scenes/DungeonArtTest.unity`.
- **Completion criteria:** Human approves the art and rooms; test scene walkable with existing player movement/collision; EditMode tests pass; production scenes untouched until approval.
- **Dependencies:** Sequence 2 approval (DEC-007)

#### M10.2 — Swap Castle Ruins Arena into GameScene
- **Status:** active (swap executed 2026-11-29; awaiting human on-device sign-off)
- **Objective:** One origin-centred combat arena in GameScene painted from the M10.1 library (encounters spawn at origin + offsets); Y-sort renderer as URP default with pivot sort points on character prefabs; hub keeps Haven art.
- **Completion criteria:** All encounter spawn offsets and the player spawn on clear floor (tested); updated RoomArtTests + new DungeonArenaTests pass with the full EditMode suite; APK built and human signs off on device (also closes M9.6).
- **Dependencies:** M10.1

#### M10.3 — Atmosphere, Lighting, Animation & Ancient Portal (Sequence 4)
- **Status:** active (awaiting human approval; report `docs/art/sequence4/Sequence4_Atmosphere.md`)
- **Objective:** Flicker/pulse lighting with footprint shadows, ambient animation (crystals, banners, hanging chains/cage), restrained particles (dust, fog, embers, sparks, runes), sorting groups, and the 64x80 ancient portal with Dormant/Activate/Active/Deactivate replacing the hub portal visuals (trigger preserved).
- **Completion criteria:** Play-tests via existing controls pass (movement, wall + pillar collision, attack/dodge, portal activate/deactivate); EditMode suite passes; human approves on device.
- **Dependencies:** M10.2

#### M10.4 — World Expansion: Region 01 The Forgotten Kingdom (Sequence 5)
- **Status:** done (human approved 2026-11-29; native `.aseprite` sources saved and pixel-parity verified; report `docs/art/sequence5/region01/Region01_ForgottenKingdom.md`)
- **Objective:** First of five Sequence 5 regions, built biome by biome: modular Kingdom tile/prop library (`Assets/Art/Sprites/Kingdom/`, reusing dungeon assets where they fit) composed into the separate biome scene `Assets/Scenes/Biomes/Kingdom_Ruins.unity` (castle exterior, royal courtyard, village, streets, overgrown paths, wayside shrine, forest edge) with exterior atmosphere.
- **Completion criteria:** Play-test via existing controls passes; EditMode suite passes; native `.aseprite` sources saved; human approves before Region 02 (Hollow Crypt) starts.
- **Dependencies:** M10.3

#### M10.5 — World Expansion: Region 02 The Hollow Crypt (Sequence 5)
- **Status:** done (human approved 2026-11-29; native `.aseprite` sources saved and pixel-parity verified; report `docs/art/sequence5/region02/Region02_HollowCrypt.md`)
- **Objective:** Interior crypt biome to the style guide's crypt reference (low ambient, warm candle pools, ossuary niches; no teal): hewn-rock faces with loculi/ossuary/sealed-gate pieces, grave-slab and catacomb-earth floors, burial props, skull candles and violet soul braziers (`Assets/Art/Sprites/Crypt/`), composed on the dungeon autotiler into `Assets/Scenes/Biomes/Hollow_Crypt.unity` (ossuary hall, effigy chapel, burial gallery, collapsed catacomb, entrance).
- **Completion criteria:** Play-test via existing controls passes; EditMode suite passes; native `.aseprite` sources saved; human approves before Region 03 (Weeping Forest) starts.
- **Dependencies:** M10.4

#### M10.6 — World Expansion: Region 03 The Weeping Forest (Sequence 5)
- **Status:** done (human approved 2026-11-29; native `.aseprite` sources saved and pixel-parity verified; report `docs/art/sequence5/region03/Region03_WeepingForest.md`)
- **Objective:** Exterior forest biome (palette: moss floor, ink wood, slate-violet crowns, violet curse glow, warm lanterns, midnight bog; no teal): weeping willows, hollow tree, fallen giant, standing stones, weeping shrine, solid bog crossed by a railed plank bridge (`Assets/Art/Sprites/Forest/`, reusing Kingdom trees/rocks/bushes/wisp), composed into `Assets/Scenes/Biomes/Weeping_Forest.unity`.
- **Completion criteria:** Play-test via existing controls passes; EditMode suite passes; native `.aseprite` sources saved; human approves before Region 04 (Sunken Cathedral) starts.
- **Dependencies:** M10.5

#### M10.7 — World Expansion: Region 04 The Sunken Cathedral (Sequence 5)
- **Status:** done (human approved 2026-11-29; native `.aseprite` sources saved and pixel-parity verified; report `docs/art/sequence5/region04/Region04_SunkenCathedral.md`)
- **Objective:** Interior flooded cathedral in the style guide's Sunken Sanctum palette (teal stone, midnight, moss, spectral cyan, pale blue; crystals light it; Global Light #4d716b): teal flagstones, solid water channels with causeways, rose mosaic, ashlar faces with tide marks, lancet/rose windows and organ pieces, pillars, pews, sunken altar with violet incense, font, fallen bell (`Assets/Art/Sprites/Sanctum/`), composed into `Assets/Scenes/Biomes/Sunken_Cathedral.unity`.
- **Completion criteria:** Play-test via existing controls passes; EditMode suite passes; native `.aseprite` sources saved; human approves before Region 05 (Shattered Throne) starts.
- **Dependencies:** M10.6

#### M10.8 — World Expansion: Region 05 The Shattered Throne (Sequence 5)
- **Status:** done (human approved 2026-11-29; native `.aseprite` sources saved and pixel-parity verified; report `docs/art/sequence5/region05/Region05_ShatteredThrone.md`)
- **Objective:** Boss-arena interior in the style guide's Abyssal Throne palette (ink 1-3, marble 37-38, violet 6-10, blood 29; Global Light #43325e) plus the reference's crimson runner and banners: obsidian/marble floors, solid abyss with floating shards, ink ashlar with violet windows and wall rifts onto the void, the shattered throne on its dais, marble columns (`Assets/Art/Sprites/Throne/`), composed into `Assets/Scenes/Biomes/Shattered_Throne.unity`.
- **Completion criteria:** Play-test via existing controls passes; EditMode suite passes; native `.aseprite` sources saved; human approves. Closes the five Sequence 5 regions; character/enemy/boss/weapon/UI libraries follow.
- **Dependencies:** M10.7

#### M10.9 — Character & Enemy Library (Sequence 5)
- **Status:** done (human approved 2026-11-30; all items applied via Aseprite MCP, EditMode 95/95; tracker `docs/art/sequence5/characters/Characters_Library.md`)
- **Objective:** Sequence 5 section 2, drawn in Aseprite through the AI Artist MCP and shown to the human before reaching the game (DEC-004): player refinement and attack/dodge effects; NPCs with unique outfits, portraits, idle and interaction animations; enemies (skeleton warriors, corrupted knights, shadow creatures, cursed archers, ancient guardians, magical enemies) with hurt animations; bosses with distinctive silhouettes, attack, damage and death animations and unique effects. Art only: gameplay systems stay independent.
- **Completion criteria:** Every library item approved by the human and applied to `Assets/Art/Sprites/`; existing tags, frame layouts and pivots preserved; EditMode suite passes.
- **Dependencies:** M10.8

#### M10.10 — Weapons & Equipment Library (Sequence 5)
- **Status:** done (human approved 2026-11-30; all 10 items applied via Aseprite MCP, EditMode 96/96; tracker `docs/art/sequence5/items/Items_Library.md`)
- **Objective:** Sequence 5 weapons, armor, relic, and consumable icon library (`16×16` on palette v2, top-left key light, `#120c1c` 1px outline) drawn in Aseprite via AI Artist MCP and shown to the human before reaching `Assets/Art/Sprites/Items/` (DEC-004). Art only; gameplay systems stay independent.
- **Completion criteria:** All 10 library items (6 weapons, 4 armor/relic/consumable) approved by the human, validated clean, applied to `Assets/Art/Sprites/Items/`, verified by `ArtPipelineTests` (`ItemsAseprite_ImportAtSpec`) and full EditMode suite passing.
- **Dependencies:** M10.9

#### M10.11 — UI Library (Sequence 5)
- **Status:** done (human approved 2026-11-30; all 10 UI assets applied via Aseprite MCP, EditMode 97/97; tracker `docs/art/sequence5/ui/UI_Library.md`)
- **Objective:** Sequence 5 dark-gothic UI icon and menu chrome library (6 status/currency icons `16×16`, 9-sliceable `32×32` menu panel, `24×24` inventory slots, `16×16` settings gear on palette v2) drawn in Aseprite via AI Artist MCP and shown to the human before reaching `Assets/Art/Sprites/UI/` (DEC-004). Existing HUD/touch sprites untouched.
- **Completion criteria:** All 10 UI assets approved by the human, validated clean, applied to `Assets/Art/Sprites/UI/`, verified by `ArtPipelineTests` (`UILibraryAseprite_ImportAtSpec`) and full EditMode suite passing.
- **Dependencies:** M10.10

### M11 — Main Menu, Opening Story & Playable Game Loop
- **Status:** done (2026-11-30; all children M11.1–M11.4 done, EditMode 109/109, Hub & GameScene PlayMode green)
- **Objective:** Connect the built systems and art into a complete playable dark-fantasy roguelite story loop: Main Menu → Opening Story Cutscene → The Last Haven Hub (live dialogue + portal) → GameScene Expedition (waves, upgrade cards, boss, victory/defeat return to hub).
- **Children:** M11.1–M11.4
- **Done when:** All M11 children are `done`, EditMode + PlayMode pass, and an Android APK boots from Main Menu through the full loop.
- **Systems:** [[UI]], [[Story]], [[Roguelite]], [[Dungeon]], [[Art]]

#### M11.1 — Main Menu Scene & Title/Button Sprites
- **Status:** done (2026-11-30; EditMode 103/103)
- **Objective:** Draw `TitleCrest.aseprite` (64×48) and `MenuButtonFrame.aseprite` (48×16) on Palette v2 via Aseprite MCP; build `Assets/Scenes/MainMenu.unity` (`MainMenuController`: New Journey, Continue gated on save, Quit) at Build Index 0.
- **Completion criteria:** Sprites validated clean and imported at spec; `MainMenu.unity` builds and passes `MainMenuTests` + full EditMode suite; committed.
- **Dependencies:** M10.11

#### M11.2 — Opening Story Cutscene & On-Screen Dialogue UI
- **Status:** done (2026-11-30; EditMode 105/105)
- **Objective:** Build reusable `DialogueUIView` (`DialogueBox.aseprite`, speaker portrait, typewriter text, choice buttons) bound to `DialogueRunner`; build `Intro_Awakening.asset` + `Assets/Scenes/IntroCutscene.unity` (`IntroCutsceneController` with Skip → `LastHavenHub`).
- **Completion criteria:** `DialogueUITests` + full EditMode suite pass; committed.
- **Dependencies:** M11.1

#### M11.3 — Live Hub Loop (Elder Dialogue, Portal Transition, Quest Banner)
- **Status:** done (2026-11-30; EditMode 107/107 + Hub PlayMode green)
- **Objective:** Wire `DialogueUIView`, `QuestObjectiveBannerUI`, and `ExpeditionPortalTrigger` (loads `GameScene`) into `LastHavenHub.unity`.
- **Completion criteria:** `HubLoopTests`, `LastHavenHubTests`, `LastHavenHub` PlayMode, and full EditMode suite pass; committed.
- **Dependencies:** M11.2

#### M11.4 — Live Expedition Loop, Upgrade Cards UI & Return-to-Hub Flow
- **Status:** done (2026-11-30; EditMode 109/109 + GameScene PlayMode green)
- **Objective:** Wire `ExpeditionManager`, `DungeonRoomManager`, `RoomEncounterController`, `EnemyPool`, `UpgradeSelectionUIView`, and `ExpeditionEndUIView` into `GameScene.unity`; build & verify updated Android APK.
- **Completion criteria:** `GameSceneLoopTests`, `DungeonArenaTests`, `GameScene` PlayMode, full EditMode suite, and `verify_android_build.ps1` pass; committed.
- **Dependencies:** M11.3
