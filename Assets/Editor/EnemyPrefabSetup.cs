using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Core;
using EternalEchoes.Enemies;

public static class EnemyPrefabSetup
{
    private const string SpritePath = "Assets/Art/Sprites/Enemies/SkeletonSentinelPlaceholder.png";
    private const string PrefabPath = "Assets/Prefabs/Enemies/SkeletonSentinel.prefab";
    private const string StatsPath = "Assets/ScriptableObjects/Enemies/SkeletonSentinelStats.asset";
    private const string PlayerSetPath = "Assets/ScriptableObjects/RuntimeSets/PlayerTransformSet.asset";

    [MenuItem("Eternal Echoes/Setup/Create SkeletonSentinel Prefab")]
    public static void Execute()
    {
        Debug.Log("[EnemyPrefabSetup] Creating [PLACEHOLDER] enemy sprite and SkeletonSentinel.prefab...");

        CreatePlaceholderSpriteIfNeeded();

        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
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

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.75f, 0.5f);
        col.offset = new Vector2(0f, -0.25f);

        var ai = go.AddComponent<EnemyAI>();
        ai.Configure(stats, playerSet);

        PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
        Object.DestroyImmediate(go);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[EnemyPrefabSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void CreatePlaceholderSpriteIfNeeded()
    {
        if (File.Exists(SpritePath)) return;

        EnsureDirectory(Path.GetDirectoryName(SpritePath));
        var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        var clear = new Color32(0, 0, 0, 0);
        var outline = new Color32(20, 14, 24, 255);
        var bone = new Color32(215, 208, 196, 255);
        var eye = new Color32(180, 75, 235, 255);

        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                bool inBody = x >= 4 && x <= 11 && y >= 2 && y <= 13;
                bool isBorder = inBody && (x == 4 || x == 11 || y == 2 || y == 13);
                bool isEye = (y == 10 && (x == 6 || x == 9));
                if (!inBody) tex.SetPixel(x, y, clear);
                else if (isBorder) tex.SetPixel(x, y, outline);
                else if (isEye) tex.SetPixel(x, y, eye);
                else tex.SetPixel(x, y, bone);
            }
        }

        tex.Apply();
        File.WriteAllBytes(SpritePath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(SpritePath, ImportAssetOptions.ForceUpdate);
    }

    private static void EnsureDirectory(string dir)
    {
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
    }
}
