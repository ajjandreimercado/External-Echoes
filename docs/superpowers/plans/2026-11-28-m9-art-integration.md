# M9 — Art Integration Implementation Plan (detailed: M9.1)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking. Art steps use the `aseprite:*` skills (live mode) — call `preflight` first; never edit `.aseprite`/`.png` files on disk behind the open window.

**Goal:** Replace every placeholder with final Aseprite pixel art matching `genOS/brain/references/concept-key-art.webp` (DEC-004). This plan details **M9.1** only; M9.2–M9.6 get their own plans after the human confirms each (DEC-003).

**Architecture (key choice):** `com.unity.2d.aseprite` 5.0.3 is already installed. `.aseprite` files are saved **directly into `Assets/Art/Sprites/**`** and imported by the Aseprite Importer: sprites per frame, AnimationClips per Aseprite tag. No PNG export step, no hand-written slicing code, one source of truth. Setup scripts switch their `SpritePath` constants from `*Placeholder.png` to the `.aseprite` path as each asset lands (M9.2+).

**Tech Stack:** Unity 6 LTS (`6000.3.29f1`), C#, Aseprite 1.3.18 (`C:\Users\AJ_JAN\Desktop\bin\aseprite.exe`) via Aseprite AI Artist MCP, NUnit EditMode.

## Global Constraints

- Spec lives in `genOS/brain/systems/Art.md` (sizes, feet pivot, 16 PPU, palette, down/up/side rows). Do not restate it elsewhere.
- `unity-architect`: no magic strings — reuse `PlayerAnimator` hashes; `EditorUtility.SetDirty` when Editor scripts modify assets.
- `game-designer`: silhouette readability on a phone screen beats detail — check every sprite at 1× in `look` preview.
- `ponytail`: no new runtime code in M9.1; at most one small Editor helper if the importer cannot be configured by preset.
- Human approves each piece of art before it is wired in (DEC-004).
- Run tests: `Unity.exe -batchmode -nographics -quit -projectPath . -runTests -testPlatform EditMode -testResults Library/editmode_results.xml -logFile Library/editmode_tests.log` → 0 failures (baseline 57).

---

### Task 1: Master palette (human gate)

**Files:**
- Create: `Assets/Art/Source/EternalEchoes_Palette.aseprite` (palette-only doc, 16×16)

- [ ] **Step 1:** `preflight` (live) → `sprite_manage new` 16×16 indexed.
- [ ] **Step 2:** Use `aseprite:palette` (palette-smith agent) to sample the concept: ≤32 colours as hue-shifted ramps — night purples/violets, blue steel, muted gold/torch orange, bone/skin, scarf red, outline near-black purple.
- [ ] **Step 3:** Draw one swatch row per ramp; `look` preview; save.
- [ ] **Step 4:** Show the human the swatch + ramp list. **Stop until approved.**

### Task 2: Aseprite import defaults (TDD)

**Files:**
- Test: `Assets/Tests/EditMode/ArtPipelineTests.cs`
- Create (if needed): `Assets/Editor/AsepriteImportDefaults.cs` — an `AssetPostprocessor` that sets importer defaults for `.aseprite` under `Assets/Art/Sprites/` (16 PPU, point filter, uncompressed, pivot bottom-centre with 2px offset for `Characters/` and `Enemies/`).
- Fixture: `Assets/Art/Sprites/Characters/_PipelineFixture.aseprite` (32×32, 2 frames, tag `Idle`) — drawn in Aseprite, kept as the test fixture.

**Interfaces:** Consumes `UnityEditor.U2D.Aseprite.AsepriteImporter` — read its real property names in `Library/PackageCache/com.unity.2d.aseprite@*/Editor/` before writing code; do not guess.

- [ ] **Step 1: Write failing test** `ArtPipelineTests.CharacterAseprite_ImportsAtSpec`: load all `Sprite`s at the fixture path; assert count == 2, `pixelsPerUnit == 16`, `texture.filterMode == Point`, pivot (in pixels) == (16, 2); load `AnimationClip`s and assert one named containing `Idle` exists.
- [ ] **Step 2:** Run tests → expect the new test to FAIL (wrong pivot/PPU defaults).
- [ ] **Step 3:** Implement the smallest fix: prefer a Unity Preset in `Assets/Settings/` assigned via Preset Manager filter `Art/Sprites`; only if per-folder pivot can't be expressed that way, write `AsepriteImportDefaults.cs`.
- [ ] **Step 4:** Run tests → all pass (58).
- [ ] **Step 5:** Commit `feat(art): M9.1 aseprite import pipeline and palette`.

### Task 3: Record and close M9.1

- [ ] Update `Art.md` Runtime References (palette path, importer config location). Mark M9.1 `done`, M9.2 `active` in `50_ROADMAP.md`; set `current_milestone: M9.2` in `20_PROGRESS.yaml`. Only after human confirms.

---

## Outline of later children (each gets a detailed plan when it starts)

| ID | Core work | Test hook |
|---|---|---|
| M9.2 | Hero `Characters/Hero.aseprite`: tags `Idle_Down/Up/Side`, `Walk_*`, `Attack_*`, `Dodge_*`, `Hurt_*`, `Dead`. Rebuild `PlayerAnimationSetup` to put 1D/2D blend trees (MoveX/MoveY) on imported clips. | Each directional state = blend tree with 3 clips, >1 frame |
| M9.3 | 3 enemies (32px) + projectile (16px) + 2 bosses (48px); tags `Idle/Move/Attack/Death`; swap `SpritePath` constants. | Prefabs reference `.aseprite` sprites; existing enemy tests |
| M9.4 | 16px tilesets (`aseprite:tileset`) for Area 1, Sunken Sanctum, Last Haven; room setup paints floor/wall Tilemaps. | Room has non-empty floor + wall Tilemap |
| M9.5 | Elder, memory orb, portal, HUD frame/bars/buttons/joystick, upgrade cards, dialogue box. | HUD/MobileUI tests; touch sizes unchanged |
| M9.6 | Delete `*Placeholder.png`, full pass, Android APK. | Grep: zero placeholder references; APK builds |
