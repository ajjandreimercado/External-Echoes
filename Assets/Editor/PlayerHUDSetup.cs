using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;
using EternalEchoes.Core;
using EternalEchoes.UI;

public static class PlayerHUDSetup
{
    private const string UiArtDir = "Assets/Art/Sprites/UI";
    private const string HudPrefabPath = "Assets/Prefabs/UI/PlayerHUDCanvas.prefab";
    private const string ScenePath = "Assets/Scenes/GameScene.unity";
    private const string VariablesDir = "Assets/ScriptableObjects/Variables";

    [MenuItem("Eternal Echoes/Setup/Setup Mobile Touch HUD")]
    public static void Execute()
    {
        Debug.Log("[PlayerHUDSetup] Creating UI sprite, PlayerHUDCanvas.prefab, and wiring GameScene...");

        var curHp = AssetDatabase.LoadAssetAtPath<FloatVariable>($"{VariablesDir}/PlayerCurrentHealth.asset");
        var maxHp = AssetDatabase.LoadAssetAtPath<FloatVariable>($"{VariablesDir}/PlayerMaxHealth.asset");
        var curStam = AssetDatabase.LoadAssetAtPath<FloatVariable>($"{VariablesDir}/PlayerCurrentStamina.asset");
        var maxStam = AssetDatabase.LoadAssetAtPath<FloatVariable>($"{VariablesDir}/PlayerMaxStamina.asset");

        var root = new GameObject("PlayerHUDCanvas");
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        root.AddComponent<GraphicRaycaster>();

        // 1. Top-Left portrait + resource bars (pixel art drawn at 1/4 of these sizes: 320x180 game, 1280x720 canvas)
        CreatePortrait(root.transform);
        CreateResourceBar(root.transform, "HealthBar", "HudHealthFill", new Vector2(132f, -28f), curHp, maxHp);
        CreateResourceBar(root.transform, "StaminaBar", "HudStaminaFill", new Vector2(132f, -72f), curStam, maxStam);

        // 2. Bottom-Left Virtual Joystick
        CreateJoystick(root.transform);

        // 3. Bottom-Right Touch Action Buttons
        CreateActionButton(root.transform, "AttackButton", "ButtonAttack", new Vector2(1f, 0f), new Vector2(-130f, 115f), 112f, "<Gamepad>/buttonWest");
        CreateActionButton(root.transform, "DodgeButton", "ButtonDodge", new Vector2(1f, 0f), new Vector2(-260f, 90f), 88f, "<Gamepad>/buttonSouth");
        CreateActionButton(root.transform, "SkillButton", "ButtonSkill", new Vector2(1f, 0f), new Vector2(-115f, 245f), 88f, "<Gamepad>/buttonNorth");

        // 4. Top-Right Pause Button
        CreateActionButton(root.transform, "PauseButton", "ButtonPause", new Vector2(1f, 1f), new Vector2(-56f, -56f), 64f, "<Gamepad>/start");

        EnsureDirectory(Path.GetDirectoryName(HudPrefabPath));
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, HudPrefabPath);
        Object.DestroyImmediate(root);

        // 5. Instantiate into GameScene.unity
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var existing = GameObject.Find("PlayerHUDCanvas");
        if (existing != null) Object.DestroyImmediate(existing);

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        instance.name = "PlayerHUDCanvas";

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[PlayerHUDSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void CreateResourceBar(
        Transform parent,
        string name,
        string fillArt,
        Vector2 anchoredPos,
        FloatVariable currentVar,
        FloatVariable maxVar)
    {
        var bgGo = new GameObject(name);
        bgGo.transform.SetParent(parent, false);
        var bgRect = bgGo.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0f, 1f);
        bgRect.anchorMax = new Vector2(0f, 1f);
        bgRect.pivot = new Vector2(0f, 1f);
        bgRect.anchoredPosition = anchoredPos;
        bgRect.sizeDelta = new Vector2(264f, 32f);

        bgGo.AddComponent<Image>().sprite = UiSprite("HudBarFrame");

        var fillGo = new GameObject("Fill");
        fillGo.transform.SetParent(bgGo.transform, false);
        var fillRect = fillGo.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(4f, 4f); // one art pixel inside the frame
        fillRect.offsetMax = new Vector2(-4f, -4f);

        var fillImg = fillGo.AddComponent<Image>();
        fillImg.sprite = UiSprite(fillArt);
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;

        var bar = fillGo.AddComponent<ResourceBarUI>();
        bar.Configure(currentVar, maxVar);
    }

    private static void CreateJoystick(Transform parent)
    {
        var baseGo = new GameObject("VirtualJoystick");
        baseGo.transform.SetParent(parent, false);
        var baseRect = baseGo.AddComponent<RectTransform>();
        baseRect.anchorMin = new Vector2(0f, 0f);
        baseRect.anchorMax = new Vector2(0f, 0f);
        baseRect.pivot = new Vector2(0.5f, 0.5f);
        baseRect.anchoredPosition = new Vector2(140f, 140f);
        baseRect.sizeDelta = new Vector2(160f, 160f);

        var baseImg = baseGo.AddComponent<Image>();
        baseImg.sprite = UiSprite("JoystickBase");
        baseImg.color = new Color(1f, 1f, 1f, 0.6f);

        var knobGo = new GameObject("StickKnob");
        knobGo.transform.SetParent(baseGo.transform, false);
        var knobRect = knobGo.AddComponent<RectTransform>();
        knobRect.sizeDelta = new Vector2(72f, 72f);

        var knobImg = knobGo.AddComponent<Image>();
        knobImg.sprite = UiSprite("JoystickKnob");
        knobImg.color = new Color(1f, 1f, 1f, 0.9f);

        var stick = knobGo.AddComponent<OnScreenStick>();
        stick.movementRange = 45f;
        stick.controlPath = "<Gamepad>/leftStick";
    }

    private static void CreateActionButton(
        Transform parent,
        string name,
        string art,
        Vector2 anchor,
        Vector2 anchoredPos,
        float size,
        string controlPath)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = new Vector2(size, size);

        go.AddComponent<Image>().sprite = UiSprite(art);

        var btn = go.AddComponent<OnScreenButton>();
        btn.controlPath = controlPath;
    }

    private static void CreatePortrait(Transform parent)
    {
        var go = new GameObject("Portrait");
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(24f, -24f);
        rect.sizeDelta = new Vector2(96f, 96f);
        go.AddComponent<Image>().sprite = UiSprite("HudPortrait");
    }

    private static Sprite UiSprite(string art)
    {
        string path = $"{UiArtDir}/{art}.aseprite";
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().First();
    }

    private static void EnsureDirectory(string dir)
    {
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
    }
}
