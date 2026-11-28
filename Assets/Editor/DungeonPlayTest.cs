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
    private const string OutDir = "docs/art/sequence4";
    private class Step { public float duration; public Action start, end; public bool started; public float t0; }

    private static readonly List<string> Report = new List<string>();
    private static int _errors;
    private static Gamepad _pad;

    [MenuItem("Eternal Echoes/Dungeon Art/6 Play-Test GameScene")]
    public static void RunGameScene() => Start("GameScene");

    [MenuItem("Eternal Echoes/Dungeon Art/7 Play-Test Hub Portal")]
    public static void RunHub() => Start("LastHavenHub");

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
            var steps = scene == "GameScene" ? GameSceneSteps() : HubSteps();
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
        long texBytes = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/Sprites/Dungeon" })
            .Select(g => AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(g))).Where(t => t != null).Sum(t => (long)t.width * t.height * 4);
        Report.Add($"- PERF {label}: {ViewCost(view)} " +
                   $"pointLights={lights.Length} (on screen {onScreen}, shadow-casting {shadowLights}) particleSystems={systems.Length} alive={alive}/cap {cap} " +
                   $"shadowCasters={UnityEngine.Object.FindObjectsByType<ShadowCaster2D>(FindObjectsSortMode.None).Length} dungeonTextures={texBytes / 1024}KB");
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

    private static void Finish(string scene)
    {
        Directory.CreateDirectory(OutDir);
        var sb = new StringBuilder();
        sb.AppendLine($"# Play-test: {scene} ({DateTime.Now:yyyy-MM-dd HH:mm})");
        sb.AppendLine("Driven in play mode by a virtual gamepad through the existing Input System actions (same path as the on-screen joystick/buttons).");
        sb.AppendLine();
        foreach (var line in Report) sb.AppendLine(line);
        sb.AppendLine($"- Errors/exceptions logged during the run: {_errors}");
        File.WriteAllText($"{OutDir}/playtest_{scene}.md", sb.ToString());
        Debug.Log("[DungeonPlayTest]\n" + sb);
        InputSystem.RemoveDevice(_pad);
        EditorApplication.ExitPlaymode();
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
