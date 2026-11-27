# Movement

## Purpose
Player 8-directional movement, dodge, and top-down camera follow.

## Status
`in_progress`

## Responsibilities
- 8-directional movement
- Idle/walk/run animation states
- Dodge with temporary invulnerability
- Camera follow

## Dependencies
- [[Input]]

## Runtime References
- Assembly: `Assets/Scripts/Movement/EternalEchoes.Movement.asmdef`
- Stats SO: `Assets/Scripts/Movement/PlayerStatsSO.cs` & `Assets/ScriptableObjects/Variables/PlayerStats.asset`
- Player Movement: `Assets/Scripts/Movement/PlayerMovement.cs` on `Assets/Prefabs/Player/Player.prefab`
- Camera Follow: `Assets/Scripts/Movement/PixelPerfectCameraFollow.cs` on `Main Camera` in `Assets/Scenes/GameScene.unity`
- Temporary Visual: `Assets/Art/Sprites/Characters/PlayerPlaceholder.png` ([PLACEHOLDER] 16×16 sprite) & `Assets/Art/Sprites/Characters/PlayerSheetPlaceholder.png` ([PLACEHOLDER] 6-frame sheet)
- Animation: `Assets/Scripts/Movement/PlayerAnimator.cs`, `Assets/Art/Animations/Player/PlayerAnimatorController.controller` (6 states: `Idle`, `Walk`, `Attack`, `Dodge`, `Hurt`, `Dead`)

## Invariants
- Diagonal movement input is clamped (`Vector2.ClampMagnitude(input, 1f)`) so diagonal speed never exceeds cardinal speed
- Camera follow snaps to the 16-PPU pixel grid in `LateUpdate` to prevent sub-pixel shimmer

## Notes
- Category: gameplay

## Future Changes
- _TBD_
