using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class ConfigureAndroidBuildSettings
{
    public static void Execute()
    {
        Debug.Log("[ConfigureAndroid] Starting Android build settings configuration...");

        // 1. Switch active build target to Android
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        // 2. Product and Package identification
        PlayerSettings.productName = "Eternal Echoes";
        PlayerSettings.companyName = "Eternal Echoes";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.eternalechoes.game");

        // 3. Orientation: Landscape only (forbid portrait)
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        // 4. API Levels
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

        // 5. Scripting Backend: IL2CPP
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);

        // 6. Target Architectures: ARM64 + ARMv7 (Google Play 64-bit compliant)
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;

        // 7. Persist changes
        AssetDatabase.SaveAssets();

        Debug.Log("[ConfigureAndroid] Android build settings successfully applied and persisted!");
    }
}
