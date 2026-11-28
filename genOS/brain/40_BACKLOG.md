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
- [TASK-002] Play enemy Death clips: EnemyLifecycle.HandleDied deactivates the pooled enemy at once, so the drawn Death tag never shows; delay deactivation by the clip length without breaking pooling (ref: M9.3)
- [TASK-003] Per-area room theming: GameScene always paints CastleTiles; swap to SanctumTiles (already built under Assets/Art/Tilemaps/SanctumTiles) when the Sunken Sanctum layout runs (ref: M9.4)
- [TASK-004] Build dialogue and upgrade-choice UI views: DialogueRunner and UpgradeSelector have no on-screen view yet; frame art is ready (Assets/Art/Sprites/UI/DialogueBox.aseprite, UpgradeCard.aseprite) (ref: M9.5)

## Done

<!-- Completed items -->

## Icebox

<!-- Deferred, not rejected -->

## Rejected

<!-- Explicitly rejected ideas -->
