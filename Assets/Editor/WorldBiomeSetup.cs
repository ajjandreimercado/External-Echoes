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
// Batch: Unity -batchmode -executeMethod WorldBiomeSetup.BuildKingdom | CaptureKingdom | BuildCrypt | CaptureCrypt | BuildForest | CaptureForest | BuildSanctum | CaptureSanctum | BuildThrone | CaptureThrone
public static class WorldBiomeSetup
{
    private class Region
    {
        public string tag, scene, layout, shotDir; public float ambient; public Color ambientColor; public (string name, Vector2 center)[] views;
    }

    public const string KingdomScene = "Assets/Scenes/Biomes/Kingdom_Ruins.unity";
    public const string CryptScene = "Assets/Scenes/Biomes/Hollow_Crypt.unity";
    public const string ForestScene = "Assets/Scenes/Biomes/Weeping_Forest.unity";
    public const string SanctumScene = "Assets/Scenes/Biomes/Sunken_Cathedral.unity";
    public const string ThroneScene = "Assets/Scenes/Biomes/Shattered_Throne.unity";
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

    private static readonly Region Forest = new Region
    {
        tag = "Forest", scene = ForestScene, layout = "Assets/Art/Sprites/Forest/forest_layout.json", shotDir = "docs/art/sequence5/region03/screenshots",
        ambient = 0.6f, ambientColor = new Color(0.66f, 0.6f, 0.86f),   // violet dusk under the canopy
        views = new[] { ("Forest_StoneCircle", new Vector2(0.5f, 0.5f)), ("Forest_ShrineGlade", new Vector2(0f, 16.5f)), ("Forest_Bridge", new Vector2(16.5f, 0.5f)),
                        ("Forest_HollowGrove", new Vector2(-19f, 3f)), ("Forest_FallenGiant", new Vector2(-16f, -5.5f)), ("Forest_SouthRoad", new Vector2(1f, -10.5f)) },
    };

    private static readonly Region Sanctum = new Region
    {
        tag = "Sanctum", scene = SanctumScene, layout = "Assets/Art/Sprites/Sanctum/sanctum_layout.json", shotDir = "docs/art/sequence5/region04/screenshots",
        ambient = 0.6f, ambientColor = new Color(0.30f, 0.44f, 0.42f),   // style guide Sunken Sanctum proposal: #4d716b, 0.5-0.6
        views = new[] { ("Sanctum_Crossing", new Vector2(0.5f, 0.5f)), ("Sanctum_Apse", new Vector2(0.5f, 18.5f)), ("Sanctum_NaveNorth", new Vector2(0.5f, 9.5f)),
                        ("Sanctum_FontChapel", new Vector2(-17.5f, 3.5f)), ("Sanctum_OrganChapel", new Vector2(18.5f, 3.5f)), ("Sanctum_Narthex", new Vector2(0.5f, -8.5f)) },
    };

    private static readonly Region Throne = new Region
    {
        tag = "Throne", scene = ThroneScene, layout = "Assets/Art/Sprites/Throne/throne_layout.json", shotDir = "docs/art/sequence5/region05/screenshots",
        ambient = 0.55f, ambientColor = new Color(0.26f, 0.2f, 0.37f),   // style guide Abyssal Throne proposal: #43325e, 0.45-0.55
        views = new[] { ("Throne_Hall", new Vector2(0.5f, 0.5f)), ("Throne_Dais", new Vector2(0.5f, 14.0f)), ("Throne_FallenKnights", new Vector2(-20.5f, 5.5f)),
                        ("Throne_RiftHall", new Vector2(22.0f, 5.5f)), ("Throne_Antechamber", new Vector2(0.5f, -12.0f)), ("Throne_Arcade", new Vector2(-8.0f, 7.0f)) },
    };

    private static Region ByName(string n) => n == "Crypt" ? Crypt : n == "Forest" ? Forest : n == "Sanctum" ? Sanctum : n == "Throne" ? Throne : Kingdom;

    [MenuItem("Eternal Echoes/World/Region 01 - Build Forgotten Kingdom Scene")]
    public static void BuildKingdom() => Build(Kingdom);

    [MenuItem("Eternal Echoes/World/Region 02 - Build Hollow Crypt Scene")]
    public static void BuildCrypt() => Build(Crypt);

    [MenuItem("Eternal Echoes/World/Region 03 - Build Weeping Forest Scene")]
    public static void BuildForest() => Build(Forest);

    [MenuItem("Eternal Echoes/World/Region 04 - Build Sunken Cathedral Scene")]
    public static void BuildSanctum() => Build(Sanctum);

    [MenuItem("Eternal Echoes/World/Region 05 - Build Shattered Throne Scene")]
    public static void BuildThrone() => Build(Throne);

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

    [MenuItem("Eternal Echoes/World/Region 03 - Capture Screenshots (Play Mode)")]
    public static void CaptureForest() => StartCapture("Forest");

    [MenuItem("Eternal Echoes/World/Region 04 - Capture Screenshots (Play Mode)")]
    public static void CaptureSanctum() => StartCapture("Sanctum");

    [MenuItem("Eternal Echoes/World/Region 05 - Capture Screenshots (Play Mode)")]
    public static void CaptureThrone() => StartCapture("Throne");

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
