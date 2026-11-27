using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Enemies;

public static class EnemyDataSetup
{
    private const string RuntimeSetsDir = "Assets/ScriptableObjects/RuntimeSets";
    private const string EnemiesDir = "Assets/ScriptableObjects/Enemies";
    private const string PlayerSetPath = "Assets/ScriptableObjects/RuntimeSets/PlayerTransformSet.asset";
    private const string SentinelStatsPath = "Assets/ScriptableObjects/Enemies/SkeletonSentinelStats.asset";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";

    [MenuItem("Eternal Echoes/Setup/Setup Enemy Data & Player Anchor")]
    public static void Execute()
    {
        Debug.Log("[EnemyDataSetup] Creating PlayerTransformSet, SkeletonSentinelStats, and wiring Player...");

        var playerSet = LoadOrCreate<TransformRuntimeSet>(PlayerSetPath, RuntimeSetsDir);
        var sentinelStats = LoadOrCreate<EnemyStatsSO>(SentinelStatsPath, EnemiesDir);
        sentinelStats.Configure(
            maxHealth: 60f,
            knockbackResistance: 0.1f,
            moveSpeed: 3.2f,
            detectionRange: 7f,
            attackRange: 1.1f,
            attackDamage: 15f,
            attackCooldown: 1.2f,
            attackWindup: 0.25f,
            attackKnockback: 4f);
        EditorUtility.SetDirty(sentinelStats);

        var prefabRoot = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
        try
        {
            var registrar = prefabRoot.GetComponent<TransformSetRegistrar>();
            if (registrar == null) registrar = prefabRoot.AddComponent<TransformSetRegistrar>();
            registrar.Configure(playerSet);

            if (prefabRoot.GetComponent<KnockbackReceiver>() == null)
            {
                prefabRoot.AddComponent<KnockbackReceiver>();
            }

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, PlayerPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[EnemyDataSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static T LoadOrCreate<T>(string path, string dir) where T : ScriptableObject
    {
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        return asset;
    }
}
