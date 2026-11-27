# Enemies

## Purpose
Extensible enemy architecture: melee, ranged, fast, elite, bosses with behavior states.

## Status
`in_progress`

## Responsibilities
- Enemy behavior states and targeting
- Enemy archetypes configured via ScriptableObjects
- Boss attack patterns
- Object pooling of enemies

## Dependencies
- [[Combat]]

## Runtime References
- Assembly: `Assets/Scripts/Enemies/EternalEchoes.Enemies.asmdef`
- Archetype SO: `Assets/Scripts/Enemies/EnemyStatsSO.cs`, `SkeletonSentinelStats.asset`, `RuinedWardenStats.asset`, `ShadowStalkerStats.asset`, `VoidAcolyteStats.asset`, `AbyssalSovereignStats.asset`
- AI & Prefab: `EnemyAI.cs`, `RangedEnemyAI.cs`, `EnemyProjectile.cs`, `EnemyLifecycle.cs`, `SkeletonSentinel.prefab`, `RuinedWarden.prefab`, `ShadowStalker.prefab`, `VoidAcolyte.prefab`, `AbyssalSovereign.prefab` ([PLACEHOLDER] sprites)
- Events: `Assets/ScriptableObjects/Events/EnemyDiedEvent.asset`, `MiniBossDiedEvent.asset`, `AbyssalSovereignDiedEvent.asset`
- Scene Encounter: `SkeletonSentinel_1`, `SkeletonSentinel_2` in `Assets/Scenes/GameScene.unity`
- Player Target Anchor: `Assets/ScriptableObjects/RuntimeSets/PlayerTransformSet.asset` (`TransformRuntimeSet`)

## Invariants
- Enemies locate the player solely through `TransformRuntimeSet` — never `GameObject.Find()` or static singletons
- Enemy tuning lives in `EnemyStatsSO` assets
- Ranged archetypes subclass `EnemyAI` (`RangedEnemyAI` overrides `HoldsRange`/`ExecuteAttack`) so `EnemyLifecycle`/`EnemyPool` work unchanged
- `EnemyProjectile` ignores its owner and anything with `EnemyAI`; each caster pools its own projectiles (instantiated on first shots, then reused)

## Notes
- Category: gameplay

## Future Changes
- _TBD_
