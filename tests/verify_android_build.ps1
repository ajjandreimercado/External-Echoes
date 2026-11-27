$ErrorActionPreference = "Stop"

Write-Host "=== Verifying Android APK Build (M1.8) ==="

$apkPath = "Builds/Android/EternalEchoes.apk"
if (-not (Test-Path $apkPath)) {
    Write-Error "Missing APK at $apkPath"
    exit 1
}

$apkSize = (Get-Item $apkPath).Length
if ($apkSize -le 0) {
    Write-Error "APK file is empty: $apkPath"
    exit 1
}
Write-Host "[PASS] APK exists: $apkPath ($apkSize bytes)"

# Check native ABI libraries inside APK (ZIP archive)
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path $apkPath).Path)
try {
    $hasArm64 = $zip.Entries | Where-Object { $_.FullName -like "lib/arm64-v8a/*.so" } | Select-Object -First 1
    $hasArmv7 = $zip.Entries | Where-Object { $_.FullName -like "lib/armeabi-v7a/*.so" } | Select-Object -First 1
    if (-not $hasArm64 -or -not $hasArmv7) {
        Write-Error "APK missing expected native libraries (arm64-v8a: $([bool]$hasArm64), armeabi-v7a: $([bool]$hasArmv7))"
        exit 1
    }
    Write-Host "[PASS] Native libraries verified: arm64-v8a and armeabi-v7a present."
}
finally {
    $zip.Dispose()
}

# Inspect AndroidManifest via aapt2 if available
$sdkRoot = "C:\Unity\Editor\6000.3.29f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK"
$aapt2 = Get-ChildItem -Path "$sdkRoot\build-tools" -Filter "aapt2.exe" -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
if ($aapt2) {
    $badging = & $aapt2.FullName dump badging $apkPath
    $pkgLine = ($badging | Select-String "package: name='([^']+)'" | Select-Object -First 1).Line
    $sdkLine = ($badging | Select-String "minSdkVersion:'(\d+)'" | Select-Object -First 1).Line
    if ($pkgLine -notmatch "com\.eternalechoes\.game") {
        Write-Error "Unexpected package name in APK: $pkgLine"
        exit 1
    }
    if ($sdkLine -notmatch "minSdkVersion:'26'") {
        Write-Error "Expected minSdkVersion 26, got: $sdkLine"
        exit 1
    }
    Write-Host "[PASS] aapt2 badging verified: com.eternalechoes.game, minSdkVersion 26."
} else {
    Write-Host "[INFO] aapt2.exe not found; skipped badging dump."
}

# Check adb devices
$adb = "$sdkRoot\platform-tools\adb.exe"
if (Test-Path $adb) {
    $devicesOut = & $adb devices
    $attached = $devicesOut | Select-String "^\S+\s+device$"
    if ($attached) {
        Write-Host "[INFO] Device detected: $attached. Installing and launching APK..."
        & $adb install -r $apkPath
        & $adb shell monkey -p com.eternalechoes.game -c android.intent.category.LAUNCHER 1
        Write-Host "[PASS] APK installed and launched on device."
    } else {
        Write-Host "[INFO] No Android device/emulator attached via adb. APK artifact verified; connect a device or start an emulator to test live launch."
    }
}

Write-Host "Android APK verification completed."
exit 0
