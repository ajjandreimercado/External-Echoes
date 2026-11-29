# Sequence 5: Character and Enemy Library (complete)

All art in this library is drawn in Aseprite through the AI Artist MCP. Under DEC-004, you see each change as an image before it reaches the game.

## Audit of existing character art (2026-11-29)

| Asset | Size | Frames | Tags |
|---|---|---|---|
| Hero | 32x32 | 45 | 16 tags: idle, walk, attack, dodge and hurt in 3 directions, plus death |
| Elder Veylan (NPC) | 32x32 | 2 | Idle |
| Skeleton Sentinel, Shadow Stalker, Void Acolyte | 32x32 | 12 | Idle, Move, Attack, Death (no hurt) |
| Ruined Warden, Abyssal Sovereign (bosses) | 48x48 | 12 | Idle, Move, Attack, Death (no damage) |

## Player

**Faction colours for the Hero's effects. Approved and applied 2026-11-29.**
- **Problem:** the style guide's faction rule is that player effects are spectral cyan and gold, and enemy effects are violet and red. The Hero's sword arcs (frames 20, 23 and 26) and dodge afterimage (frames 29, 32 and 35) were violet, so they read as enemy magic.
- **Change:** violet was replaced with the cyan ramp in those six frames only: `#9a5fd6`→`#23799a`, `#c48ef0`→`#52c7e0`, `#ecd2ff`→`#c4f3fb` (arcs), and `#4a2a7a`→`#23799a` (afterimage). No body pixel used those colours.
- **Kept:** size, pivot, frame count, tags and timings are all unchanged.
- **Before and after:** [Hero_FactionFX_before_after.png](Hero_FactionFX_before_after.png).
- **Checks:**
  - Aseprite lint: clean.
  - The game file matches the approved preview frame for frame, with 0 violet pixels left.
  - Unity reimported it, and EditMode passes 95/95.
- **Files:**
  - The game file is `Assets/Art/Sprites/Characters/Hero.aseprite`.
  - The preview copy is `ArtSource/Characters/Hero_preview.aseprite`.
  - The pre-change original is in git history.

## Enemies and bosses

The existing attack frames were nearly identical to idle. Each enemy gets a real three-beat attack (wind-up, strike with an enemy-faction violet/red smear, recover). Regular enemies get a 2-frame **Hurt** tag and bosses a 2-frame **Damage** tag, appended as frames 13–14.
- **Kept:** existing tags and frames, feet rows, pivots and the death dissolves.
- **Tag fix:** Death is reset to frames 10–12 after the frames are appended. Aseprite stretches it otherwise.
- **How the frames are made:** scripts in `ArtSource/Characters/tools/` (`enemy_frames.py` helpers plus one script per enemy) cut the weapon out of the idle frame, move it, re-close the outlines and drop orphan pixels. The grids are then drawn into the sprite through the Aseprite MCP.

| Enemy | Status | Attack | Hurt / Damage |
|---|---|---|---|
| Skeleton Sentinel | **Applied 2026-11-29** (approved) | Sword raised behind the skull, lunge with a red-violet arc, recovery | Skull knocked back, eye flares, bone chips |
| Shadow Stalker | **Applied 2026-11-29** (approved) | Crouch with the eye flaring white, pounce with a three-claw rake, settle | Recoil shedding shadow wisps |
| Void Acolyte | **Applied 2026-11-29** (approved) | Staff raised as the orb gathers a halo, cast burst with red sparks, lower | Recoil, eyes flare red |
| Ruined Warden (boss) | **Applied 2026-11-29** (approved) | Sword overhead, cleave with an arc and ground sparks, recovery | Recoil, visor flares red, armour chips |
| Abyssal Sovereign (boss) | **Applied 2026-11-29** (approved) | Scythe drawn back as the chest orb flares, sweeping arc, recovery | Eyes and orb blaze, void tearing loose |

- **Applied:** all five game files in `Assets/Art/Sprites/Enemies/` match their approved previews frame for frame, and EditMode passes 95/95. **Previews:** `ArtSource/Characters/<Enemy>_preview.aseprite`. Before/after sheets: [SkeletonSentinel_before_after.png](SkeletonSentinel_before_after.png), [Enemies_Bosses_before_after.png](Enemies_Bosses_before_after.png).
- **Lint:** the only findings are the original death-dissolve motes in frames 10–12, which are intentional and untouched.
- **Not in play yet:** Hurt and Damage won't show until `EnemyAnimator` plays them. That's a small presentation change, not done here.
- **Boss presence redraw (Applied 2026-11-30, approved):** Both bosses redrawn at full 48×48 presence (Ruined Warden 47px tall, Abyssal Sovereign 46px tall; `ArtSource/Characters/tools/boss_redraw.py`, before/after [Bosses_redraw_before_after.png](Bosses_redraw_before_after.png)) and saved over `Assets/Art/Sprites/Enemies/RuinedWarden.aseprite` and `AbyssalSovereign.aseprite` via Aseprite MCP; EditMode passes 95/95.

- **New enemies (art only, 32×32, 14 frames):**
  - **Corrupted Knight** — **Applied 2026-11-30** (approved): `Assets/Art/Sprites/Enemies/CorruptedKnight.aseprite` (preview [CorruptedKnight_preview.png](CorruptedKnight_preview.png)).
  - **Cursed Archer** — **Applied 2026-11-30** (approved): `Assets/Art/Sprites/Enemies/CursedArcher.aseprite` (preview [CursedArcher_preview.png](CursedArcher_preview.png)).
  - **Ancient Guardian** — **Applied 2026-11-30** (approved): `Assets/Art/Sprites/Enemies/AncientGuardian.aseprite` (preview [AncientGuardian_preview.png](AncientGuardian_preview.png)).

## NPCs (32×32 Idle + Talk, 24×24 Portraits)

- **Elder Veylan** — **Applied 2026-11-30** (approved): `Assets/Art/Sprites/Characters/ElderVeylan.aseprite` (6 frames: `Idle 1–2`, `Talk 3–6`, ally cyan-gold staff crystal) + `Assets/Art/Sprites/UI/ElderVeylanPortrait.aseprite` (preview [ElderVeylan_preview.png](ElderVeylan_preview.png)).
- **Haven Blacksmith** — **Applied 2026-11-30** (approved): `Assets/Art/Sprites/Characters/HavenBlacksmith.aseprite` (6 frames: `Idle 1–2`, `Talk 3–6`) + `Assets/Art/Sprites/UI/HavenBlacksmithPortrait.aseprite` (preview [HavenBlacksmith_preview.png](HavenBlacksmith_preview.png)).
- **Memory Archivist** — **Applied 2026-11-30** (approved): `Assets/Art/Sprites/Characters/MemoryArchivist.aseprite` (6 frames: `Idle 1–2`, `Talk 3–6`) + `Assets/Art/Sprites/UI/MemoryArchivistPortrait.aseprite` (preview [MemoryArchivist_preview.png](MemoryArchivist_preview.png)).

## Player Attack & Dodge Effects (Applied 2026-11-30, approved)

- **Faction colours:** strictly player-faction spectral cyan (`#23799a`, `#52c7e0`, `#c4f3fb`) + gold (`#c2a05a`, `#f2c14e`, `#fff0a8`) on palette v2.
- `Assets/Art/Sprites/Effects/PlayerSlashArc.aseprite` (32×32, 4 frames, tag `Slash`)
- `Assets/Art/Sprites/Effects/PlayerHitSpark.aseprite` (16×16, 4 frames, tag `HitSpark`)
- `Assets/Art/Sprites/Effects/PlayerDodgeTrail.aseprite` (32×32, 4 frames, tag `DodgeTrail`)
- **Preview:** [PlayerFX_preview.png](PlayerFX_preview.png) (`ArtSource/Characters/tools/player_fx.py`).

## Optional follow-ups (code / outside M10.9 art-only scope)

- Wire `EnemyAnimator` to play `Hurt`/`Damage` on hit.
- Wire `HavenBlacksmith`, `MemoryArchivist`, NPC portraits, and the 3 new enemy prefabs when gameplay integration is requested.
