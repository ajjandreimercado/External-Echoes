# Dungeon

## Purpose
Procedural arrangement of dungeon rooms and encounters per expedition.

## Status
`in_progress`

## Responsibilities
- Randomized room arrangement
- Encounter rooms, treasure rooms, boss rooms
- Room clear / progression flow

## Dependencies
- [[Enemies]]

## Runtime References
- Assembly: `Assets/Scripts/Dungeon/EternalEchoes.Dungeon.asmdef`
- Pooling & Encounters: `EnemyPool.cs`, `EncounterConfigSO.cs`, `RoomEncounterController.cs`
- Procedural Flow: `RoomType.cs`, `DungeonLayoutConfigSO.cs`, `DungeonRunGenerator.cs`, `DungeonRoomManager.cs`
- Assets: `Assets/ScriptableObjects/Dungeon/StarterEncounter.asset`, `RuinedWardenEncounter.asset`, `RuinedKingdomLayout.asset`, `SunkenSanctumEncounter.asset`, `AbyssalSovereignEncounter.asset`, `SunkenSanctumLayout.asset`, `Assets/ScriptableObjects/Events/RoomClearedEvent.asset`

## Invariants
- Enemies are spawned/reused through `EnemyPool` (`EnemyLifecycle.ResetEnemy()`) — zero runtime `Instantiate`/`Destroy` churn during encounters

## Notes
- Category: gameplay

## Future Changes
- _TBD_
