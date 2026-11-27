using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using EternalEchoes.Core;
using EternalEchoes.Movement;

public static class PlayerMovementSceneSetup
{
    private const string PlaceholderSpritePath = "Assets/Art/Sprites/Characters/PlayerPlaceholder.png";
    private const string PlayerStatsPath = "Assets/ScriptableObjects/Variables/PlayerStats.asset";
    private const string InputReaderPath = "Assets/ScriptableObjects/Core/InputReader.asset";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";
    private const string ScenePath = "Assets/Scenes/GameScene.unity";

    [MenuItem("Eternal Echoes/Setup/Setup Player Movement & Camera")]
    public static void Execute()
    {
        Debug.Log("[PlayerMovementSceneSetup] Setting up Player prefab, stats SO, and GameScene...");

        // 1. Create [PLACEHOLDER] 16x16 dark-fantasy sprite if missing
        CreatePlaceholderSpriteIfNeeded();

        // 2. Create PlayerStats.asset if missing
        EnsureDirectory(Path.GetDirectoryName(PlayerStatsPath));
        var stats = AssetDatabase.LoadAssetAtPath<PlayerStatsSO>(PlayerStatsPath);
        if (stats == null)
        {
            stats = ScriptableObject.CreateInstance<PlayerStatsSO>();
            AssetDatabase.CreateAsset(stats, PlayerStatsPath);
        }

        var inputReader = AssetDatabase.LoadAssetAtPath<InputReader>(InputReaderPath);
        if (inputReader == null)
        {
            Debug.LogError($"[PlayerMovementSceneSetup] Missing InputReader at {InputReaderPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlaceholderSpritePath);

        // 3. Create or update Player.prefab
        EnsureDirectory(Path.GetDirectoryName(PlayerPrefabPath));
        var tempPlayer = new GameObject("Player");
        var sr = tempPlayer.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;

        var rb = tempPlayer.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = tempPlayer.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.75f, 0.5f);
        col.offset = new Vector2(0f, -0.25f);

        var movement = tempPlayer.AddComponent<PlayerMovement>();
        movement.Configure(inputReader, stats);

        var prefab = PrefabUtility.SaveAsPrefabAsset(tempPlayer, PlayerPrefabPath);
        Object.DestroyImmediate(tempPlayer);

        // 4. Wire Player + PixelPerfectCameraFollow in GameScene.unity
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var existingPlayer = GameObject.Find("Player");
        if (existingPlayer != null) Object.DestroyImmediate(existingPlayer);

        var playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        playerInstance.name = "Player";
        playerInstance.transform.position = Vector3.zero;

        var mainCam = Camera.main;
        if (mainCam == null)
        {
            Debug.LogError("[PlayerMovementSceneSetup] Main Camera missing in GameScene!");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var camFollow = mainCam.GetComponent<PixelPerfectCameraFollow>();
        if (camFollow == null) camFollow = mainCam.gameObject.AddComponent<PixelPerfectCameraFollow>();
        camFollow.SetTarget(playerInstance.transform, stats);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[PlayerMovementSceneSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void CreatePlaceholderSpriteIfNeeded()
    {
        if (File.Exists(PlaceholderSpritePath)) return;

        EnsureDirectory(Path.GetDirectoryName(PlaceholderSpritePath));
        var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        var clear = new Color32(0, 0, 0, 0);
        var outline = new Color32(22, 16, 36, 255);
        var cloak = new Color32(104, 66, 168, 255);
        var gold = new Color32(212, 175, 95, 255);

        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                bool inBody = x >= 4 && x <= 11 && y >= 2 && y <= 13;
                bool isBorder = inBody && (x == 4 || x == 11 || y == 2 || y == 13);
                bool isVisor = x >= 6 && x <= 9 && y >= 10 && y <= 11;
                if (!inBody) tex.SetPixel(x, y, clear);
                else if (isBorder) tex.SetPixel(x, y, outline);
                else if (isVisor) tex.SetPixel(x, y, gold);
                else tex.SetPixel(x, y, cloak);
            }
        }

        tex.Apply();
        File.WriteAllBytes(PlaceholderSpritePath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(PlaceholderSpritePath, ImportAssetOptions.ForceUpdate);
    }

    private static void EnsureDirectory(string dir)
    {
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
    }
}
