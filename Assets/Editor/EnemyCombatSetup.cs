using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Enemies;

public static class EnemyCombatSetup
{
    private const string EventsDir = "Assets/ScriptableObjects/Events";
    private const string EnemyDiedEventPath = "Assets/ScriptableObjects/Events/EnemyDiedEvent.asset";
    private const string StatsPath = "Assets/ScriptableObjects/Enemies/SkeletonSentinelStats.asset";
    private const string PrefabPath = "Assets/Prefabs/Enemies/SkeletonSentinel.prefab";

    [MenuItem("Eternal Echoes/Setup/Wire SkeletonSentinel Combat & Lifecycle")]
    public static void Execute()
    {
        Debug.Log("[EnemyCombatSetup] Wiring Health, Flash, Knockback, and EnemyLifecycle onto SkeletonSentinel...");

        if (!Directory.Exists(EventsDir)) Directory.CreateDirectory(EventsDir);
        var diedEvent = AssetDatabase.LoadAssetAtPath<GameEvent>(EnemyDiedEventPath);
        if (diedEvent == null)
        {
            diedEvent = ScriptableObject.CreateInstance<GameEvent>();
            AssetDatabase.CreateAsset(diedEvent, EnemyDiedEventPath);
        }

        var stats = AssetDatabase.LoadAssetAtPath<EnemyStatsSO>(StatsPath);
        if (stats == null)
        {
            Debug.LogError($"[EnemyCombatSetup] Missing {StatsPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var prefabRoot = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            if (prefabRoot.GetComponent<HealthComponent>() == null) prefabRoot.AddComponent<HealthComponent>();
            if (prefabRoot.GetComponent<DamageFlashFeedback>() == null) prefabRoot.AddComponent<DamageFlashFeedback>();
            if (prefabRoot.GetComponent<KnockbackReceiver>() == null) prefabRoot.AddComponent<KnockbackReceiver>();

            var lifecycle = prefabRoot.GetComponent<EnemyLifecycle>();
            if (lifecycle == null) lifecycle = prefabRoot.AddComponent<EnemyLifecycle>();
            lifecycle.Configure(stats, diedEvent);

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[EnemyCombatSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
