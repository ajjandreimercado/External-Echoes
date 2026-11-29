using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using EternalEchoes.Visual;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering.Universal;

// Sequence 4 verification in play mode with the existing player and controls: a virtual gamepad drives the same
// Input System actions the on-screen joystick and buttons use. Results go to docs/art/sequence4/playtest_*.md.
// Batch: Unity -batchmode -executeMethod DungeonPlayTest.Run -playTestScene GameScene|LastHavenHub
public static class DungeonPlayTest
{
    private const string Key = "DungeonPlayTest.Scene";
    private static string OutDir = "docs/art/sequence4";   // Sequence 5 biomes report to docs/art/sequence5/<region>
    private class Step { public float duration; public Action start, end; public bool started; public float t0; }

    private static readonly List<string> Report = new List<string>();
    private static int _errors;
    private static Gamepad _pad;

    [MenuItem("Eternal Echoes/Dungeon Art/6 Play-Test GameScene")]
    public static void RunGameScene() => Start("GameScene");

    [MenuItem("Eternal Echoes/Dungeon Art/7 Play-Test Hub Portal")]
    public static void RunHub() => Start("LastHavenHub");

    [MenuItem("Eternal Echoes/World/Region 01 - Play-Test Forgotten Kingdom")]
    public static void RunKingdom() => Start("Biomes/Kingdom_Ruins");

    [MenuItem("Eternal Echoes/World/Region 02 - Play-Test Hollow Crypt")]
    public static void RunCrypt() => Start("Biomes/Hollow_Crypt");

    [MenuItem("Eternal Echoes/World/Region 03 - Play-Test Weeping Forest")]
    public static void RunForest() => Start("Biomes/Weeping_Forest");

    [MenuItem("Eternal Echoes/World/Region 04 - Play-Test Sunken Cathedral")]
    public static void RunSanctum() => Start("Biomes/Sunken_Cathedral");

    [MenuItem("Eternal Echoes/World/Region 05 - Play-Test Shattered Throne")]
    public static void RunThrone() => Start("Biomes/Shattered_Throne");

    public static void Run()
    {
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-playTestScene");
        Start(i >= 0 && i + 1 < args.Length ? args[i + 1] : "GameScene");
    }

    private static void Start(string scene)
    {
        EditorSceneManager.OpenScene($"Assets/Scenes/{scene}.unity", OpenSceneMode.Single);
        SessionState.SetString(Key, scene);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void Hook()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state != PlayModeStateChange.EnteredPlayMode) return;
            string scene = SessionState.GetString(Key, "");
            if (string.IsNullOrEmpty(scene)) return;
            SessionState.EraseString(Key);
            bool kingdom = scene.EndsWith("Kingdom_Ruins"), crypt = scene.EndsWith("Hollow_Crypt"), forest = scene.EndsWith("Weeping_Forest"), sanctum = scene.EndsWith("Sunken_Cathedral"), throne = scene.EndsWith("Shattered_Throne");
            OutDir = kingdom ? "docs/art/sequence5/region01" : crypt ? "docs/art/sequence5/region02" : forest ? "docs/art/sequence5/region03" : sanctum ? "docs/art/sequence5/region04" : throne ? "docs/art/sequence5/region05" : "docs/art/sequence4";
            Directory.CreateDirectory($"{OutDir}/playtest");
            Report.Clear(); _errors = 0;
            Application.logMessageReceived += (msg, stack, type) =>
            {
                if (type != LogType.Exception && type != LogType.Error) return;
                if (stack != null && stack.Contains("UnityEditor.Search")) { Report.Add("- note: ignored Unity Search indexer startup exception (editor-only, unrelated to the game)"); return; }
                _errors++; Report.Add($"- LOG {type}: {msg}");
            };
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;   // batch editor has no focused window
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            _pad = InputSystem.AddDevice<Gamepad>();
            var steps = kingdom ? KingdomSteps() : crypt ? CryptSteps() : forest ? ForestSteps() : sanctum ? SanctumSteps() : throne ? ThroneSteps() : scene == "GameScene" ? GameSceneSteps() : HubSteps();
            int index = 0, settle = 0;
            EditorApplication.CallbackFunction tick = null;
            tick = () =>
            {
                if (++settle < 20) return;
                if (index >= steps.Count)
                {
                    EditorApplication.update -= tick;
                    Finish(scene);
                    return;
                }
                var s = steps[index];
                if (!s.started) { s.started = true; s.t0 = Time.realtimeSinceStartup; s.start?.Invoke(); }
                if (Time.realtimeSinceStartup - s.t0 >= s.duration) { s.end?.Invoke(); index++; }
            };
            EditorApplication.update += tick;
        };
    }

    // ---------------------------------------------------------------- helpers
    private static GameObject Player => GameObject.Find("Player");
    private static Vector2 P => Player.transform.position;
    private static void Stick(Vector2 v) => InputSystem.QueueStateEvent(_pad, new GamepadState { leftStick = v });
    private static void Press(GamepadButton b) => InputSystem.QueueStateEvent(_pad, new GamepadState().WithButton(b));
    private static void Teleport(Vector2 p)
    {
        var rb = Player.GetComponent<Rigidbody2D>();
        rb.position = p; rb.linearVelocity = Vector2.zero; Player.transform.position = p;
    }
    private static void Check(string name, bool pass, string detail) => Report.Add($"- [{(pass ? "PASS" : "FAIL")}] {name}: {detail}");
    private static Step S(float d, Action start = null, Action end = null) => new Step { duration = d, start = start, end = end };
    private static Camera Cam => UnityEngine.Object.FindFirstObjectByType<Camera>();

    private static void Shot(string file, Vector2 center, int w = 320, int h = 180, int scale = 4)
    {
        var cam = Cam;
        var ppc = cam.GetComponent<PixelPerfectCamera>();
        bool ppcOn = ppc != null && ppc.enabled; if (ppc != null) ppc.enabled = false;
        Vector3 pos = cam.transform.position; float size = cam.orthographicSize;
        DungeonArtSetup.Shoot(cam, center, w, h, scale, $"{OutDir}/{file}");
        cam.transform.position = pos; cam.orthographicSize = size;
        if (ppc != null) ppc.enabled = ppcOn;
    }

    /// <summary>HUD capture: the overlay canvas is pointed at the camera only for the render, then restored.</summary>
    private static void HudShot(string file, int w, int h)
    {
        var canvas = GameObject.Find("PlayerHUDCanvas").GetComponent<Canvas>();
        var cam = Cam;
        var ppc = cam.GetComponent<PixelPerfectCamera>(); if (ppc != null) ppc.enabled = false;
        var oldMode = canvas.renderMode;
        canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam; canvas.planeDistance = 1f;
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt; cam.orthographicSize = 5.625f;
        cam.transform.position = new Vector3(P.x, P.y, cam.transform.position.z);
        Canvas.ForceUpdateCanvases();
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false); tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
        File.WriteAllBytes($"{OutDir}/{file}", tex.EncodeToPNG());
        cam.targetTexture = null; RenderTexture.active = null; rt.Release();
        canvas.renderMode = oldMode;
        if (ppc != null) ppc.enabled = true;
    }

    private static void Perf(string label)
    {
        var cam = Cam;
        var ppc = cam.GetComponent<PixelPerfectCamera>(); if (ppc != null) ppc.enabled = false;
        var rt = new RenderTexture(1280, 720, 24); cam.targetTexture = rt; cam.orthographicSize = 5.625f;
        cam.transform.position = new Vector3(P.x, P.y, cam.transform.position.z);
        cam.Render();
        cam.targetTexture = null; rt.Release(); if (ppc != null) ppc.enabled = true;
        float halfH = 5.625f, halfW = halfH * 16f / 9f;
        var view = new Rect(P.x - halfW, P.y - halfH, halfW * 2, halfH * 2);
        var lights = UnityEngine.Object.FindObjectsByType<Light2D>(FindObjectsSortMode.None).Where(l => l.lightType != Light2D.LightType.Global).ToArray();
        int onScreen = lights.Count(l => { var r = l.pointLightOuterRadius; var lp = (Vector2)l.transform.position; return lp.x + r > view.xMin && lp.x - r < view.xMax && lp.y + r > view.yMin && lp.y - r < view.yMax; });
        int shadowLights = lights.Count(l => l.shadowsEnabled);
        var systems = UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None);
        int alive = systems.Sum(s => s.particleCount), cap = systems.Sum(s => s.main.maxParticles);
        // runtime GPU size of the dungeon sheets: RGBA32, uncompressed, no mips (the import settings)
        long texBytes = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/Sprites/Dungeon", "Assets/Art/Sprites/Kingdom", "Assets/Art/Sprites/Crypt", "Assets/Art/Sprites/Forest", "Assets/Art/Sprites/Sanctum", "Assets/Art/Sprites/Throne" })
            .Select(g => AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(g))).Where(t => t != null).Sum(t => (long)t.width * t.height * 4);
        Report.Add($"- PERF {label}: {ViewCost(view)} " +
                   $"pointLights={lights.Length} (on screen {onScreen}, shadow-casting {shadowLights}) particleSystems={systems.Length} alive={alive}/cap {cap} " +
                   $"shadowCasters={UnityEngine.Object.FindObjectsByType<ShadowCaster2D>(FindObjectsSortMode.None).Length} environmentTextures={texBytes / 1024}KB");
    }

    /// <summary>Counted cost of the view: renderers whose bounds intersect it, grouped by kind (batch counts need the device Profiler).</summary>
    private static string ViewCost(Rect view)
    {
        bool In(Bounds b) => b.max.x > view.xMin && b.min.x < view.xMax && b.max.y > view.yMin && b.min.y < view.yMax;
        var srs = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(r => r.enabled && r.sprite != null && In(r.bounds)).ToArray();
        int unlit = srs.Count(r => r.sharedMaterial != null && r.sharedMaterial.name.Contains("Unlit"));
        int tilemaps = UnityEngine.Object.FindObjectsByType<UnityEngine.Tilemaps.TilemapRenderer>(FindObjectsSortMode.None).Count(r => r.enabled);
        var mats = srs.Select(r => r.sharedMaterial).Distinct().Count();
        var texs = srs.Select(r => r.sprite.texture).Distinct().Count();
        return $"spritesInView={srs.Length} (unlit {unlit}) tilemapRenderers={tilemaps} distinctMaterials={mats} distinctTextures={texs}";
    }

    // ---------------------------------------------------------------- GameScene: movement, collision, sorting, HUD, perf
    private static List<Step> GameSceneSteps()
    {
        Vector2 a = default, b = default, c = default;
        return new List<Step>
        {
            S(0.3f, () => { a = P; Shot("playtest/GameScene_Start.png", P); }),
            S(1.0f, () => Stick(Vector2.right), () => { b = P; Stick(Vector2.zero); Check("Move right with the stick", b.x - a.x > 1f, $"x {a.x:F2} -> {b.x:F2}"); }),
            S(0.2f, () => Teleport(new Vector2(-4.5f, 3.0f))),   // clear lane to the back wall, away from the sentinels
            S(1.8f, () => Stick(Vector2.up), () => c = P),
            S(0.6f, null, () => { var d = P; Stick(Vector2.zero);
                Check("Back wall blocks the player", d.y < 7.01f && Mathf.Abs(d.y - c.y) < 0.05f, $"stopped at y {d.y:F2} (wall face starts at 7.0)"); }),
            S(0.2f, () => Teleport(new Vector2(-8.6f, -0.6f))),
            S(1.6f, () => Stick(Vector2.left), () => { var d = P; Stick(Vector2.zero);
                Check("Pillar footprint blocks the player", d.x > -10.0f, $"stopped at x {d.x:F2} (pillar at -10.5; open floor would allow -11.6)"); }),
            S(0.4f, () => Teleport(new Vector2(-10.5f, 0.15f)), () => Shot("playtest/Sort_BehindPillar.png", new Vector2(-8.5f, 0.5f))),
            S(0.4f, () => Teleport(new Vector2(-10.5f, -1.15f)), () => Shot("playtest/Sort_InFrontOfPillar.png", new Vector2(-8.5f, 0.5f))),
            S(0.4f, () => Teleport(new Vector2(-3.0f, -6.45f)), () => Shot("playtest/Sort_SouthWallLip.png", new Vector2(-1f, -4.5f))),
            S(0.4f, () => Teleport(new Vector2(0.5f, -3.2f)), () => Shot("playtest/Sort_UnderForegroundArch.png", new Vector2(0.5f, -3.5f))),
            S(0.4f, () => Teleport(new Vector2(-0.35f, -3.7f)), () => Shot("playtest/Sort_BehindArchPost.png", new Vector2(0.5f, -3.5f))),
            S(0.4f, () => Teleport(new Vector2(0f, 0f))),
            S(0.15f, () => Press(GamepadButton.South), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.6f, null, () => Check("Attack button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.1f, () => Press(GamepadButton.West), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.8f, null, () => Check("Dodge button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () => { HudShot("playtest/HUD_16x9.png", 1280, 720); HudShot("playtest/HUD_20x9.png", 1600, 720); }),
            S(0.2f, null, () => Perf("GameScene arena, view centred on spawn")),
            S(0.3f, () => Teleport(new Vector2(-8f, 4f)), () => Perf("GameScene arena, view at the rear brazier corner")),
            S(0.3f, null, () => Shot("playtest/GameScene_Atmosphere.png", new Vector2(-6f, 3f))),
        };
    }

    // ---------------------------------------------------------------- Hub: portal activation / deactivation, collider preserved
    private static List<Step> HubSteps()
    {
        GameObject portal = null; PortalVisualController ctrl = null; Animator anim = null;
        float dist() => Vector2.Distance(P, portal.transform.position);
        return new List<Step>
        {
            S(0.3f, () =>
            {
                portal = GameObject.Find("ExpeditionPortal"); ctrl = portal.GetComponent<PortalVisualController>(); anim = portal.GetComponent<Animator>();
                var col = portal.GetComponent<CircleCollider2D>();
                Check("Portal trigger collider preserved", col != null && col.isTrigger && Mathf.Approximately(col.radius, 1f), col == null ? "missing" : $"trigger={col.isTrigger} radius={col.radius}");
                Teleport((Vector2)portal.transform.position + new Vector2(-6.5f, 0f));
            }),
            S(0.8f, null, () => { Check("Portal dormant while the player is far", !ctrl.IsActive && anim.GetCurrentAnimatorStateInfo(0).IsName("Dormant"), $"distance {dist():F2}");
                Shot("playtest/Portal_Dormant.png", (Vector2)portal.transform.position + new Vector2(-1.5f, 1f)); }),
            S(1.6f, () => Stick(Vector2.right), () => Stick(Vector2.zero)),
            S(0.15f, null, () => Shot("playtest/Portal_Activating.png", (Vector2)portal.transform.position + new Vector2(-1.5f, 1f))),
            S(0.9f, null, () => { Check("Walking up with the stick activates the portal", ctrl.IsActive && anim.GetCurrentAnimatorStateInfo(0).IsName("Active"), $"distance {dist():F2}");
                Shot("playtest/Portal_Active.png", (Vector2)portal.transform.position + new Vector2(-1.5f, 1f)); }),
            S(1.8f, () => Stick(Vector2.left), () => Stick(Vector2.zero)),
            S(0.12f, null, () => Shot("playtest/Portal_Deactivating.png", (Vector2)portal.transform.position + new Vector2(-1.5f, 1f))),
            S(1.0f, null, () => Check("Walking away deactivates the portal", !ctrl.IsActive && anim.GetCurrentAnimatorStateInfo(0).IsName("Dormant"), $"distance {dist():F2}")),
            S(0.2f, null, () => Perf("LastHavenHub, view on portal")),
            S(0.2f, () => Teleport(new Vector2(-6f, 0f))),
            S(3.5f, () => Stick(Vector2.up), () => { var d = P; Stick(Vector2.zero);
                Check("Hub back wall blocks the player (existing hub room)", d.y < 8f, $"stopped at y {d.y:F2}"); }),
        };
    }

    // ---------------------------------------------------------------- Region 01: Forgotten Kingdom exterior (world y = -data y)
    private static List<Step> KingdomSteps()
    {
        Vector2 a = default, c = default;
        GameObject tree = null;
        return new List<Step>
        {
            S(0.3f, () => { a = P; Shot("playtest/Kingdom_Start.png", P); }),
            S(1.0f, () => Stick(Vector2.right), () => { var b = P; Stick(Vector2.zero); Check("Move right with the stick", b.x - a.x > 1f, $"x {a.x:F2} -> {b.x:F2}"); a = b; }),
            S(1.0f, () => Stick(new Vector2(-0.7f, 0.7f)), () => { var b = P; Stick(Vector2.zero); Check("Diagonal move with the stick", b.x < a.x - 0.5f && b.y > a.y + 0.5f, $"({a.x:F2},{a.y:F2}) -> ({b.x:F2},{b.y:F2})"); }),
            S(0.2f, () => Teleport(new Vector2(-7.0f, 18.5f))),
            S(2.0f, () => Stick(Vector2.up), () => c = P),
            S(0.5f, null, () => { var d = P; Stick(Vector2.zero);
                Check("Castle wall blocks the player", d.y < 22.01f && Mathf.Abs(d.y - c.y) < 0.05f, $"stopped at y {d.y:F2} (wall face starts at 22.0)"); }),
            S(0.2f, () => Teleport(new Vector2(0.5f, 19.6f))),
            S(1.6f, () => Stick(Vector2.up), () => { var d = P; Stick(Vector2.zero);
                Check("Castle gate is solid (no walking into the void)", d.y < 22.01f, $"stopped at y {d.y:F2}"); }),
            S(0.2f, () => Teleport(new Vector2(-6.0f, 4.6f))),
            S(1.6f, () => Stick(Vector2.up), () => { var d = P; Stick(Vector2.zero);
                Check("House footprint blocks the player", d.y < 6.15f, $"stopped at y {d.y:F2} (house front at 6.1)"); }),
            S(0.2f, () => Teleport(new Vector2(-25.0f, -1.0f))),
            S(1.6f, () => Stick(Vector2.left), () => { var d = P; Stick(Vector2.zero);
                Check("West forest canopy bounds the map", d.x > -27.01f, $"stopped at x {d.x:F2} (canopy starts at -27.0)"); }),
            S(0.2f, () => Teleport(new Vector2(-0.5f, -12.5f))),
            S(1.8f, () => Stick(Vector2.down), () => { var d = P; Stick(Vector2.zero);
                Check("South forest canopy bounds the map", d.y > -15.01f, $"stopped at y {d.y:F2} (canopy starts at -15.0)"); }),
            S(0.2f, () =>
            {
                tree = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Select(r => r.gameObject)
                    .Where(g => g.name == "Tree_Overgrown").OrderBy(g => Vector2.Distance(g.transform.position, Vector2.zero))
                    .First(g => !Blocked((Vector2)g.transform.position + new Vector2(0f, 1.0f)) && !Blocked((Vector2)g.transform.position + new Vector2(0f, -0.9f)));
                Teleport((Vector2)tree.transform.position + new Vector2(0f, 1.0f));
            }, () => Shot("playtest/Kingdom_Sort_BehindTree.png", (Vector2)tree.transform.position + new Vector2(0f, 1.5f))),
            S(0.3f, () => Teleport((Vector2)tree.transform.position + new Vector2(0f, -0.9f)), () => Shot("playtest/Kingdom_Sort_InFrontOfTree.png", (Vector2)tree.transform.position + new Vector2(0f, 1.5f))),
            S(0.3f, () => Teleport(new Vector2(-6.0f, 8.4f)), () => Shot("playtest/Kingdom_Sort_BehindHouse.png", new Vector2(-6.0f, 8.0f))),
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () =>
            {
                var sentinels = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.parent == null && t.name.StartsWith("SkeletonSentinel")).ToArray();
                Check("Encounter enemies stand on open plaza floor", sentinels.All(t => !Blocked(t.position)), string.Join(", ", sentinels.Select(t => $"{t.name} ({t.position.x:F1},{t.position.y:F1})")));
                bool clear = true;
                for (float x = -5.5f; x <= 5.5f; x += 0.5f) for (float y = -3f; y <= 3f; y += 0.5f) clear &= !Blocked(new Vector2(x, y));
                Check("Encounter spawn box (|x|<=5.5, |y|<=3) has no static colliders", clear, "sampled every 0.5 units");
            }),
            S(0.15f, () => Press(GamepadButton.South), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.6f, null, () => Check("Attack button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.1f, () => Press(GamepadButton.West), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.8f, null, () => Check("Dodge button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () => HudShot("playtest/Kingdom_HUD_16x9.png", 1280, 720)),
            S(0.2f, null, () => Perf("Kingdom, view on the plaza (spawn)")),
            S(0.3f, () => Teleport(new Vector2(-20f, 3f)), () => Perf("Kingdom, view on the wayside shrine")),
            S(0.3f, () => Teleport(new Vector2(0.5f, 19.5f)), () => Perf("Kingdom, view on the castle gate")),
        };
    }

    // ---------------------------------------------------------------- Region 02: Hollow Crypt interior (world y = -data y)
    private static bool Blocked(Vector2 at) => Physics2D.OverlapPointAll(at).Any(col => !col.isTrigger && (col.attachedRigidbody == null || col.attachedRigidbody.bodyType == RigidbodyType2D.Static));

    private static List<Step> CryptSteps()
    {
        Vector2 a = default, c = default;
        Step Push(string name, Vector2 from, Vector2 dir, float secs, Func<Vector2, bool> pass, string expect) => S(secs, () => { Teleport(from); Stick(dir); },
            () => { var d = P; Stick(Vector2.zero); Check(name, pass(d), $"({from.x:F1},{from.y:F1}) -> ({d.x:F2},{d.y:F2}); {expect}"); });
        return new List<Step>
        {
            S(0.3f, () => { a = P; Shot("playtest/Crypt_Start.png", P); }),
            S(1.0f, () => Stick(Vector2.right), () => { var b = P; Stick(Vector2.zero); Check("Move right with the stick", b.x - a.x > 1f, $"x {a.x:F2} -> {b.x:F2}"); }),
            S(0.2f, () => Teleport(new Vector2(-6.0f, 2.5f))),
            S(1.6f, () => Stick(Vector2.up), () => c = P),
            S(0.5f, null, () => { var d = P; Stick(Vector2.zero);
                Check("Ossuary wall blocks the player", d.y < 5.01f && Mathf.Abs(d.y - c.y) < 0.05f, $"stopped at y {d.y:F2} (wall face starts at 5.0)"); }),
            Push("Sealed chapel gate is solid", new Vector2(0.5f, 17.5f), Vector2.up, 1.6f, d => d.y < 20.01f, "gate face starts at 20.0"),
            Push("Central burial wall blocks the south aisle", new Vector2(-25.5f, -3.5f), Vector2.up, 1.6f, d => d.y < -1.99f, "wall face starts at -2.0"),
            Push("West corridor leads into the burial gallery", new Vector2(-8.0f, -0.5f), Vector2.left, 2.2f, d => d.x < -13.5f, "gallery begins at x -13"),
            Push("East corridor leads into the catacomb", new Vector2(9.0f, -0.5f), Vector2.right, 2.2f, d => d.x > 13.5f, "catacomb begins at x 14"),
            Push("North corridor leads into the effigy chapel", new Vector2(0.5f, 4.5f), Vector2.up, 2.6f, d => d.y > 12.5f, "chapel begins at y 12"),
            Push("South corridor leads to the entrance", new Vector2(0.5f, -5.5f), Vector2.down, 1.8f, d => d.y < -10.5f, "entrance begins at y -11"),
            S(0.4f, () => Teleport(new Vector2(8.5f, 3.4f)), () => Shot("playtest/Crypt_Sort_BehindBonePillar.png", new Vector2(8.0f, 3.0f))),
            S(0.4f, () => Teleport(new Vector2(8.5f, 1.6f)), () => Shot("playtest/Crypt_Sort_InFrontOfBonePillar.png", new Vector2(8.0f, 3.0f))),
            S(0.4f, () => Teleport(new Vector2(-22.5f, -2.3f)), () => Shot("playtest/Crypt_Sort_BelowBurialWall.png", new Vector2(-22.5f, -1.0f))),
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () =>
            {
                var sentinels = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.parent == null && t.name.StartsWith("SkeletonSentinel")).ToArray();
                Check("Encounter enemies stand on open hall floor", sentinels.All(t => !Blocked(t.position)), string.Join(", ", sentinels.Select(t => $"{t.name} ({t.position.x:F1},{t.position.y:F1})")));
                bool clear = true;
                for (float x = -5.5f; x <= 5.5f; x += 0.5f) for (float y = -3f; y <= 3f; y += 0.5f) clear &= !Blocked(new Vector2(x, y));
                Check("Encounter spawn box (|x|<=5.5, |y|<=3) has no static colliders", clear, "sampled every 0.5 units");
            }),
            S(0.15f, () => Press(GamepadButton.South), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.6f, null, () => Check("Attack button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.1f, () => Press(GamepadButton.West), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.8f, null, () => Check("Dodge button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () => HudShot("playtest/Crypt_HUD_16x9.png", 1280, 720)),
            S(0.2f, null, () => Perf("Crypt, view on the ossuary hall (spawn)")),
            S(0.3f, () => Teleport(new Vector2(0.5f, 17.0f)), () => Perf("Crypt, view on the effigy chapel")),
            S(0.3f, () => Teleport(new Vector2(-22.5f, 4.5f)), () => Perf("Crypt, view on the burial gallery")),
        };
    }

    // ---------------------------------------------------------------- Region 03: Weeping Forest exterior (world y = -data y)
    private static List<Step> ForestSteps()
    {
        Vector2 a = default;
        GameObject willow = null;
        Step Push(string name, Vector2 from, Vector2 dir, float secs, Func<Vector2, bool> pass, string expect) => S(secs, () => { Teleport(from); Stick(dir); },
            () => { var d = P; Stick(Vector2.zero); Check(name, pass(d), $"({from.x:F1},{from.y:F1}) -> ({d.x:F2},{d.y:F2}); {expect}"); });
        return new List<Step>
        {
            S(0.3f, () => { a = P; Shot("playtest/Forest_Start.png", P); }),
            S(1.0f, () => Stick(Vector2.right), () => { var b = P; Stick(Vector2.zero); Check("Move right with the stick", b.x - a.x > 1f, $"x {a.x:F2} -> {b.x:F2}"); }),
            Push("The plank bridge carries the player across the bog", new Vector2(9.0f, 0.0f), Vector2.right, 4.0f, d => d.x > 22.0f, "bog spans x 11-22"),
            Push("Bridge north rail blocks (no stepping into the bog)", new Vector2(16.5f, 0.0f), Vector2.up, 1.0f, d => d.y < 1.01f, "rail starts at y 1.0"),
            Push("Bridge south rail blocks", new Vector2(16.5f, 0.0f), Vector2.down, 1.0f, d => d.y > -1.01f, "rail starts at y -1.0"),
            Push("Bog water is solid from the shore", new Vector2(9.0f, -4.0f), Vector2.right, 1.6f, d => d.x < 11.01f, "water starts at x 11.0"),
            Push("West forest canopy bounds the map", new Vector2(-25.0f, -1.0f), Vector2.left, 1.6f, d => d.x > -27.01f, "canopy starts at -27.0"),
            Push("South forest canopy bounds the map", new Vector2(1.0f, -12.5f), Vector2.down, 1.8f, d => d.y > -15.01f, "canopy starts at -15.0"),
            Push("North path reaches the weeping shrine", new Vector2(-0.0f, 9.5f), Vector2.up, 3.0f, d => d.y > 17.5f, "shrine glade at y 18+"),
            S(0.4f, () => Teleport(new Vector2(3.6f, 7.7f)), () => Shot("playtest/Forest_Sort_BehindStandingStone.png", new Vector2(3.6f, 7.0f))),
            S(0.4f, () => Teleport(new Vector2(3.6f, 6.1f)), () => Shot("playtest/Forest_Sort_InFrontOfStandingStone.png", new Vector2(3.6f, 7.0f))),
            S(0.3f, () =>
            {
                willow = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Select(r => r.gameObject)
                    .Where(g => g.name == "Willow_Weeping").OrderBy(g => Vector2.Distance(g.transform.position, new Vector2(6.0f, 16.6f)))   // the open glade willow, no crowns in front
                    .First(g => !Blocked((Vector2)g.transform.position + new Vector2(0f, 1.0f)) && !Blocked((Vector2)g.transform.position + new Vector2(0f, -0.9f)));
                Teleport((Vector2)willow.transform.position + new Vector2(0f, 1.0f));
            }, () => Shot("playtest/Forest_Sort_BehindWillow.png", (Vector2)willow.transform.position + new Vector2(0f, 1.5f))),
            S(0.3f, () => Teleport((Vector2)willow.transform.position + new Vector2(0f, -0.9f)), () => Shot("playtest/Forest_Sort_InFrontOfWillow.png", (Vector2)willow.transform.position + new Vector2(0f, 1.5f))),
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () =>
            {
                var sentinels = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.parent == null && t.name.StartsWith("SkeletonSentinel")).ToArray();
                Check("Encounter enemies stand on open clearing floor", sentinels.All(t => !Blocked(t.position)), string.Join(", ", sentinels.Select(t => $"{t.name} ({t.position.x:F1},{t.position.y:F1})")));
                bool clear = true;
                for (float x = -5.5f; x <= 5.5f; x += 0.5f) for (float y = -3f; y <= 3f; y += 0.5f) clear &= !Blocked(new Vector2(x, y));
                Check("Encounter spawn box (|x|<=5.5, |y|<=3) has no static colliders", clear, "sampled every 0.5 units");
            }),
            S(0.15f, () => Press(GamepadButton.South), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.6f, null, () => Check("Attack button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.1f, () => Press(GamepadButton.West), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.8f, null, () => Check("Dodge button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () => HudShot("playtest/Forest_HUD_16x9.png", 1280, 720)),
            S(0.2f, null, () => Perf("Forest, view on the stone circle (spawn)")),
            S(0.3f, () => Teleport(new Vector2(16.5f, 0f)), () => Perf("Forest, view on the bridge")),
            S(0.3f, () => Teleport(new Vector2(-19f, 3f)), () => Perf("Forest, view on the hollow-tree grove")),
        };
    }

    // ---------------------------------------------------------------- Region 04: Sunken Cathedral interior (world y = -data y)
    private static List<Step> SanctumSteps()
    {
        Vector2 a = default;
        Step Push(string name, Vector2 from, Vector2 dir, float secs, Func<Vector2, bool> pass, string expect) => S(secs, () => { Teleport(from); Stick(dir); },
            () => { var d = P; Stick(Vector2.zero); Check(name, pass(d), $"({from.x:F1},{from.y:F1}) -> ({d.x:F2},{d.y:F2}); {expect}"); });
        return new List<Step>
        {
            S(0.3f, () => { a = P; Shot("playtest/Sanctum_Start.png", P); }),
            S(1.0f, () => Stick(Vector2.right), () => { var b = P; Stick(Vector2.zero); Check("Move right with the stick", b.x - a.x > 1f, $"x {a.x:F2} -> {b.x:F2}"); }),
            Push("West causeway crosses the water to the font chapel", new Vector2(-9.5f, 3.0f), Vector2.left, 2.2f, d => d.x < -15.5f, "chapel begins at x -15"),
            Push("East causeway crosses the water to the organ chapel", new Vector2(9.5f, 3.0f), Vector2.right, 2.2f, d => d.x > 15.5f, "chapel begins at x 15"),
            Push("Aisle water channel is solid", new Vector2(-9.6f, -6.0f), Vector2.left, 1.4f, d => d.x > -10.05f, "water starts at x -10.0"),
            Push("Nave leads up into the apse", new Vector2(-1.5f, 2.5f), Vector2.up, 4.0f, d => d.y > 14.5f, "apse begins at y 14"),
            Push("Rose-window wall blocks the player", new Vector2(-1.8f, 18.2f), Vector2.up, 1.2f, d => d.y < 20.01f, "wall face starts at 20.0"),
            Push("Nave leads down into the narthex", new Vector2(0.5f, -5.0f), Vector2.down, 1.8f, d => d.y < -8.5f, "narthex begins at y -8"),
            S(0.4f, () => Teleport(new Vector2(8.5f, -4.6f)), () => Shot("playtest/Sanctum_Sort_BehindPillar.png", new Vector2(8.0f, -4.5f))),
            S(0.4f, () => Teleport(new Vector2(8.5f, -6.4f)), () => Shot("playtest/Sanctum_Sort_InFrontOfPillar.png", new Vector2(8.0f, -4.5f))),
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () =>
            {
                var sentinels = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.parent == null && t.name.StartsWith("SkeletonSentinel")).ToArray();
                Check("Encounter enemies stand on open nave floor", sentinels.All(t => !Blocked(t.position)), string.Join(", ", sentinels.Select(t => $"{t.name} ({t.position.x:F1},{t.position.y:F1})")));
                bool clear = true;
                for (float x = -5.5f; x <= 5.5f; x += 0.5f) for (float y = -3f; y <= 3f; y += 0.5f) clear &= !Blocked(new Vector2(x, y));
                Check("Encounter spawn box (|x|<=5.5, |y|<=3) has no static colliders", clear, "sampled every 0.5 units");
            }),
            S(0.15f, () => Press(GamepadButton.South), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.6f, null, () => Check("Attack button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.1f, () => Press(GamepadButton.West), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.8f, null, () => Check("Dodge button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () => HudShot("playtest/Sanctum_HUD_16x9.png", 1280, 720)),
            S(0.2f, null, () => Perf("Cathedral, view on the crossing (spawn)")),
            S(0.3f, () => Teleport(new Vector2(0.5f, 16.0f)), () => Perf("Cathedral, view on the apse")),
            S(0.3f, () => Teleport(new Vector2(-17.5f, 1.5f)), () => Perf("Cathedral, view on the font chapel")),
        };
    }

    // ---------------------------------------------------------------- Region 05: Shattered Throne boss arena (world y = -data y)
    private static List<Step> ThroneSteps()
    {
        Vector2 a = default;
        Step Push(string name, Vector2 from, Vector2 dir, float secs, Func<Vector2, bool> pass, string expect) => S(secs, () => { Teleport(from); Stick(dir); },
            () => { var d = P; Stick(Vector2.zero); Check(name, pass(d), $"({from.x:F1},{from.y:F1}) -> ({d.x:F2},{d.y:F2}); {expect}"); });
        return new List<Step>
        {
            S(0.3f, () => { a = P; Shot("playtest/Throne_Start.png", P); }),
            S(1.0f, () => Stick(Vector2.right), () => { var b = P; Stick(Vector2.zero); Check("Move right with the stick", b.x - a.x > 1f, $"x {a.x:F2} -> {b.x:F2}"); }),
            Push("The carpet leads to the dais, which blocks the player", new Vector2(0.5f, 6.0f), Vector2.up, 2.6f, d => d.y > 10f && d.y < 12.6f, "dais front at y 12.5"),
            Push("The torn wall behind the throne is solid", new Vector2(3.6f, 14.2f), Vector2.up, 1.2f, d => d.y < 16.01f, "wall face starts at 16.0"),
            Push("West corridor leads into the hall of fallen knights", new Vector2(-8.0f, 5.5f), Vector2.left, 2.6f, d => d.x < -16f, "hall begins at x -15"),
            Push("East corridor leads into the rift hall and the abyss stops the player", new Vector2(9.0f, 5.5f), Vector2.right, 3.0f, d => d.x > 16f && d.x < 21.01f, "abyss starts at x 21"),
            Push("Carpet leads south into the antechamber", new Vector2(0.5f, -3.0f), Vector2.down, 2.6f, d => d.y < -10.5f, "antechamber begins at y -10"),
            S(0.4f, () => Teleport(new Vector2(-9.5f, -3.1f)), () => Shot("playtest/Throne_Sort_BehindColumn.png", new Vector2(-9.0f, -3.0f))),
            S(0.4f, () => Teleport(new Vector2(-9.5f, -4.9f)), () => Shot("playtest/Throne_Sort_InFrontOfColumn.png", new Vector2(-9.0f, -3.0f))),   // southernmost column: nothing in front of it
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () =>
            {
                var sentinels = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.parent == null && t.name.StartsWith("SkeletonSentinel")).ToArray();
                Check("Encounter enemies stand on open hall floor", sentinels.All(t => !Blocked(t.position)), string.Join(", ", sentinels.Select(t => $"{t.name} ({t.position.x:F1},{t.position.y:F1})")));
                bool clear = true;
                for (float x = -5.5f; x <= 5.5f; x += 0.5f) for (float y = -3f; y <= 3f; y += 0.5f) clear &= !Blocked(new Vector2(x, y));
                Check("Encounter spawn box (|x|<=5.5, |y|<=3) has no static colliders", clear, "sampled every 0.5 units");
            }),
            S(0.15f, () => Press(GamepadButton.South), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.6f, null, () => Check("Attack button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.1f, () => Press(GamepadButton.West), () => InputSystem.QueueStateEvent(_pad, new GamepadState())),
            S(0.8f, null, () => Check("Dodge button press runs without errors", _errors == 0, $"{_errors} errors/exceptions logged so far")),
            S(0.3f, () => Teleport(new Vector2(0f, 0f)), () => HudShot("playtest/Throne_HUD_16x9.png", 1280, 720)),
            S(0.2f, null, () => Perf("Throne, view on the hall (spawn)")),
            S(0.3f, () => Teleport(new Vector2(0.5f, 10.5f)), () => Perf("Throne, view on the dais")),
            S(0.3f, () => Teleport(new Vector2(19.0f, 4.0f)), () => Perf("Throne, view on the rift hall")),
        };
    }

    private static void Finish(string scene)
    {
        Directory.CreateDirectory(OutDir);
        var sb = new StringBuilder();
        sb.AppendLine($"# Play-test: {scene} ({DateTime.Now:yyyy-MM-dd HH:mm})");
        sb.AppendLine("Driven in play mode by a virtual gamepad through the existing Input System actions (same path as the on-screen joystick/buttons).");
        sb.AppendLine();
        foreach (var line in Report) sb.AppendLine(line);
        sb.AppendLine($"- Errors/exceptions logged during the run: {_errors}");
        File.WriteAllText($"{OutDir}/playtest_{Path.GetFileName(scene)}.md", sb.ToString());
        Debug.Log("[DungeonPlayTest]\n" + sb);
        InputSystem.RemoveDevice(_pad);
        EditorApplication.ExitPlaymode();
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
