using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class FirstEncounterSetup
{
    private const string EnemyPrefabPath = "Assets/Prefabs/Enemies/SkeletonSentinel.prefab";
    private const string ScenePath = "Assets/Scenes/GameScene.unity";

    [MenuItem("Eternal Echoes/Setup/Place First Enemy Encounter")]
    public static void Execute()
    {
        Debug.Log("[FirstEncounterSetup] Placing SkeletonSentinel encounter in GameScene...");

        var enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
        if (enemyPrefab == null)
        {
            Debug.LogError($"[FirstEncounterSetup] Missing {EnemyPrefabPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // Idempotent cleanup of prior test enemy instances
        var existing = scene.GetRootGameObjects()
            .Where(go => go.name.StartsWith("SkeletonSentinel"))
            .ToArray();
        foreach (var go in existing)
        {
            Object.DestroyImmediate(go);
        }

        var positions = new[]
        {
            new Vector3(4.5f, 1.5f, 0f),
            new Vector3(5.5f, -2.0f, 0f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab, scene);
            instance.name = $"SkeletonSentinel_{i + 1}";
            instance.transform.position = positions[i];
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Debug.Log("[FirstEncounterSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
