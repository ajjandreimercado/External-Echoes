# Roguelite

## Purpose
Run lifecycle: expedition start/reset, rewards, and temporary run upgrades.

## Status
`in_progress`

## Responsibilities
- Expedition start, death and reset
- Random upgrade selection
- Temporary run-specific upgrades and run currency

## Dependencies
- [[Dungeon]]
- [[SaveSystem]]

## Runtime References
- Assembly: `Assets/Scripts/Roguelite/EternalEchoes.Roguelite.asmdef`
- Temporary Upgrades: `RunUpgradeSO.cs`, `UpgradeSelector.cs`, `RunUpgradeTracker.cs`
- Expedition Lifecycle: `ExpeditionManager.cs`, `Assets/ScriptableObjects/Variables/RunCurrency.asset`
- Starter Assets: `Assets/ScriptableObjects/Upgrades/` (`EchoingEdge`, `PhantomStride`, `IronResolve`, `EndlessBreath`, `SovereignFury`, `AbyssalWard`)

## Invariants
- Run state is discarded on expedition end
- only persistent data survives

## Notes
- Category: gameplay

## Future Changes
- _TBD_
