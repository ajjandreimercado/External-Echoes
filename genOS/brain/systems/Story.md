# Story

## Purpose
Dialogue, choices, story flags, quests, memories, and endings integrated into gameplay.

## Status
`complete`

## Responsibilities
- NPC dialogue and dialogue choices
- Story flags and quest progression
- Collectible memories and environmental storytelling
- Character storylines and multiple endings

## Dependencies
- [[SaveSystem]]

## Runtime References
- Assembly: `Assets/Scripts/Story/EternalEchoes.Story.asmdef`
- Narrative State: `StoryStateTracker.cs` (`StoryStateData` `ExportState`/`ImportState`), `MemoryFragmentSO.cs`, `QuestDefinitionSO.cs`
- Dialogue Engine: `DialogueSequenceSO.cs`, `DialogueRunner.cs`, `DialogueInteractable.cs`
- Endings: `EndingDefinitionSO.cs`, `EndingEvaluator.cs`
- World Pickups & Hub: `MemoryPickup.cs`, `Assets/Prefabs/Dungeon/MemoryEchoPickup.prefab`, `Assets/Scenes/LastHavenHub.unity`
- Assets: `Assets/ScriptableObjects/Dialogue/Memory_FirstEcho.asset`, `Memory_SovereignFall.asset`, `Memory_HavenOath.asset`, `Elder_HavenGreeting.asset`, `Elder_FinaleDialogue.asset`, `Quest_FallenCrown.asset`, `Ending_CycleContinues.asset`, `Ending_CrownReclaimed.asset`, `Ending_EternalAwakening.asset`, `Assets/ScriptableObjects/Events/MemoryCollectedEvent.asset`

## Invariants
- Narrative is delivered through exploration and gameplay, not cutscenes only

## Notes
- Category: narrative

## Future Changes
- _TBD_
