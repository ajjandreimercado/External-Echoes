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
    private const string UiSpritePath = "Assets/Art/Sprites/UI/UIWhiteSquare.png";
    private const string HudPrefabPath = "Assets/Prefabs/UI/PlayerHUDCanvas.prefab";
    private const string ScenePath = "Assets/Scenes/GameScene.unity";
    private const string VariablesDir = "Assets/ScriptableObjects/Variables";

    [MenuItem("Eternal Echoes/Setup/Setup Mobile Touch HUD")]
    public static void Execute()
    {
        Debug.Log("[PlayerHUDSetup] Creating UI sprite, PlayerHUDCanvas.prefab, and wiring GameScene...");

        Sprite uiSprite = EnsureUiSprite();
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

        // 1. Top-Left Resource Bars
        CreateResourceBar(root.transform, "HealthBar", uiSprite, new Vector2(24f, -24f), new Color(0.82f, 0.18f, 0.24f, 1f), curHp, maxHp);
        CreateResourceBar(root.transform, "StaminaBar", uiSprite, new Vector2(24f, -60f), new Color(0.24f, 0.72f, 0.85f, 1f), curStam, maxStam);

        // 2. Bottom-Left Virtual Joystick
        CreateJoystick(root.transform, uiSprite);

        // 3. Bottom-Right Touch Action Buttons
        CreateActionButton(root.transform, "AttackButton", uiSprite, new Vector2(1f, 0f), new Vector2(-130f, 115f), 112f, "<Gamepad>/buttonWest", new Color(0.85f, 0.35f, 0.25f, 0.75f));
        CreateActionButton(root.transform, "DodgeButton", uiSprite, new Vector2(1f, 0f), new Vector2(-260f, 90f), 88f, "<Gamepad>/buttonSouth", new Color(0.35f, 0.65f, 0.9f, 0.75f));
        CreateActionButton(root.transform, "SkillButton", uiSprite, new Vector2(1f, 0f), new Vector2(-115f, 245f), 88f, "<Gamepad>/buttonNorth", new Color(0.62f, 0.38f, 0.88f, 0.75f));

        // 4. Top-Right Pause Button
        CreateActionButton(root.transform, "PauseButton", uiSprite, new Vector2(1f, 1f), new Vector2(-56f, -56f), 64f, "<Gamepad>/start", new Color(0.25f, 0.22f, 0.32f, 0.8f));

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
        Sprite sprite,
        Vector2 anchoredPos,
        Color fillColor,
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
        bgRect.sizeDelta = new Vector2(260f, 24f);

        var bgImg = bgGo.AddComponent<Image>();
        bgImg.sprite = sprite;
        bgImg.color = new Color(0.1f, 0.08f, 0.14f, 0.85f);

        var fillGo = new GameObject("Fill");
        fillGo.transform.SetParent(bgGo.transform, false);
        var fillRect = fillGo.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(3f, 3f);
        fillRect.offsetMax = new Vector2(-3f, -3f);

        var fillImg = fillGo.AddComponent<Image>();
        fillImg.sprite = sprite;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.color = fillColor;

        var bar = fillGo.AddComponent<ResourceBarUI>();
        bar.Configure(currentVar, maxVar);
    }

    private static void CreateJoystick(Transform parent, Sprite sprite)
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
        baseImg.sprite = sprite;
        baseImg.color = new Color(1f, 1f, 1f, 0.16f);

        var knobGo = new GameObject("StickKnob");
        knobGo.transform.SetParent(baseGo.transform, false);
        var knobRect = knobGo.AddComponent<RectTransform>();
        knobRect.sizeDelta = new Vector2(72f, 72f);

        var knobImg = knobGo.AddComponent<Image>();
        knobImg.sprite = sprite;
        knobImg.color = new Color(0.85f, 0.78f, 0.95f, 0.65f);

        var stick = knobGo.AddComponent<OnScreenStick>();
        stick.movementRange = 45f;
        stick.controlPath = "<Gamepad>/leftStick";
    }

    private static void CreateActionButton(
        Transform parent,
        string name,
        Sprite sprite,
        Vector2 anchor,
        Vector2 anchoredPos,
        float size,
        string controlPath,
        Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = new Vector2(size, size);

        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;

        var btn = go.AddComponent<OnScreenButton>();
        btn.controlPath = controlPath;
    }

    private static Sprite EnsureUiSprite()
    {
        if (!File.Exists(UiSpritePath))
        {
            EnsureDirectory(Path.GetDirectoryName(UiSpritePath));
            var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            var pixels = new Color32[16 * 16];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
            tex.SetPixels32(pixels);
            tex.Apply();
            File.WriteAllBytes(UiSpritePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(UiSpritePath, ImportAssetOptions.ForceUpdate);
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(UiSpritePath);
    }

    private static void EnsureDirectory(string dir)
    {
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
    }
}
