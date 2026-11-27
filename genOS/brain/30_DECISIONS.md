# Decisions

Authoritative decision log. AI records entries; humans approve intent-affecting decisions.
See `AGENTS.md` → Ownership.

Record a decision when intent, architecture, or constraints change in a way future agents cannot infer from runtime environment or source code.

**ID format:** `DEC-001`, `DEC-002`, …  
**Status:** `proposed` | `accepted` | `superseded` | `rejected`

Do not duplicate implementation details. Link to systems or runtime paths when useful.
Keep the Index in sync with entries below. Do not leave blank placeholder rows.

---

## Index

| ID | Status | Date | Title |
|----|--------|------|-------|
| DEC-003 | accepted | 2026-11-27 | Phased, one-task-at-a-time development |
| DEC-002 | accepted | 2026-11-27 | Architecture: ScriptableObject content, logic/UI split, persistent vs run save data |
| DEC-001 | accepted | 2026-11-27 | Stack: Unity 6 LTS, URP 2D, C#, Input System, Android first |

---

## Template

```markdown
### DEC-XXX: Title
- **Status:** proposed
- **Date:** YYYY-MM-DD
- **Reason:**
- **Impact:**
- **Supersedes:** none
```

---

## Decisions

<!-- Entries go below. Newest first preferred. -->

### DEC-003: Phased, one-task-at-a-time development
- **Status:** accepted
- **Date:** 2026-11-27
- **Reason:** Solo developer with AI assistance; avoid generating the whole game at once.
- **Impact:** Roadmap phases M1–M8 run in order; each feature is tested before moving on; human confirms before each new phase. Code deliveries state filename, folder, full source, components, Inspector setup, test steps, expected result.
- **Supersedes:** none

### DEC-002: Architecture: ScriptableObject content, logic/UI split, persistent vs run save data
- **Status:** accepted
- **Date:** 2026-11-27
- **Reason:** Maintainability and PC port without rewriting gameplay.
- **Impact:** Configurable content (items, abilities, enemies, dialogue, upgrades) lives in ScriptableObjects; gameplay logic never lives in UI scripts; no oversized manager classes; gameplay reads Input System actions, never devices; [[SaveSystem]] keeps persistent and run data separate.
- **Supersedes:** none

### DEC-001: Stack: Unity 6 LTS, URP 2D, C#, Input System, Android first
- **Status:** accepted
- **Date:** 2026-11-27
- **Reason:** Human-specified technical requirements.
- **Impact:** Unity 6 LTS + URP 2D Renderer, top-down landscape, Unity Input System, offline single-player, Android first then Windows PC. Art is custom 16-bit pixel art refined in Aseprite. Minimal third-party dependencies.
- **Supersedes:** none
