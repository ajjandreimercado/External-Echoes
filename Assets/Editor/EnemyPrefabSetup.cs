using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Core;
using EternalEchoes.Enemies;

public static class EnemyPrefabSetup
{
    private const string PrefabPath = "Assets/Prefabs/Enemies/SkeletonSentinel.prefab";
    private const string StatsPath = "Assets/ScriptableObjects/Enemies/SkeletonSentinelStats.asset";
    private const string PlayerSetPath = "Assets/ScriptableObjects/RuntimeSets/PlayerTransformSet.asset";

    [MenuItem("Eternal Echoes/Setup/Create SkeletonSentinel Prefab")]
    public static void Execute()
    {
        Debug.Log("[EnemyPrefabSetup] Creating [PLACEHOLDER] enemy sprite and SkeletonSentinel.prefab...");

        var stats = AssetDatabase.LoadAssetAtPath<EnemyStatsSO>(StatsPath);
        var playerSet = AssetDatabase.LoadAssetAtPath<TransformRuntimeSet>(PlayerSetPath);

        if (stats == null || playerSet == null)
        {
            Debug.LogError("[EnemyPrefabSetup] Missing SkeletonSentinelStats.asset or PlayerTransformSet.asset!");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        EnsureDirectory(Path.GetDirectoryName(PrefabPath));
        var go = new GameObject("SkeletonSentinel");

        go.AddComponent<SpriteRenderer>();

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.75f, 0.5f);
        col.offset = new Vector2(0f, -0.25f);

        var ai = go.AddComponent<EnemyAI>();
        ai.Configure(stats, playerSet);

        EnemyArt.Apply(go, "SkeletonSentinel");
        PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
        Object.DestroyImmediate(go);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[EnemyPrefabSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void EnsureDirectory(string dir)
    {
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
    }
}
