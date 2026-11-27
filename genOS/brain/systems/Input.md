# Input

## Purpose
Abstracts player input via Unity Input System so touch (Android) and keyboard/mouse (PC later) drive the same gameplay.

## Status
`in_progress`

## Responsibilities
- Input actions asset and action maps
- Virtual joystick / on-screen buttons for touch
- Optional auto-aim hook

## Dependencies
- none

## Runtime References
- Active Input Handling: `activeInputHandler: 1` (Unity Input System Package `com.unity.inputsystem@1.20.1`) in `ProjectSettings/ProjectSettings.asset`
- Input Actions Asset: `Assets/Settings/GameInputActions.inputactions`
- Generated C# Wrapper: `Assets/Scripts/Core/GameInputActions.cs` (`EternalEchoes.Core.GameInputActions`, implementing `IPlayerActions` and `IUIActions`)
- Input Reader SO: `Assets/Scripts/Core/InputReader.cs` & `Assets/ScriptableObjects/Core/InputReader.asset`
- Action Maps:
  - `Player`: `Move` (Vector2), `Attack` (Button), `Dodge` (Button), `Skill` (Button), `Pause` (Button)
  - `UI`: `Navigate` (Vector2), `Submit` (Button), `Cancel` (Button), `Point` (Vector2), `Click` (Button)
- Control Schemes: `Keyboard&Mouse`, `Gamepad`, `Touch`

## Invariants
- Gameplay code never reads device input directly — only input actions
- No keyboard-dependent gameplay

## Notes
- Category: core

## Future Changes
- _TBD_
