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
| M1 | — | active | Project Foundation |
| M1.1 | M1 | done | Install Unity 6 LTS + Android modules |
| M1.2 | M1 | active | Create Universal 2D (URP) project + Git |
| M1.3 | M1 | planned | Configure Android build settings |
| M1.4 | M1 | planned | Configure pixel-art rendering |
| M1.5 | M1 | planned | Organize project folders |
| M1.6 | M1 | planned | Configure Input System |
| M1.7 | M1 | planned | Create initial game scene |
| M1.8 | M1 | planned | Verify Android build |
| M2 | — | planned | Player |
| M3 | — | planned | Enemies |
| M4 | — | planned | Roguelite Loop |
| M5 | — | planned | Story |
| M6 | — | planned | Progression & Save |
| M7 | — | planned | Mobile Polish |
| M8 | — | planned | Content Expansion |

---

## Suggested sequence

Strictly M1 → M8 in order. One task at a time. Each phase requires human confirmation before the next begins ([[30_DECISIONS]] DEC-003).

---

## M1 — Project Foundation

- **Status:** active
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
- **Status:** active
- **Objective:** New project from the Universal 2D template; Git repository initialized with a Unity-appropriate `.gitignore`.
- **Completion criteria:** Project opens with the URP 2D Renderer active; first commit made.
- **Dependencies:** M1.1

### M1.3 — Configure Android build settings
- **Status:** planned
- **Objective:** Android platform active; landscape orientation; package name, minimum API level, IL2CPP + ARM64.
- **Completion criteria:** Settings applied and documented in [[ProjectFoundation]].
- **Dependencies:** M1.2

### M1.4 — Configure pixel-art rendering
- **Status:** planned
- **Objective:** Pixel Perfect Camera, sprite import preset (point filter, no compression, agreed PPU), reference resolution.
- **Completion criteria:** Test sprite renders crisp without shimmer at multiple aspect ratios.
- **Dependencies:** M1.2

### M1.5 — Organize project folders
- **Status:** planned
- **Objective:** Create the Assets/ folder structure from [[00_PROJECT]].
- **Completion criteria:** Folders exist and are committed.
- **Dependencies:** M1.2

### M1.6 — Configure Input System
- **Status:** planned
- **Objective:** Input System package active; base input actions asset (Move, Attack, Dodge, Skill, Pause) with Gamepad/Touch and Keyboard&Mouse schemes.
- **Completion criteria:** Active Input Handling = Input System; actions asset exists.
- **Dependencies:** M1.2

### M1.7 — Create initial game scene
- **Status:** planned
- **Objective:** Bootstrap/initial scene with camera configured for pixel art and a 2D global light.
- **Completion criteria:** Scene plays in Editor with zero console errors.
- **Dependencies:** M1.4, M1.6

### M1.8 — Verify Android build
- **Status:** planned
- **Objective:** Produce an APK and run it on a device or emulator.
- **Completion criteria:** App launches in landscape and shows the initial scene.
- **Dependencies:** M1.3, M1.7

---

## Future program milestones (stubs)

Children are defined when each phase becomes active.

### M2 — Player
- **Status:** planned
- **Objective:** Movement, camera, animations, combat, dodge, mobile controls.
- **Systems:** [[Movement]], [[Combat]], [[Input]], [[UI]]

### M3 — Enemies
- **Status:** planned
- **Objective:** Enemy AI, damage, health, combat feedback, first enemy encounter.
- **Systems:** [[Enemies]], [[Combat]]

### M4 — Roguelite Loop
- **Status:** planned
- **Objective:** Dungeon rooms, encounter generation, rewards, upgrade selection, first mini-boss.
- **Systems:** [[Dungeon]], [[Roguelite]]

### M5 — Story
- **Status:** planned
- **Objective:** Hub environment, NPC dialogue, memory collection, story flags, first narrative quest.
- **Systems:** [[Story]], [[Progression]]

### M6 — Progression & Save
- **Status:** planned
- **Objective:** Permanent upgrades, equipment, unlockables, save system.
- **Systems:** [[Progression]], [[SaveSystem]]

### M7 — Mobile Polish
- **Status:** planned
- **Objective:** Android builds, touch UI refinement, performance testing, audio, VFX, bug fixing.
- **Systems:** [[UI]], [[Audio]]

### M8 — Content Expansion
- **Status:** planned
- **Objective:** More dungeon areas, enemies, bosses, NPC storylines, multiple endings.
