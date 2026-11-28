using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Dungeon;
using EternalEchoes.Enemies;

/// <summary>
/// M8.1: creates ShadowStalker (fast melee), VoidAcolyte (ranged) + EnemyProjectile, and the
/// Sunken Sanctum (Area 2) encounter/layout. All values are [PLACEHOLDER] pending playtesting.
/// </summary>
public static class ContentExpansionSetup
{
    private const string SpriteDir = "Assets/Art/Sprites/Enemies";
    private const string PrefabDir = "Assets/Prefabs/Enemies";
    private const string StatsDir = "Assets/ScriptableObjects/Enemies";
    private const string DungeonDir = "Assets/ScriptableObjects/Dungeon";
    private const string PlayerSetPath = "Assets/ScriptableObjects/RuntimeSets/PlayerTransformSet.asset";
    private const string EnemyDiedEventPath = "Assets/ScriptableObjects/Events/EnemyDiedEvent.asset";
    private const string BossEncounterPath = "Assets/ScriptableObjects/Dungeon/RuinedWardenEncounter.asset";

    [MenuItem("Eternal Echoes/Setup/Create M8.1 Archetypes & Area 2")]
    public static void Execute()
    {
        var playerSet = AssetDatabase.LoadAssetAtPath<TransformRuntimeSet>(PlayerSetPath);
        var diedEvent = AssetDatabase.LoadAssetAtPath<GameEvent>(EnemyDiedEventPath);
        var bossEncounter = AssetDatabase.LoadAssetAtPath<EncounterConfigSO>(BossEncounterPath);
        if (playerSet == null || diedEvent == null || bossEncounter == null)
        {
            Debug.LogError("[ContentExpansionSetup] Missing PlayerTransformSet, EnemyDiedEvent or RuinedWardenEncounter asset!");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        foreach (var dir in new[] { SpriteDir, PrefabDir, StatsDir, DungeonDir }) Directory.CreateDirectory(dir);

        var stalkerStats = CreateStats("ShadowStalkerStats", 35f, 0f, 5.2f, 7f, 1.1f, 12f, 0.75f, 0.15f, 3f);
        var acolyteStats = CreateStats("VoidAcolyteStats", 45f, 0f, 2.4f, 10f, 6f, 18f, 1.8f, 0.4f, 3f);

        var projectileGo = new GameObject("EnemyProjectile");
        projectileGo.AddComponent<SpriteRenderer>();
        EnemyArt.ApplyProjectile(projectileGo);
        var projRb = projectileGo.AddComponent<Rigidbody2D>();
        projRb.bodyType = RigidbodyType2D.Kinematic;
        var projCol = projectileGo.AddComponent<CircleCollider2D>();
        projCol.isTrigger = true;
        projCol.radius = 0.2f;
        projectileGo.AddComponent<EnemyProjectile>();
        var projectilePrefab = SavePrefab(projectileGo).GetComponent<EnemyProjectile>();

        var stalker = BuildEnemy("ShadowStalker", stalkerStats, diedEvent, playerSet, null);
        var acolyte = BuildEnemy("VoidAcolyte", acolyteStats, diedEvent, playerSet, projectilePrefab);

        var encounter = LoadOrCreate<EncounterConfigSO>($"{DungeonDir}/SunkenSanctumEncounter.asset");
        encounter.SetSpawns(new[]
        {
            new EncounterSpawnEntry(stalker, new Vector2(-2.5f, 1.5f)),
            new EncounterSpawnEntry(stalker, new Vector2(2.5f, 1.5f)),
            new EncounterSpawnEntry(acolyte, new Vector2(0f, 3f)),
        });
        EditorUtility.SetDirty(encounter);

        // RuinedWarden stands in as Area 2 boss until M8.2 adds the second boss.
        var layout = LoadOrCreate<DungeonLayoutConfigSO>($"{DungeonDir}/SunkenSanctumLayout.asset");
        layout.Configure(6, new[] { encounter }, bossEncounter);
        EditorUtility.SetDirty(layout);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ContentExpansionSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static GameObject BuildEnemy(string name, EnemyStatsSO stats, GameEvent diedEvent,
        TransformRuntimeSet playerSet, EnemyProjectile projectile)
    {
        var go = new GameObject(name);
        go.AddComponent<SpriteRenderer>();

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.75f, 0.5f);
        col.offset = new Vector2(0f, -0.25f);

        EnemyAI ai;
        if (projectile != null)
        {
            var ranged = go.AddComponent<RangedEnemyAI>();
            ranged.ConfigureProjectile(projectile, 7f, 2.5f);
            ai = ranged;
        }
        else
        {
            ai = go.AddComponent<EnemyAI>();
        }
        ai.Configure(stats, playerSet);

        go.AddComponent<HealthComponent>();
        go.AddComponent<DamageFlashFeedback>();
        go.AddComponent<KnockbackReceiver>();
        go.AddComponent<EnemyLifecycle>().Configure(stats, diedEvent);
        EnemyArt.Apply(go, name);
        return SavePrefab(go);
    }

    private static GameObject SavePrefab(GameObject go)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{go.name}.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static EnemyStatsSO CreateStats(string name, float hp, float kbResist, float speed, float detect, float range,
        float damage, float cooldown, float windup, float knockback)
    {
        var stats = LoadOrCreate<EnemyStatsSO>($"{StatsDir}/{name}.asset");
        stats.Configure(hp, kbResist, speed, detect, range, damage, cooldown, windup, knockback);
        EditorUtility.SetDirty(stats);
        return stats;
    }

    private static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;
        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    // [PLACEHOLDER] art: outlined square with a two-pixel accent; PixelArtPostprocessor handles import settings.
}
