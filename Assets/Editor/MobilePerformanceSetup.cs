using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using EternalEchoes.Core;

public static class MobilePerformanceSetup
{
    private static readonly string[] ScenePaths =
    {
        "Assets/Scenes/GameScene.unity",
        "Assets/Scenes/LastHavenHub.unity"
    };

    [MenuItem("Eternal Echoes/Setup/Attach Mobile Performance Configurator")]
    public static void Execute()
    {
        Debug.Log("[MobilePerformanceSetup] Attaching MobilePerformanceConfigurator to build scenes...");

        foreach (string scenePath in ScenePaths)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var existing = GameObject.Find("MobilePerformance");
            if (existing == null)
            {
                existing = new GameObject("MobilePerformance");
            }

            if (existing.GetComponent<MobilePerformanceConfigurator>() == null)
            {
                existing.AddComponent<MobilePerformanceConfigurator>();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[MobilePerformanceSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
