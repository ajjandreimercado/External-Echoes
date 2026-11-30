using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using EternalEchoes.UI;

// Builds Assets/Scenes/MainMenu.unity and registers it as Build Index 0 in EditorBuildSettings.
public static class MainMenuSetup
{
    public const string ScenePath = "Assets/Scenes/MainMenu.unity";
    private const string TitleCrestPath = "Assets/Art/Sprites/UI/TitleCrest.aseprite";
    private const string ButtonFramePath = "Assets/Art/Sprites/UI/MenuButtonFrame.aseprite";
    private const string PanelFramePath = "Assets/Art/Sprites/UI/Panel_GothicFrame.aseprite";

    [MenuItem("Eternal Echoes/Setup/Build Main Menu Scene")]
    public static void Execute()
    {
        AssetDatabase.Refresh();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera with deep dark-fantasy midnight backdrop
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.071f, 0.047f, 0.110f, 1f); // #120c1c
        camGo.transform.position = new Vector3(0f, 0f, -10f);

        // EventSystem (Unity Input System)
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<InputSystemUIInputModule>();

        // Canvas (1280x720 responsive landscape)
        var canvasGo = new GameObject("MainMenuCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        var safeGo = new GameObject("SafeAreaRoot");
        safeGo.transform.SetParent(canvasGo.transform, false);
        var safeRect = safeGo.AddComponent<RectTransform>();
        safeRect.anchorMin = Vector2.zero;
        safeRect.anchorMax = Vector2.one;
        safeRect.offsetMin = Vector2.zero;
        safeRect.offsetMax = Vector2.zero;
        safeGo.AddComponent<SafeAreaFitter>();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite crestSprite = LoadFirstSprite(TitleCrestPath);
        Sprite buttonSprite = LoadFirstSprite(ButtonFramePath);
        Sprite panelSprite = LoadFirstSprite(PanelFramePath);

        // Centered dark-gothic backdrop panel
        var panelGo = new GameObject("MenuPanel");
        panelGo.transform.SetParent(safeGo.transform, false);
        var panelRect = panelGo.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(560f, 580f);
        var panelImg = panelGo.AddComponent<Image>();
        panelImg.sprite = panelSprite;
        panelImg.type = panelSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        panelImg.color = new Color(0.18f, 0.14f, 0.28f, 0.94f);

        // Title Crest sprite
        var crestGo = new GameObject("TitleCrest");
        crestGo.transform.SetParent(panelGo.transform, false);
        var crestRect = crestGo.AddComponent<RectTransform>();
        crestRect.anchorMin = new Vector2(0.5f, 1f);
        crestRect.anchorMax = new Vector2(0.5f, 1f);
        crestRect.anchoredPosition = new Vector2(0f, -92f);
        crestRect.sizeDelta = new Vector2(192f, 144f);
        var crestImg = crestGo.AddComponent<Image>();
        crestImg.sprite = crestSprite;
        crestImg.preserveAspect = true;

        // Title & Subtitle
        CreateLabel(panelGo.transform, "TitleText", "ETERNAL ECHOES", font, 44, new Color(0.949f, 0.757f, 0.306f, 1f), new Vector2(0f, -196f), new Vector2(500f, 60f));
        CreateLabel(panelGo.transform, "SubtitleText", "A Roguelite Story Adventure", font, 20, new Color(0.804f, 0.776f, 0.925f, 1f), new Vector2(0f, -242f), new Vector2(460f, 36f));

        // Action Buttons (touch-friendly 320x68)
        var newBtn = CreateMenuButton(panelGo.transform, "NewJourneyButton", "NEW JOURNEY", font, buttonSprite, new Vector2(0f, -330f));
        var contBtn = CreateMenuButton(panelGo.transform, "ContinueButton", "CONTINUE", font, buttonSprite, new Vector2(0f, -412f));
        var quitBtn = CreateMenuButton(panelGo.transform, "QuitButton", "QUIT", font, buttonSprite, new Vector2(0f, -494f));

        var controller = canvasGo.AddComponent<MainMenuController>();
        controller.Configure(newBtn, contBtn, quitBtn, "IntroCutscene", "LastHavenHub");
        EditorUtility.SetDirty(controller);

        Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
        EditorSceneManager.SaveScene(scene, ScenePath);
        EnsureBuildSettingsOrder();

        AssetDatabase.SaveAssets();
        Debug.Log("[MainMenuSetup] Built MainMenu.unity and updated EditorBuildSettings.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    public static void EnsureBuildSettingsOrder()
    {
        var ordered = new List<string>
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/IntroCutscene.unity",
            "Assets/Scenes/LastHavenHub.unity",
            "Assets/Scenes/GameScene.unity"
        };

        var scenes = new List<EditorBuildSettingsScene>();
        foreach (string path in ordered)
        {
            if (File.Exists(path))
            {
                scenes.Add(new EditorBuildSettingsScene(path, true));
            }
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static Sprite LoadFirstSprite(string path) =>
        AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();

    private static Text CreateLabel(Transform parent, string name, string text, Font font, int size, Color color, Vector2 pos, Vector2 dims)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = dims;
        var label = go.AddComponent<Text>();
        label.text = text;
        label.font = font;
        label.fontSize = size;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        return label;
    }

    private static Button CreateMenuButton(Transform parent, string name, string text, Font font, Sprite bg, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(320f, 68f);

        var img = go.AddComponent<Image>();
        img.sprite = bg;
        img.type = bg != null ? Image.Type.Sliced : Image.Type.Simple;
        img.color = bg != null ? Color.white : new Color(0.18f, 0.27f, 0.40f, 1f);

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(go.transform, false);
        var labelRect = labelGo.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        var label = labelGo.AddComponent<Text>();
        label.text = text;
        label.font = font;
        label.fontSize = 24;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = new Color(0.957f, 0.827f, 0.710f, 1f);
        return btn;
    }
}
