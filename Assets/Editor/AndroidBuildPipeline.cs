using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AndroidBuildPipeline
{
    private const string OutputDir = "Builds/Android";
    private const string ApkPath = "Builds/Android/EternalEchoes.apk";

    [MenuItem("Eternal Echoes/Build/Build Android APK")]
    public static void BuildApk()
    {
        Debug.Log("[AndroidBuildPipeline] Starting Android APK build...");

        if (!Directory.Exists(OutputDir))
        {
            Directory.CreateDirectory(OutputDir);
        }

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("[AndroidBuildPipeline] No enabled scenes found in EditorBuildSettings!");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = ApkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[AndroidBuildPipeline] Build SUCCEEDED: {ApkPath} ({summary.totalSize} bytes, {summary.totalTime.TotalSeconds:F1}s, warnings: {summary.totalWarnings})");
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError($"[AndroidBuildPipeline] Build FAILED: {summary.result} (errors: {summary.totalErrors}, warnings: {summary.totalWarnings})");
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
