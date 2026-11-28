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
| DEC-007 | accepted | 2026-11-29 | Sequence 2 visual standards and palette v2 (62 colours) |
| DEC-006 | accepted | 2026-11-28 | M9 runs autonomously; art approval moves to end-of-milestone review |
| DEC-005 | accepted | 2026-11-28 | HD-2D / 2.5D pixel-art JRPG art direction |
| DEC-004 | accepted | 2026-11-28 | AI-drawn Aseprite pixel art is final art; concept key art is the visual target |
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

### DEC-007: Sequence 2 visual standards and palette v2 (62 colours)
- **Status:** accepted
- **Date:** 2026-11-29
- **Reason:** Human approved the Sequence 2 art direction (2026-11-29) and asked for Sequence 3 production.
- **Impact:** `docs/art/sequence2/Sequence2_StyleGuide.md` is the art standard (materials, value plan, outline rules, depth layers, acceptance criteria). Palette v2 = indices 1–32 frozen + 33–62 appended (`docs/art/sequence2/EternalEchoes_Palette_v2.gpl`); existing sprites unaffected. Environment work uses PNG sheets exported from layered Aseprite sources in `ArtSource/Dungeon/` (outside `Assets/`), sliced by `DungeonArtSetup`. Light-level proposal (biome globals) still to be confirmed on device. Extends DEC-005.
- **Supersedes:** none

### DEC-006: M9 runs autonomously; art approval moves to end-of-milestone review
- **Status:** accepted
- **Date:** 2026-11-28
- **Reason:** Human asked (2026-11-28) to "automatically do all of the M9 milestones" after approving the palette, hero design, idle and walk.
- **Impact:** Agents run M9.2–M9.6 without pausing for per-asset approval (relaxes DEC-004's per-asset gate and DEC-003's per-phase confirmation for M9 only). Every finished asset is still sent to the human as an image as it lands; the human reviews the whole set at M9.6 sign-off, and rejected art gets a revision pass. Other milestones keep DEC-003.
- **Supersedes:** none

### DEC-005: HD-2D / 2.5D pixel-art JRPG art direction
- **Status:** accepted
- **Date:** 2026-11-28
- **Reason:** Human set the art direction (2026-11-28): hand-pixelled chibi JRPG sprites shown with modern 2.5D depth, lighting and atmosphere, in the spirit of HD-2D games (inspiration only, nothing copied). Master palette approved the same day.
- **Impact:** Sprites stay fully 2D, on the approved palette, with one shared perspective (3/4 top-down), outline treatment and light direction. Depth comes from presentation inside URP 2D (keeps DEC-001): 2D lights, separate ground shadows, layered Tilemaps, light post-processing (bloom, vignette). No 3D geometry, 3D models or painted HD characters. Post effects stay inside the mobile performance budget. Rules live in [[Art]]. Extends DEC-004.
- **Supersedes:** none

### DEC-004: AI-drawn Aseprite pixel art is final art; concept key art is the visual target
- **Status:** accepted
- **Date:** 2026-11-28
- **Reason:** Human approved (2026-11-28) that sprites drawn by Claude live in Aseprite via the Aseprite AI Artist plugin count as final art, and supplied the concept sheet as the art direction. No AI image generators produce final assets.
- **Impact:** Replaces the "AI art is concept-only" constraint in [[00_PROJECT]]. All M9 art is drawn in Aseprite (source `.aseprite` kept in repo), matched to `brain/references/concept-key-art.webp`, reviewed by the human per asset, exported as PNG sheets into `Assets/Art/Sprites`. Primary tool: Aseprite AI Artist (live); pixel-plugin is secondary.
- **Supersedes:** none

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
