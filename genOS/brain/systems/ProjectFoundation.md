# ProjectFoundation

## Purpose
Unity 6 project setup: URP 2D, pixel-art rendering, folder layout, Android build configuration.

## Status
`in_progress`

## Responsibilities
- Project/URP 2D renderer configuration
- Pixel-perfect camera and sprite import standards
- Assets/ folder organization
- Android build settings

## Dependencies
- none

## Runtime References
- Unity Editor: `6000.3.29f1` (Unity 6.3 LTS) located at `C:\Unity\Editor\6000.3.29f1\Editor\Unity.exe`
- Modules installed: Android Build Support, Android SDK & NDK Tools, OpenJDK, Windows Standalone Build Support
- Universal 2D (URP) Project root: `C:\Users\AJ_JAN\Desktop\AJ\Eternal Echos\`
- Git Repository initialized on branch `main`
- Android Build Configuration:
  - Active Target: Android (`BuildTarget.Android`)
  - Application Identifier: `com.eternalechoes.game`
  - Orientation: Landscape only (`allowedAutorotateToPortrait = false`, `allowedAutorotateToPortraitUpsideDown = false`, `allowedAutorotateToLandscapeLeft = true`, `allowedAutorotateToLandscapeRight = true`)
  - Minimum API Level: Android 8.0 "Oreo" (API level 26)
  - Target API Level: Automatic (highest installed SDK)
  - Scripting Backend: IL2CPP (`ScriptingImplementation.IL2CPP`)
  - Target Architectures: ARM64 + ARMv7 (Google Play 64-bit compliant)
- Pixel-Art Rendering Configuration:
  - Standard Pixels Per Unit (PPU): 16 (16x16 pixels = 1 Unity world unit)
  - Automatic Sprite Import (`Assets/Editor/PixelArtPostprocessor.cs`):
    - Texture Type: Sprite (2D and UI)
    - Filter Mode: Point (no filter)
    - Compression: Uncompressed
    - Mipmaps: Disabled
    - Alpha Is Transparency: Enabled
  - Camera Configuration (`SampleScene.unity`):
    - Component: `PixelPerfectCamera` (URP 2D)
    - Assets PPU: 16
    - Reference Resolution: 320 x 180 (16:9 landscape base)
    - Upscale Render Texture: Enabled
    - Pixel Snapping: Enabled
- Project Folder Layout (`Assets/`):
  - `Scripts/`: Domain modules (`Core`, `Movement`, `Combat`, `Enemies`, `Dungeon`, `Roguelite`, `Story`, `Progression`, `SaveSystem`, `UI`, `Audio`)
  - `ScriptableObjects/`: Data channels and assets (`Variables`, `Events`, `RuntimeSets`, `Items`, `Abilities`, `Enemies`, `Upgrades`, `Dialogue`)
  - `Prefabs/`: Entity and environment prefabs (`Player`, `Enemies`, `Dungeon`, `UI`, `Audio`)
  - `Art/`: Visual assets (`Animations`, `Materials`, `Tilemaps`, `Sprites/Characters`, `Sprites/Enemies`, `Sprites/Environment`, `Sprites/Items`, `Sprites/UI`)
  - `Audio/`: Sound files (`Music`, `SFX`)
  - `Scenes/`: Scene files (`GameScene.unity` [primary build scene], `SampleScene.unity`)
  - `Settings/`: Engine and URP configuration assets
  - `Editor/`: Editor-only tools, import postprocessors, and automated build pipelines (`AndroidBuildPipeline.cs`, `InitialSceneSetup.cs`, `PixelArtPostprocessor.cs`)
  - Android APK Build Output (gitignored): `Builds/Android/EternalEchoes.apk` (68.3 MB, `com.eternalechoes.game`, minSdkVersion 26, `arm64-v8a` + `armeabi-v7a`)

## Invariants
- Project must build for Android at all times after M1

## Notes
- Category: core

## Future Changes
- _TBD_
