using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using EternalEchoes.Core;
using EternalEchoes.Movement;

public static class PlayerMovementSceneSetup
{
    private const string HeroArtPath = "Assets/Art/Sprites/Characters/Hero.aseprite";
    private const string PlayerStatsPath = "Assets/ScriptableObjects/Variables/PlayerStats.asset";
    private const string InputReaderPath = "Assets/ScriptableObjects/Core/InputReader.asset";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";
    private const string ScenePath = "Assets/Scenes/GameScene.unity";

    [MenuItem("Eternal Echoes/Setup/Setup Player Movement & Camera")]
    public static void Execute()
    {
        Debug.Log("[PlayerMovementSceneSetup] Setting up Player prefab, stats SO, and GameScene...");

        // 1. Create [PLACEHOLDER] 16x16 dark-fantasy sprite if missing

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

        // First hero frame (Idle_Down); PlayerAnimationSetup takes over once the Animator is wired.
        var sprite = AssetDatabase.LoadAllAssetsAtPath(HeroArtPath).OfType<Sprite>().OrderBy(sp => sp.name.Length).ThenBy(sp => sp.name).First();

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

    private static void EnsureDirectory(string dir)
    {
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
    }
}
