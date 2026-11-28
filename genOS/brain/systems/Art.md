# Art

## Purpose
Own the visual spec and asset pipeline so every sprite drawn in Aseprite drops into Unity at the right size, pivot and palette, matching the approved concept.

## Status
`active`

## Responsibilities
- Art spec: sizes, pivots, palette, frame layout, naming.
- Aseprite source files (imported directly by the Aseprite Importer; tags become AnimationClips).
- Sprite import settings (`PixelArtPostprocessor` for PNG, `AsepriteImportDefaults` for `.aseprite`).

## Dependencies
- [[ProjectFoundation]] (pixel-perfect camera: 16 PPU, 320×180 reference)
- Consumers: [[Movement]] (player animator), [[Enemies]], [[Dungeon]], [[UI]], [[Story]]

## Runtime References
- Visual target: `genOS/brain/references/concept-key-art.webp`
- Master palette (approved 2026-11-28): `Assets/Art/Source/EternalEchoes_Palette.aseprite` (load it into every new sprite)
- Game sprites: `.aseprite` saved straight into `Assets/Art/Sprites/**` (Characters, Enemies, Environment, Items, Effects, UI); import defaults in `Assets/Editor/AsepriteImportDefaults.cs`, guarded by `ArtPipelineTests`
- Tags become clips through `AsepriteAnimation` (root-bound copies under `Assets/Art/Animations/**`). Wiring: `PlayerAnimationSetup` (hero blend trees), `EnemyArt` (enemies + `EnemyAnimator`), `RoomArtSetup` (tilemaps, props, lights, HD-2D volume `Assets/Settings/HD2DVolumeProfile.asset`), `LastHavenHubSetup.ApplyArt` (Elder, portal, memory orb), `PlayerHUDSetup` (HUD)
- Re-run order after a HUD rebuild: `PlayerHUDSetup` then `MobileUIPolishSetup`. After a new hub scene: `LastHavenHubSetup` then `RoomArtSetup`
- Art generators are scratch Python; the `.aseprite` files are the source of truth

## Invariants
- 16 PPU everywhere, point filter, no compression (the pixel-perfect camera depends on it).
- Tiles 16×16. Hero, NPCs and regular enemies 32×32 canvas. Bosses 48×48. Projectiles 16×16.
- Feet sit 2px above the canvas bottom; the pivot is a quarter-canvas above the feet (8px on 32px, 12px on 48px). This matches the old centred placeholders, so foot colliders (0.75×0.5 at y −0.25), spawns and camera framing stay correct.
- One master palette (dark fantasy: purple, blue, violet, muted gold, plus skin and red accent); every sprite stays on it.
- Directional art: down / up / side rows; left = side + `flipX` (already in `PlayerAnimator`).
- Final art is AI-drawn in Aseprite and human-approved per asset (DEC-004): the human sees every sprite as an image before it is wired into the game.
- Style is HD-2D / 2.5D pixel-art JRPG (DEC-005): chibi proportions kept the same on every character, clean deliberate clusters, no anti-aliasing, no smooth gradients, transparent backgrounds.
- One key light from the top-left on every asset; shadow side bottom-right. Outline: 1px near-black purple (`#120c1c`) on every sprite.
- Ground shadows are separate sprites, never baked into character art, so characters sit correctly under 2D lights.
- 2.5D depth comes from presentation (2D lights, ground shadows, layered Tilemaps, bloom/vignette), never from 3D models.

## Notes
- Concept is 3/4 top-down with chibi proportions (~2 heads tall), dark outlines, warm torch/gold accents against cool purple.
- Concept boss "The Forgotten King" (reaper) is the look reference for Abyssal Sovereign.

## Future Changes
- URP 2D lights and bloom/vignette post-processing are required by DEC-005; budget them against mobile performance (M9.4 torches, M9.6 full pass).
