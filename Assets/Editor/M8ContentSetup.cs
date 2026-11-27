using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Dungeon;
using EternalEchoes.Enemies;
using EternalEchoes.Roguelite;
using EternalEchoes.Story;

public static class M8ContentSetup
{
    private const string SpritePath = "Assets/Art/Sprites/Enemies/AbyssalSovereignPlaceholder.png";
    private const string StatsPath = "Assets/ScriptableObjects/Enemies/AbyssalSovereignStats.asset";
    private const string DiedEventPath = "Assets/ScriptableObjects/Events/AbyssalSovereignDiedEvent.asset";
    private const string PrefabPath = "Assets/Prefabs/Enemies/AbyssalSovereign.prefab";
    private const string EncounterPath = "Assets/ScriptableObjects/Dungeon/AbyssalSovereignEncounter.asset";
    private const string Area2LayoutPath = "Assets/ScriptableObjects/Dungeon/SunkenSanctumLayout.asset";
    private const string Area2EncounterPath = "Assets/ScriptableObjects/Dungeon/SunkenSanctumEncounter.asset";
    private const string PlayerSetPath = "Assets/ScriptableObjects/RuntimeSets/PlayerTransformSet.asset";

    [MenuItem("Eternal Echoes/Setup/Create M8.2 Second Boss & Expanded Pool")]
    public static void Execute()
    {
        Debug.Log("[M8ContentSetup] Creating AbyssalSovereign boss, memories, and upgrades...");

        var playerSet = AssetDatabase.LoadAssetAtPath<TransformRuntimeSet>(PlayerSetPath);
        var area2Encounter = AssetDatabase.LoadAssetAtPath<EncounterConfigSO>(Area2EncounterPath);
        if (playerSet == null)
        {
            Debug.LogError($"[M8ContentSetup] Missing {PlayerSetPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        // 1. AbyssalSovereign Sprite, Stats, Event & Prefab
        CreatePlaceholderBossSprite();
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);

        var stats = LoadOrCreate<EnemyStatsSO>(StatsPath);
        stats.Configure(350f, 0.75f, 3.0f, 10f, 1.7f, 38f, 1.4f, 0.38f, 8f);
        EditorUtility.SetDirty(stats);

        var diedEvent = LoadOrCreate<GameEvent>(DiedEventPath);

        EnsureDir(PrefabPath);
        var go = new GameObject("AbyssalSovereign");
        go.AddComponent<SpriteRenderer>().sprite = sprite;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.25f, 0.9f);
        go.AddComponent<HealthComponent>();
        go.AddComponent<DamageFlashFeedback>();
        go.AddComponent<KnockbackReceiver>();
        go.AddComponent<EnemyAI>().Configure(stats, playerSet);
        go.AddComponent<EnemyLifecycle>().Configure(stats, diedEvent);

        var bossPrefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
        Object.DestroyImmediate(go);

        var bossEncounter = LoadOrCreate<EncounterConfigSO>(EncounterPath);
        bossEncounter.SetSpawns(new[] { new EncounterSpawnEntry(bossPrefab, new Vector2(5.5f, 0f)) });
        EditorUtility.SetDirty(bossEncounter);

        var area2Layout = AssetDatabase.LoadAssetAtPath<DungeonLayoutConfigSO>(Area2LayoutPath);
        if (area2Layout != null && area2Encounter != null)
        {
            area2Layout.Configure(6, new[] { area2Encounter }, bossEncounter);
            EditorUtility.SetDirty(area2Layout);
        }

        // 2. Expanded Memories
        var mem1 = LoadOrCreate<MemoryFragmentSO>("Assets/ScriptableObjects/Dialogue/Memory_SovereignFall.asset");
        mem1.Configure("mem_sovereign_fall", "Sovereign's Oath", "A cracked obsidian seal from the throne room beneath the Sunken Sanctum.", "found_sovereign_fall");
        EditorUtility.SetDirty(mem1);

        var mem2 = LoadOrCreate<MemoryFragmentSO>("Assets/ScriptableObjects/Dialogue/Memory_HavenOath.asset");
        mem2.Configure("mem_haven_oath", "Veylan's Vigil", "The Last Haven was forged to anchor one soul outside the cycle.", "found_haven_oath");
        EditorUtility.SetDirty(mem2);

        // 3. Expanded Run Upgrades
        var up1 = LoadOrCreate<RunUpgradeSO>("Assets/ScriptableObjects/Upgrades/SovereignFury.asset");
        up1.Configure("sovereign_fury", "Sovereign's Fury", "+18 Attack Damage [PLACEHOLDER]", UpgradeStatType.AttackDamage, 18f);
        EditorUtility.SetDirty(up1);

        var up2 = LoadOrCreate<RunUpgradeSO>("Assets/ScriptableObjects/Upgrades/AbyssalWard.asset");
        up2.Configure("abyssal_ward", "Abyssal Ward", "+40 Max Health [PLACEHOLDER]", UpgradeStatType.MaxHealth, 40f);
        EditorUtility.SetDirty(up2);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[M8ContentSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void CreatePlaceholderBossSprite()
    {
        if (File.Exists(SpritePath)) return;
        EnsureDir(SpritePath);
        var tex = new Texture2D(24, 24, TextureFormat.RGBA32, false);
        var clear = new Color32(0, 0, 0, 0);
        var outline = new Color32(15, 10, 22, 255);
        var cloak = new Color32(55, 32, 95, 255);
        var core = new Color32(230, 85, 130, 255);

        for (int y = 0; y < 24; y++)
        {
            for (int x = 0; x < 24; x++)
            {
                bool inBody = x >= 3 && x <= 20 && y >= 2 && y <= 21;
                bool isBorder = inBody && (x == 3 || x == 20 || y == 2 || y == 21);
                bool isCore = inBody && x >= 10 && x <= 13 && y >= 11 && y <= 14;
                tex.SetPixel(x, y, !inBody ? clear : (isBorder ? outline : (isCore ? core : cloak)));
            }
        }
        tex.Apply();
        File.WriteAllBytes(SpritePath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(SpritePath, ImportAssetOptions.ForceUpdate);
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
