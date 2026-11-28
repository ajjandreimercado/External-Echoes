using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Dungeon;
using EternalEchoes.Enemies;

public static class MiniBossSetup
{
    private const string StatsPath = "Assets/ScriptableObjects/Enemies/RuinedWardenStats.asset";
    private const string DiedEventPath = "Assets/ScriptableObjects/Events/MiniBossDiedEvent.asset";
    private const string PrefabPath = "Assets/Prefabs/Enemies/RuinedWarden.prefab";
    private const string EncounterPath = "Assets/ScriptableObjects/Dungeon/RuinedWardenEncounter.asset";
    private const string LayoutPath = "Assets/ScriptableObjects/Dungeon/RuinedKingdomLayout.asset";
    private const string PlayerSetPath = "Assets/ScriptableObjects/RuntimeSets/PlayerTransformSet.asset";
    private const string StarterEncounterPath = "Assets/ScriptableObjects/Dungeon/StarterEncounter.asset";

    [MenuItem("Eternal Echoes/Setup/Create RuinedWarden Mini-Boss")]
    public static void Execute()
    {
        Debug.Log("[MiniBossSetup] Creating RuinedWarden assets, prefab, and boss encounter...");

        var playerSet = AssetDatabase.LoadAssetAtPath<TransformRuntimeSet>(PlayerSetPath);
        var starter = AssetDatabase.LoadAssetAtPath<EncounterConfigSO>(StarterEncounterPath);

        if (playerSet == null)
        {
            Debug.LogError($"[MiniBossSetup] Missing {PlayerSetPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var stats = LoadOrCreate<EnemyStatsSO>(StatsPath);
        stats.Configure(
            maxHealth: 220f,
            knockbackResistance: 0.65f,
            moveSpeed: 2.6f,
            detectionRange: 9f,
            attackRange: 1.5f,
            attackDamage: 30f,
            attackCooldown: 1.6f,
            attackWindup: 0.45f,
            attackKnockback: 7f);
        EditorUtility.SetDirty(stats);

        var diedEvent = LoadOrCreate<GameEvent>(DiedEventPath);

        EnsureDirectory(Path.GetDirectoryName(PrefabPath));
        var go = new GameObject("RuinedWarden");

        go.AddComponent<SpriteRenderer>();

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.1f, 0.8f);
        col.offset = new Vector2(0f, -0.3f);

        go.AddComponent<HealthComponent>();
        go.AddComponent<DamageFlashFeedback>();
        go.AddComponent<KnockbackReceiver>();

        var ai = go.AddComponent<EnemyAI>();
        ai.Configure(stats, playerSet);

        var lifecycle = go.AddComponent<EnemyLifecycle>();
        lifecycle.Configure(stats, diedEvent);

        EnemyArt.Apply(go, "RuinedWarden");
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
        Object.DestroyImmediate(go);

        var encounter = LoadOrCreate<EncounterConfigSO>(EncounterPath);
        encounter.SetSpawns(new[] { new EncounterSpawnEntry(prefab, new Vector2(5f, 0f)) });
        EditorUtility.SetDirty(encounter);

        var layout = AssetDatabase.LoadAssetAtPath<DungeonLayoutConfigSO>(LayoutPath);
        if (layout != null && starter != null)
        {
            layout.Configure(5, new[] { starter }, encounter);
            EditorUtility.SetDirty(layout);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MiniBossSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        EnsureDirectory(Path.GetDirectoryName(path));
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        return asset;
    }

    private static void EnsureDirectory(string dir)
    {
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
    }
}
