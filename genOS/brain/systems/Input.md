# Input

## Purpose
Abstracts player input via Unity Input System so touch (Android) and keyboard/mouse (PC later) drive the same gameplay.

## Status
`unstarted`

## Responsibilities
- Input actions asset and action maps
- Virtual joystick / on-screen buttons for touch
- Optional auto-aim hook

## Dependencies
- none

## Runtime References
- _TBD_ (no Unity project yet)

## Invariants
- Gameplay code never reads device input directly — only input actions
- No keyboard-dependent gameplay

## Notes
- Category: core

## Future Changes
- _TBD_
