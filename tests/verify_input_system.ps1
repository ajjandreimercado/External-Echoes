$ErrorActionPreference = "Stop"

Write-Host "=== Verifying Input System Configuration (M1.6) ==="

# 1. Verify activeInputHandler in ProjectSettings.asset
$projectSettingsPath = "ProjectSettings/ProjectSettings.asset"
if (-not (Test-Path $projectSettingsPath)) {
    Write-Error "Missing $projectSettingsPath"
    exit 1
}
$activeHandlerMatch = Select-String -Path $projectSettingsPath -Pattern "activeInputHandler:\s*1"
if (-not $activeHandlerMatch) {
    Write-Error "activeInputHandler is not set to 1 (Input System Package) in ProjectSettings.asset"
    exit 1
}
Write-Host "[PASS] activeInputHandler is 1 (Input System Package)."

# 2. Verify GameInputActions.inputactions exists and is valid JSON with required maps/actions/schemes
$actionsPath = "Assets/Settings/GameInputActions.inputactions"
if (-not (Test-Path $actionsPath)) {
    Write-Error "Missing $actionsPath"
    exit 1
}
$json = Get-Content -Path $actionsPath -Raw | ConvertFrom-Json

$playerMap = $json.maps | Where-Object { $_.name -eq "Player" }
$uiMap = $json.maps | Where-Object { $_.name -eq "UI" }
if (-not $playerMap -or -not $uiMap) {
    Write-Error "Missing required action maps ('Player' and 'UI') in GameInputActions.inputactions"
    exit 1
}

$requiredPlayerActions = @("Move", "Attack", "Dodge", "Skill", "Pause")
foreach ($act in $requiredPlayerActions) {
    if (-not ($playerMap.actions | Where-Object { $_.name -eq $act })) {
        Write-Error "Missing Player action: $act"
        exit 1
    }
}
Write-Host "[PASS] Action maps ('Player', 'UI') and required Player actions ($($requiredPlayerActions -join ', ')) verified."

$requiredSchemes = @("Keyboard&Mouse", "Gamepad", "Touch")
foreach ($scheme in $requiredSchemes) {
    if (-not ($json.controlSchemes | Where-Object { $_.name -eq $scheme })) {
        Write-Error "Missing control scheme: $scheme"
        exit 1
    }
}
Write-Host "[PASS] Control schemes ($($requiredSchemes -join ', ')) verified."

# 3. Verify generated C# wrapper class
$csPath = "Assets/Scripts/Core/GameInputActions.cs"
if (-not (Test-Path $csPath)) {
    Write-Error "Missing generated C# wrapper: $csPath"
    exit 1
}
$csContent = Get-Content -Path $csPath -Raw
if ($csContent -notmatch "namespace EternalEchoes\.Core") {
    Write-Error "Generated C# wrapper missing namespace EternalEchoes.Core"
    exit 1
}
if ($csContent -notmatch "public interface IPlayerActions") {
    Write-Error "Generated C# wrapper missing interface IPlayerActions"
    exit 1
}
if ($csContent -notmatch "public interface IUIActions") {
    Write-Error "Generated C# wrapper missing interface IUIActions"
    exit 1
}
Write-Host "[PASS] Generated C# wrapper $csPath verified (EternalEchoes.Core, IPlayerActions, IUIActions)."

Write-Host "All Input System checks passed."
exit 0
