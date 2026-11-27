# Audio

## Purpose
Sound effects, ambience, and music.

## Status
`complete`

## Responsibilities
- SFX triggers
- Music and ambience

## Dependencies
- none

## Runtime References
- Assembly: `Assets/Scripts/Audio/EternalEchoes.Audio.asmdef`
- Pooled Playback & Cues: `SoundCueSO.cs`, `AudioPoolPlayer.cs`
- Prefab: `Assets/Prefabs/Audio/AudioPoolPlayer.prefab`

## Invariants
- SFX playback uses pre-allocated pooled `AudioSource`s (`AudioPoolPlayer`) — zero runtime `AddComponent` churn

## Notes
- Category: presentation

## Future Changes
- _TBD_
