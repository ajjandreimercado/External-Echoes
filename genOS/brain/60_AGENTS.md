# AI Workforce

Authoritative source of truth for the project's AI workforce.
AI-maintained. See `integrations/agency_agents.md` for the selection protocol.

This file tracks which specialist agents (e.g., Agency Agents) are active, deferred, or removed for this project.

## Core Agents
- `unity-architect` (game-development/unity/unity-architect.md) — ScriptableObject-driven, decoupled, single-responsibility Unity architecture across all phases.
- `game-designer` (game-development/game-designer.md) — core loop, combat feel, roguelite balance.

## Milestone Agents
- `engineering-mobile-release-engineer` (engineering/engineering-mobile-release-engineer.md) — M1 Android build configuration and APK verification (M1.3, M1.8); reuse in M7.

## Optional Specialists
- `aseprite:*` plugin agents (animation-director, palette-smith, pixel-critic, rig-builder) — M9 art production in Aseprite (installed with the Aseprite AI Artist plugin).
- `technical-artist` (game-development/technical-artist.md) — M9 import pipeline and animation wiring. **Proposed promotion; not installed yet.**

## Deferred Agents
- `level-designer` (game-development/level-designer.md) — M4: room layouts, encounter pacing.
- `economy-designer` (game-development/economy-designer.md) — M4/M6: upgrade and currency balance.
- `narrative-designer` (game-development/narrative-designer.md) — M5: dialogue, memories, multiple endings.
- `game-audio-engineer` (game-development/game-audio-engineer.md) — M7: audio.
- `testing-performance-benchmarker` (testing/testing-performance-benchmarker.md) — M7: mobile performance and battery.

## Removed Agents
- Not adopted: multiplayer agents (offline single-player), Godot/Unreal/Roblox agents (Unity stack), `engineering-mobile-app-builder` (non-game apps), `unity-editor-tool-developer` and `unity-shader-graph-artist` (not needed yet).

## Workforce Rationale
Small roster to keep sessions lean for a solo developer: architecture + design as permanent anchors, one milestone specialist for M1's Android build work. Domain specialists are deferred to the milestone that needs them and promoted during `kickoff workforce`.

## Last Workforce Review
2026-11-27 — Day 0, M1 active (human approved the 3 installed agents).
