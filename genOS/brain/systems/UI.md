# UI

## Purpose
Responsive landscape UI and HUD; presentation only.

## Status
`complete`

## Responsibilities
- HUD (health, energy, currency, minimap, quest)
- Touch controls layout and adjustable UI scaling
- Menus: pause, upgrade selection, dialogue, hub screens

## Dependencies
- [[Input]]

## Runtime References
- Assembly: `Assets/Scripts/UI/EternalEchoes.UI.asmdef`
- HUD & Mobile Polish: `ResourceBarUI.cs`, `SafeAreaFitter.cs`, `PauseMenuController.cs`
- Mobile HUD & Touch Controls Prefab: `Assets/Prefabs/UI/PlayerHUDCanvas.prefab` (instantiated in `Assets/Scenes/GameScene.unity`)
  - `CanvasScaler`: 1280×720 ScaleWithScreenSize (`matchWidthOrHeight = 0.5`)
  - Virtual Joystick (`OnScreenStick` → `<Gamepad>/leftStick`)
  - Touch Action Buttons (`OnScreenButton` → `buttonWest` Attack, `buttonSouth` Dodge, `buttonNorth` Skill, `start` Pause)
  - Health & Stamina Bars bound to `PlayerCurrentHealth/MaxHealth` and `PlayerCurrentStamina/MaxStamina` `FloatVariable` SOs

## Invariants
- UI presents state
- gameplay logic does not live in UI scripts

## Notes
- Category: presentation

## Future Changes
- _TBD_
