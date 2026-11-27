$ErrorActionPreference = "Stop"

Write-Host "=== Verifying Initial Game Scene (M1.7) ==="

$scenePath = "Assets/Scenes/GameScene.unity"
if (-not (Test-Path $scenePath)) {
    Write-Error "Missing $scenePath"
    exit 1
}
Write-Host "[PASS] $scenePath exists."

$sceneContent = Get-Content -Path $scenePath -Raw
$requiredPatterns = @(
    "m_Name: Main Camera",
    "PixelPerfectCamera",
    "m_AssetsPPU: 16",
    "m_RefResolutionX: 320",
    "m_RefResolutionY: 180",
    "m_Name: Global Light 2D",
    "Light2D",
    "m_Name: EventSystem",
    "InputSystemUIInputModule"
)
foreach ($pattern in $requiredPatterns) {
    if ($sceneContent -notmatch [regex]::Escape($pattern)) {
        Write-Error "GameScene.unity missing expected entry: $pattern"
        exit 1
    }
}
Write-Host "[PASS] GameScene.unity contains Main Camera (PixelPerfectCamera 16 PPU 320x180), Global Light 2D, and EventSystem (InputSystemUIInputModule)."

$buildSettings = Get-Content -Path "ProjectSettings/EditorBuildSettings.asset" -Raw
if ($buildSettings -notmatch "path: Assets/Scenes/GameScene\.unity") {
    Write-Error "EditorBuildSettings.asset does not register Assets/Scenes/GameScene.unity"
    exit 1
}
Write-Host "[PASS] EditorBuildSettings.asset registers Assets/Scenes/GameScene.unity."

Write-Host "All Initial Scene checks passed."
exit 0
