# Project

Authoritative file for project intent. See `AGENTS.md` → Ownership.

**Ownership:** Humans own vision and intent. AI may reorganize, summarize, clarify, and maintain this document. AI must never change intent without explicit human approval.

Fill sections when decided. Use `_TBD_` until then. `_TBD_` means unknown — do not invent content.

---

## Vision

**Eternal Echoes** — an original, polished, story-driven dark fantasy 2D roguelite RPG ("A Roguelite Story Adventure").

The player controls a mysterious warrior exploring the ruins of a fallen kingdom trapped in a repeating cycle. Each expedition reveals forgotten memories, introduces mysterious characters, uncovers secrets, and brings the player closer to understanding the kingdom's destruction. Death resets the current expedition but preserves story discoveries and permanent progression.

Pillars:
- Roguelite replayability
- Meaningful story progression woven into exploration and gameplay (not cutscene-only)
- Real-time action combat
- Procedurally arranged dungeon encounters
- Character development
- Exploration and environmental storytelling
- Multiple endings

Treat as a real game production, not a tutorial prototype.

## Research Goal

Not applicable (commercial-quality game project).

## Scope

**In scope:**
- Player: 8-directional movement; idle/walk/run/attack animations; melee attack; dodge with i-frames; health + stamina/energy; skill abilities; damage feedback; death/respawn.
- Combat: enemy health/damage, hit detection, attack cooldowns, targeting, knockback, enemy behavior states, boss health and attack patterns.
- Enemies: extensible architecture — melee, ranged, fast, elite, bosses.
- Roguelite: randomized room arrangements, encounters, treasure rooms, random upgrade selection, temporary run upgrades, permanent upgrades, unlockable equipment, death/expedition reset.
- Story: NPC dialogue, dialogue choices, story flags, quests, collectible memories, environmental storytelling, character storylines, multiple endings.
- Hub ("The Last Haven"): talk to NPCs, permanent upgrades, view memories, unlock weapons, start expeditions, kingdom lore.
- Save: reliable local offline saving; persistent data separated from run data.
- Mobile: landscape touch controls (left joystick, attack, dodge, skills, pause), responsive/adjustable UI scaling, optional auto-aim.

**Out of scope (for now):** online/multiplayer features, PC release (future), third-party dependencies that aren't necessary.

## Target Environment & Stack

- Engine: Unity 6 LTS, C#
- Rendering: Universal Render Pipeline (2D Renderer)
- Camera: top-down, landscape orientation
- Input: Unity Input System
- Platform: Android first; Windows PC later (keyboard + mouse without rewriting gameplay systems)
- Art: custom 16-bit pixel art drawn in Aseprite (sprite sheets, animations); visual target is `brain/references/concept-key-art.webp`
- Tools: Aseprite (sprite art), Visual Studio (code), Git (version control)

## Core User Workflow / Domain Loop

Hub (The Last Haven: NPCs, permanent upgrades, memories, equipment) → start expedition → clear procedurally arranged rooms (combat, treasure, story finds) → choose upgrades between encounters → face mini-boss/boss → die or complete → return to hub keeping story discoveries + permanent progression → story advances, repeat.

## Constraints

- Solo developer with AI assistance; incremental development, one task at a time.
- Mobile-first performance from day one (object pooling, optimized sprite rendering, battery-friendly).
- No keyboard-dependent gameplay; large touch-friendly UI.
- Modular, maintainable architecture: ScriptableObjects for configurable content, gameplay logic separated from UI, no oversized manager classes.
- No deprecated Unity APIs; avoid unnecessary packages.
- Visual direction: HD-2D / 2.5D pixel-art JRPG (DEC-005): chibi hand-pixelled sprites with modern depth, lighting and atmosphere; dark fantasy palette (purple, blue, violet, muted gold), atmospheric lighting, distinct silhouettes, consistent sprite dimensions, readable on mobile.
- Final art is pixel art drawn by AI inside Aseprite (Aseprite AI Artist plugin), matched to the approved concept `brain/references/concept-key-art.webp`; the human approves each asset. Any remaining placeholder art must be explicitly labelled as temporary until replaced (DEC-004).
- Never claim untested functionality works; validate each feature before proceeding.
- Development follows phases in order (see roadmap); wait for human confirmation between phases.

## Success Criteria

A polished, original, offline-playable Android roguelite RPG with compelling storytelling, satisfying combat, replayable dungeon exploration, permanent progression, and custom pixel-art visuals.
