using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Dungeon;
using EternalEchoes.Enemies;

public static class ContentExpansionSetup
{
    private const string PlayerSetPath = "Assets/ScriptableObjects/RuntimeSets/PlayerTransformSet.asset";
    private const string DiedEventPath = "Assets/ScriptableObjects/Events/EnemyDiedEvent.asset";
    private const string SentinelPrefabPath = "Assets/Prefabs/Enemies/SkeletonSentinel.prefab";

    [MenuItem("Eternal Echoes/Setup/Create M8.1 Enemy Archetypes & Area 2")]
    public static void Execute()
    {
        Debug.Log("[ContentExpansionSetup] Creating ShadowStalker, VoidAcolyte, EnemyProjectile, and SunkenSanctum...");

        var playerSet = AssetDatabase.LoadAssetAtPath<TransformRuntimeSet>(PlayerSetPath);
        var diedEvent = AssetDatabase.LoadAssetAtPath<GameEvent>(DiedEventPath);
        var sentinel = AssetDatabase.LoadAssetAtPath<GameObject>(SentinelPrefabPath);

        if (playerSet == null || sentinel == null)
        {
            Debug.LogError("[ContentExpansionSetup] Missing PlayerTransformSet or SkeletonSentinel.prefab");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        // 1. Sprites
        var stalkerSprite = EnsureSprite("Assets/Art/Sprites/Enemies/ShadowStalkerPlaceholder.png", 16, new Color32(45, 32, 72, 255), new Color32(220, 70, 120, 255));
        var acolyteSprite = EnsureSprite("Assets/Art/Sprites/Enemies/VoidAcolytePlaceholder.png", 16, new Color32(58, 42, 108, 255), new Color32(115, 225, 245, 255));
        var projSprite = EnsureSprite("Assets/Art/Sprites/Enemies/EnemyProjectilePlaceholder.png", 8, new Color32(150, 75, 235, 255), new Color32(235, 210, 255, 255));

        // 2. Projectile Prefab
        var projPrefab = CreateProjectilePrefab("Assets/Prefabs/Enemies/EnemyProjectile.prefab", projSprite);

        // 3. ShadowStalker (fast melee)
        var stalkerStats = LoadOrCreate<EnemyStatsSO>("Assets/ScriptableObjects/Enemies/ShadowStalkerStats.asset");
        stalkerStats.Configure(35f, 0f, 5.2f, 8f, 1.0f, 12f, 0.75f, 0.15f, 3f);
        EditorUtility.SetDirty(stalkerStats);

        var stalkerPrefab = CreateMeleeEnemyPrefab(
            "Assets/Prefabs/Enemies/ShadowStalker.prefab",
            "ShadowStalker",
            stalkerSprite,
            stalkerStats,
            playerSet,
            diedEvent);

        // 4. VoidAcolyte (ranged caster)
        var acolyteStats = LoadOrCreate<EnemyStatsSO>("Assets/ScriptableObjects/Enemies/VoidAcolyteStats.asset");
        acolyteStats.Configure(45f, 0.1f, 2.4f, 10f, 6.0f, 18f, 1.8f, 0.4f, 2f);
        EditorUtility.SetDirty(acolyteStats);

        var acolytePrefab = CreateRangedEnemyPrefab(
            "Assets/Prefabs/Enemies/VoidAcolyte.prefab",
            "VoidAcolyte",
            acolyteSprite,
            acolyteStats,
            playerSet,
            diedEvent,
            projPrefab);

        // 5. Area 2: Sunken Sanctum Encounter & Layout
        var sanctumEncounter = LoadOrCreate<EncounterConfigSO>("Assets/ScriptableObjects/Dungeon/SunkenSanctumEncounter.asset");
        sanctumEncounter.SetSpawns(new[]
        {
            new EncounterSpawnEntry(stalkerPrefab, new Vector2(4f, 2f)),
            new EncounterSpawnEntry(acolytePrefab, new Vector2(6f, -1.5f))
        });
        EditorUtility.SetDirty(sanctumEncounter);

        var sanctumLayout = LoadOrCreate<DungeonLayoutConfigSO>("Assets/ScriptableObjects/Dungeon/SunkenSanctumLayout.asset");
        sanctumLayout.Configure(6, new[] { sanctumEncounter }, sanctumEncounter);
        EditorUtility.SetDirty(sanctumLayout);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ContentExpansionSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static EnemyProjectile CreateProjectilePrefab(string path, Sprite sprite)
    {
        EnsureDir(path);
        var go = new GameObject("EnemyProjectile");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.25f;
        go.AddComponent<EnemyProjectile>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab.GetComponent<EnemyProjectile>();
    }

    private static GameObject CreateMeleeEnemyPrefab(
        string path, string name, Sprite sprite, EnemyStatsSO stats, TransformRuntimeSet playerSet, GameEvent diedEvent)
    {
        EnsureDir(path);
        var go = new GameObject(name);
        go.AddComponent<SpriteRenderer>().sprite = sprite;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        go.AddComponent<BoxCollider2D>().size = new Vector2(0.75f, 0.5f);
        go.AddComponent<HealthComponent>();
        go.AddComponent<DamageFlashFeedback>();
        go.AddComponent<KnockbackReceiver>();
        go.AddComponent<EnemyAI>().Configure(stats, playerSet);
        go.AddComponent<EnemyLifecycle>().Configure(stats, diedEvent);
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateRangedEnemyPrefab(
        string path, string name, Sprite sprite, EnemyStatsSO stats, TransformRuntimeSet playerSet, GameEvent diedEvent, EnemyProjectile projPrefab)
    {
        EnsureDir(path);
        var go = new GameObject(name);
        go.AddComponent<SpriteRenderer>().sprite = sprite;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        go.AddComponent<BoxCollider2D>().size = new Vector2(0.75f, 0.5f);
        go.AddComponent<HealthComponent>();
        go.AddComponent<DamageFlashFeedback>();
        go.AddComponent<KnockbackReceiver>();
        go.AddComponent<RangedEnemyAI>().Configure(stats, playerSet, projPrefab);
        go.AddComponent<EnemyLifecycle>().Configure(stats, diedEvent);
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static Sprite EnsureSprite(string path, int size, Color32 body, Color32 accent)
    {
        if (!File.Exists(path))
        {
            EnsureDir(path);
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var clear = new Color32(0, 0, 0, 0);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool inBody = x >= 1 && x <= size - 2 && y >= 1 && y <= size - 2;
                    bool isCore = x >= size / 3 && x <= (size * 2) / 3 && y >= size / 3 && y <= (size * 2) / 3;
                    tex.SetPixel(x, y, !inBody ? clear : (isCore ? accent : body));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        EnsureDir(path);
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        return asset;
    }

    private static void EnsureDir(string filePath)
    {
        string dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
    }
}
