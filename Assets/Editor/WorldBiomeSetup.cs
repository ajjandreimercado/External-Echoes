using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Sequence 5: region biome scenes built from the modular environment library (tilemaps + prefab-style props).
// Each biome is a copy of GameScene (same player, camera, HUD, encounter system) with its own environment painted
// under the "DungeonArt" root, so gameplay code is untouched. Biome scenes are not in Build Settings until approved.
// Batch: Unity -batchmode -executeMethod WorldBiomeSetup.BuildKingdom | CaptureKingdom | BuildCrypt | CaptureCrypt
public static class WorldBiomeSetup
{
    private class Region
    {
        public string tag, scene, layout, shotDir; public float ambient; public Color ambientColor; public (string name, Vector2 center)[] views;
    }

    public const string KingdomScene = "Assets/Scenes/Biomes/Kingdom_Ruins.unity";
    public const string CryptScene = "Assets/Scenes/Biomes/Hollow_Crypt.unity";
    private const string SourceScene = "Assets/Scenes/GameScene.unity";
    private const int PPU = DungeonArtSetup.PPU;

    private static readonly Region Kingdom = new Region
    {
        tag = "Kingdom", scene = KingdomScene, layout = "Assets/Art/Sprites/Kingdom/kingdom_layout.json", shotDir = "docs/art/sequence5/region01/screenshots",
        ambient = 0.68f, ambientColor = new Color(0.74f, 0.74f, 0.92f),   // moonlit exterior
        views = new[] { ("Kingdom_Plaza", new Vector2(0f, 0.5f)), ("Kingdom_CastleGate", new Vector2(0.5f, 19.5f)), ("Kingdom_MainStreet", new Vector2(0f, 11f)),
                        ("Kingdom_Shrine", new Vector2(-20f, 3f)), ("Kingdom_EastStreet", new Vector2(15f, 0.5f)), ("Kingdom_SouthForest", new Vector2(1f, -10.5f)) },
    };

    private static readonly Region Crypt = new Region
    {
        tag = "Crypt", scene = CryptScene, layout = "Assets/Art/Sprites/Crypt/crypt_layout.json", shotDir = "docs/art/sequence5/region02/screenshots",
        ambient = 0.5f, ambientColor = new Color(0.56f, 0.53f, 0.74f),   // style guide: low ambient, warm candle pools (0.42 read too dark for a phone)
        views = new[] { ("Crypt_OssuaryHall", new Vector2(0.5f, 1.5f)), ("Crypt_EffigyChapel", new Vector2(0.5f, 17.5f)), ("Crypt_GalleryNorth", new Vector2(-22.5f, 5.5f)),
                        ("Crypt_GallerySouth", new Vector2(-22.5f, -2.5f)), ("Crypt_Catacomb", new Vector2(21.5f, 2f)), ("Crypt_Entrance", new Vector2(0.5f, -11.5f)) },
    };

    private static Region ByName(string n) => n == "Crypt" ? Crypt : Kingdom;

    [MenuItem("Eternal Echoes/World/Region 01 - Build Forgotten Kingdom Scene")]
    public static void BuildKingdom() => Build(Kingdom);

    [MenuItem("Eternal Echoes/World/Region 02 - Build Hollow Crypt Scene")]
    public static void BuildCrypt() => Build(Crypt);

    private static void Build(Region region)
    {
        DungeonArtSetup.EnsureSortingLayers();
        var data = DungeonArtSetup.Load();
        var layout = JsonUtility.FromJson<DungeonArtSetup.Data>(File.ReadAllText(region.layout));
        Directory.CreateDirectory(Path.GetDirectoryName(region.scene));
        if (File.Exists(region.scene)) AssetDatabase.DeleteAsset(region.scene);
        AssetDatabase.CopyAsset(SourceScene, region.scene);
        var scene = EditorSceneManager.OpenScene(region.scene, OpenSceneMode.Single);
        foreach (var go in scene.GetRootGameObjects().Where(g => g.name == "Room" || g.name == "DungeonArt")) UnityEngine.Object.DestroyImmediate(go);
        int lights = DungeonArtSetup.PaintLayout(data, layout);
        foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            cam.GetUniversalAdditionalCameraData().SetRenderer(-1);
            cam.backgroundColor = DungeonArtSetup.VoidColor;
            cam.transform.position = new Vector3(layout.spawnX, -layout.spawnY, cam.transform.position.z);
            EditorUtility.SetDirty(cam);
        }
        var player = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "Player");
        if (player != null) player.transform.position = new Vector3(layout.spawnX, -layout.spawnY, 0f);
        foreach (var gl in UnityEngine.Object.FindObjectsByType<Light2D>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(l => l.lightType == Light2D.LightType.Global))
        {
            gl.intensity = region.ambient; gl.color = region.ambientColor;
            EditorUtility.SetDirty(gl);
        }
        DungeonAtmosphere.Apply(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[WorldBiomeSetup] {Path.GetFileNameWithoutExtension(region.scene)} built: {layout.props.Length} props, {lights} prop lights.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    // ---------------------------------------------------------------- captures (play mode: point lights only render there)
    private const string CaptureKey = "WorldBiomeSetup.Capture";

    [MenuItem("Eternal Echoes/World/Region 01 - Capture Screenshots (Play Mode)")]
    public static void CaptureKingdom() => StartCapture("Kingdom");

    [MenuItem("Eternal Echoes/World/Region 02 - Capture Screenshots (Play Mode)")]
    public static void CaptureCrypt() => StartCapture("Crypt");

    private static void StartCapture(string region)
    {
        EditorSceneManager.OpenScene(ByName(region).scene, OpenSceneMode.Single);
        SessionState.SetString(CaptureKey, region);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void Hook()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            string region = SessionState.GetString(CaptureKey, "");
            if (state != PlayModeStateChange.EnteredPlayMode || string.IsNullOrEmpty(region)) return;
            int frames = 0;
            EditorApplication.CallbackFunction tick = null;
            tick = () =>
            {
                if (++frames < 40) return;   // let animators, lights and prewarmed particles settle
                EditorApplication.update -= tick;
                SessionState.EraseString(CaptureKey);
                try { Shots(ByName(region)); } catch (Exception e) { Debug.LogException(e); }
                EditorApplication.ExitPlaymode();
                if (Application.isBatchMode) EditorApplication.Exit(0);
            };
            EditorApplication.update += tick;
        };
    }

    private static void Shots(Region region)
    {
        foreach (var follow in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).Where(m => m.GetType().Name == "PixelPerfectCameraFollow"))
            follow.enabled = false;
        var cam = UnityEngine.Object.FindFirstObjectByType<Camera>();
        var ppc = cam.GetComponent<PixelPerfectCamera>(); if (ppc != null) ppc.enabled = false;
        var hud = GameObject.Find("PlayerHUDCanvas"); if (hud != null) hud.SetActive(false);
        Directory.CreateDirectory(region.shotDir);
        var r = JsonUtility.FromJson<DungeonArtSetup.Data>(File.ReadAllText(region.layout)).rooms[0];
        int wT = r.x1 - r.x0 + 1, hT = r.y1 - r.y0 + 2;
        DungeonArtSetup.Shoot(cam, new Vector2((r.x0 + r.x1 + 1) / 2f, -((r.y0 - 1) + (r.y1 + 1)) / 2f), wT * PPU, hT * PPU, 2, $"{region.shotDir}/{region.tag}_Full.png");
        // gameplay-sized views (320x180 = the Pixel Perfect Camera's reference view)
        foreach (var (name, c) in region.views) DungeonArtSetup.Shoot(cam, c, 320, 180, 4, $"{region.shotDir}/{name}.png");
        if (hud != null) hud.SetActive(true);
        if (ppc != null) ppc.enabled = true;
        Debug.Log("[WorldBiomeSetup] Screenshots written to " + region.shotDir);
    }
}
