# Backlog

Durable ad-hoc queue for non-milestone work (bugs, ideas). AI-owned. See `AGENTS.md` → Ownership.
**Do not duplicate milestone criteria here.** Planned milestones live strictly in `50_ROADMAP.md`.

**Columns:** Todo | Done | Icebox | Rejected  
**In-progress work lives only in** `brain/20_PROGRESS.yaml` → `working_on` — not here.

**Item format:** `- [TASK-001] Description` optional `(ref: DEC-003)`

---

## Todo

<!-- Queued work not yet started -->
- [TASK-001] Source/compose SFX and music for existing SoundCueSOs (Audio folders empty; outside M9)
- [TASK-003] Per-area room theming: GameScene always paints CastleTiles; swap to SanctumTiles (already built under Assets/Art/Tilemaps/SanctumTiles) when the Sunken Sanctum layout runs (ref: M9.4)
- [TASK-005] Sequence 5 region gap: dedicated boss arenas for the Crypt, Forest, Cathedral and Throne biomes (today the origin encounter space stands in) (ref: M10.5-M10.8)
- [TASK-006] Sequence 5 region gaps: Weeping Forest abandoned camps and Hollow Crypt magical-seal props were asked for in the prompt but not built (ref: M10.5, M10.6)
- [TASK-008] Exterior biomes: fade tree crowns when the player is behind them (Kingdom, Weeping Forest hide the player completely) (ref: M10.4, M10.6)

## Done

<!-- Completed items -->
- [TASK-002] Play enemy Death clips: EnemyLifecycle.HandleDied now delays PlayMode deactivation by 0.5s so Death clips play without breaking pooling (2026-11-30)
- [TASK-004] Build dialogue and upgrade-choice UI views: DialogueUIView and UpgradeSelectionUIView built and wired in IntroCutscene, LastHavenHub, and GameScene (M11.2, M11.4, 2026-11-30)
- [TASK-007] Play enemy Hurt / boss Damage tags on hit: EnemyAnimator subscribes to HealthComponent.OnDamaged and EnemyArt.ApplyToPrefabs refreshed all 5 controllers (2026-11-30)

## Icebox

<!-- Deferred, not rejected -->

## Rejected

<!-- Explicitly rejected ideas -->
