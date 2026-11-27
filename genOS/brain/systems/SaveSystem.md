# SaveSystem

## Purpose
Reliable local offline persistence with persistent data separated from run data.

## Status
`in_progress`

## Responsibilities
- Persistent data: story progress, memories, permanent upgrades, unlocks, NPC/quest flags, settings
- Temporary data: health, dungeon progress, temp upgrades, run currency, encounter state

## Dependencies
- none

## Runtime References
- Assembly: `Assets/Scripts/SaveSystem/EternalEchoes.SaveSystem.asmdef`
- Storage & Schema: `PersistentSaveData.cs`, `JsonSaveStorage.cs` (`Application.persistentDataPath/eternal_echoes_save.json`)

## Invariants
- Persistent and temporary (run) data are stored and reset separately
- Saves are local and offline

## Notes
- Category: data

## Future Changes
- _TBD_
