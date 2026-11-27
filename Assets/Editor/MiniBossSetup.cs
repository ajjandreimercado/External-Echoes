using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Dungeon;
using EternalEchoes.Enemies;

public static class MiniBossSetup
{
    private const string SpritePath = "Assets/Art/Sprites/Enemies/RuinedWardenPlaceholder.png";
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

        CreatePlaceholderSpriteIfNeeded();

        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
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

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;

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

    private static void CreatePlaceholderSpriteIfNeeded()
    {
        if (File.Exists(SpritePath)) return;

        EnsureDirectory(Path.GetDirectoryName(SpritePath));
        var tex = new Texture2D(24, 24, TextureFormat.RGBA32, false);
        var clear = new Color32(0, 0, 0, 0);
        var outline = new Color32(18, 12, 26, 255);
        var armor = new Color32(78, 52, 118, 255);
        var gold = new Color32(218, 178, 86, 255);

        for (int y = 0; y < 24; y++)
        {
            for (int x = 0; x < 24; x++)
            {
                bool inBody = x >= 4 && x <= 19 && y >= 2 && y <= 20;
                bool isBorder = inBody && (x == 4 || x == 19 || y == 2 || y == 20);
                bool isCrown = y >= 17 && y <= 19 && x >= 7 && x <= 16;
                if (!inBody) tex.SetPixel(x, y, clear);
                else if (isBorder) tex.SetPixel(x, y, outline);
                else if (isCrown) tex.SetPixel(x, y, gold);
                else tex.SetPixel(x, y, armor);
            }
        }

        tex.Apply();
        File.WriteAllBytes(SpritePath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(SpritePath, ImportAssetOptions.ForceUpdate);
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
