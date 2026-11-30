using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using EternalEchoes.Movement;
using EternalEchoes.Story;
using EternalEchoes.UI;

// Builds Intro_Awakening.asset and Assets/Scenes/IntroCutscene.unity, plus reusable DialogueUIView hierarchy builder.
public static class IntroCutsceneSetup
{
    public const string ScenePath = "Assets/Scenes/IntroCutscene.unity";
    public const string IntroAssetPath = "Assets/ScriptableObjects/Dialogue/Intro_Awakening.asset";

    private const string DialogueBoxPath = "Assets/Art/Sprites/UI/DialogueBox.aseprite";
    private const string ButtonFramePath = "Assets/Art/Sprites/UI/MenuButtonFrame.aseprite";
    private const string TitleCrestPath = "Assets/Art/Sprites/UI/TitleCrest.aseprite";
    private const string ElderPortraitPath = "Assets/Art/Sprites/UI/ElderVeylanPortrait.aseprite";
    private const string HeroPortraitPath = "Assets/Art/Sprites/UI/HudPortrait.aseprite";

    [MenuItem("Eternal Echoes/Setup/Build Intro Cutscene Scene")]
    public static void Execute()
    {
        var introSeq = CreateOrUpdateIntroSequence();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.071f, 0.047f, 0.110f, 1f);
        camGo.transform.position = new Vector3(0f, 0f, -10f);

        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<InputSystemUIInputModule>();

        var storyGo = new GameObject("IntroStorySystems");
        var tracker = storyGo.AddComponent<StoryStateTracker>();
        var runner = storyGo.AddComponent<DialogueRunner>();
        runner.Configure(tracker);

        var canvasGo = new GameObject("IntroCutsceneCanvas");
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

        // Atmospheric Moonlit Crest centerpiece
        var crestGo = new GameObject("EchoCrestBackdrop");
        crestGo.transform.SetParent(safeGo.transform, false);
        var crestRect = crestGo.AddComponent<RectTransform>();
        crestRect.anchorMin = new Vector2(0.5f, 0.68f);
        crestRect.anchorMax = new Vector2(0.5f, 0.68f);
        crestRect.sizeDelta = new Vector2(288f, 216f);
        var crestImg = crestGo.AddComponent<Image>();
        crestImg.sprite = LoadFirstSprite(TitleCrestPath);
        crestImg.preserveAspect = true;

        // Skip button (top-right, touch-friendly)
        var skipBtn = CreateButton(safeGo.transform, "SkipButton", "SKIP >>", font, LoadFirstSprite(ButtonFramePath),
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-110f, -54f), new Vector2(160f, 52f), 18);

        // Reusable DialogueUIView panel at bottom
        BuildDialogueOverlay(safeGo.transform, runner, null);

        var ctrl = canvasGo.AddComponent<IntroCutsceneController>();
        ctrl.Configure(runner, introSeq, skipBtn, "LastHavenHub");
        EditorUtility.SetDirty(ctrl);

        Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
        EditorSceneManager.SaveScene(scene, ScenePath);
        MainMenuSetup.EnsureBuildSettingsOrder();

        AssetDatabase.SaveAssets();
        Debug.Log("[IntroCutsceneSetup] Built Intro_Awakening.asset and IntroCutscene.unity.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    public static DialogueSequenceSO CreateOrUpdateIntroSequence()
    {
        var seq = AssetDatabase.LoadAssetAtPath<DialogueSequenceSO>(IntroAssetPath);
        if (seq == null)
        {
            seq = ScriptableObject.CreateInstance<DialogueSequenceSO>();
            Directory.CreateDirectory(Path.GetDirectoryName(IntroAssetPath));
            AssetDatabase.CreateAsset(seq, IntroAssetPath);
        }

        var lines = new List<DialogueLine>
        {
            new DialogueLine
            {
                Speaker = "The Echo",
                Text = "Once, the Forgotten Kingdom stood beneath an unbroken moon — until the Crown shattered and time folded in upon itself.",
                NextLineIndex = 1,
                Choices = new List<DialogueChoice>()
            },
            new DialogueLine
            {
                Speaker = "The Echo",
                Text = "Now its halls repeat the same ruin. Every blade falls, every soul fades... yet memory refuses to die.",
                NextLineIndex = 2,
                Choices = new List<DialogueChoice>()
            },
            new DialogueLine
            {
                Speaker = "Elder Veylan",
                Text = "Awaken, wanderer. You have washed ashore at The Last Haven — the only hearth the cycle cannot erase.",
                NextLineIndex = 3,
                Choices = new List<DialogueChoice>()
            },
            new DialogueLine
            {
                Speaker = "Elder Veylan",
                Text = "Beyond the Ancient Portal lie the ruins of the Fallen Crown. Step into the dark, recover what was lost, and break the cycle.",
                NextLineIndex = -1,
                Choices = new List<DialogueChoice>()
            }
        };

        seq.Configure("intro_awakening", lines);
        EditorUtility.SetDirty(seq);
        return seq;
    }

    /// <summary>Builds a touch-friendly DialogueUIView overlay under parent (reused by IntroCutscene & LastHavenHub).</summary>
    public static DialogueUIView BuildDialogueOverlay(Transform parent, DialogueRunner runner, PlayerMovement playerMovement)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite boxSprite = LoadFirstSprite(DialogueBoxPath);
        Sprite btnSprite = LoadFirstSprite(ButtonFramePath);

        var rootGo = new GameObject("DialoguePanel");
        rootGo.transform.SetParent(parent, false);
        var rootRect = rootGo.AddComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0.08f, 0.04f);
        rootRect.anchorMax = new Vector2(0.92f, 0.36f);
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        var bg = rootGo.AddComponent<Image>();
        bg.sprite = boxSprite;
        bg.type = boxSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        bg.color = new Color(0.16f, 0.12f, 0.25f, 0.96f);

        // Portrait left
        var portraitGo = new GameObject("Portrait");
        portraitGo.transform.SetParent(rootGo.transform, false);
        var pRect = portraitGo.AddComponent<RectTransform>();
        pRect.anchorMin = new Vector2(0f, 0.5f);
        pRect.anchorMax = new Vector2(0f, 0.5f);
        pRect.anchoredPosition = new Vector2(88f, 0f);
        pRect.sizeDelta = new Vector2(128f, 128f);
        var portraitImg = portraitGo.AddComponent<Image>();
        portraitImg.preserveAspect = true;

        // Speaker name
        var speakerGo = new GameObject("SpeakerText");
        speakerGo.transform.SetParent(rootGo.transform, false);
        var sRect = speakerGo.AddComponent<RectTransform>();
        sRect.anchorMin = new Vector2(0f, 1f);
        sRect.anchorMax = new Vector2(1f, 1f);
        sRect.offsetMin = new Vector2(172f, -48f);
        sRect.offsetMax = new Vector2(-28f, -14f);
        var speakerText = speakerGo.AddComponent<Text>();
        speakerText.font = font;
        speakerText.fontSize = 24;
        speakerText.fontStyle = FontStyle.Bold;
        speakerText.color = new Color(0.949f, 0.757f, 0.306f, 1f);

        // Body text
        var bodyGo = new GameObject("BodyText");
        bodyGo.transform.SetParent(rootGo.transform, false);
        var bRect = bodyGo.AddComponent<RectTransform>();
        bRect.anchorMin = new Vector2(0f, 0f);
        bRect.anchorMax = new Vector2(1f, 1f);
        bRect.offsetMin = new Vector2(172f, 54f);
        bRect.offsetMax = new Vector2(-28f, -52f);
        var bodyText = bodyGo.AddComponent<Text>();
        bodyText.font = font;
        bodyText.fontSize = 22;
        bodyText.color = new Color(0.957f, 0.910f, 0.855f, 1f);
        bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        bodyText.verticalOverflow = VerticalWrapMode.Overflow;

        // Tap-to-continue button
        var advanceBtn = CreateButton(rootGo.transform, "AdvanceButton", "CONTINUE >", font, btnSprite,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-120f, 34f), new Vector2(196f, 44f), 18);

        // Up to 3 choice buttons stacked just above the dialogue box
        var choiceButtons = new Button[3];
        var choiceLabels = new Text[3];
        for (int i = 0; i < 3; i++)
        {
            var cBtn = CreateButton(rootGo.transform, $"ChoiceButton_{i}", $"Choice {i + 1}", font, btnSprite,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 42f + i * 62f), new Vector2(560f, 54f), 20);
            cBtn.gameObject.SetActive(false);
            choiceButtons[i] = cBtn;
            choiceLabels[i] = cBtn.GetComponentInChildren<Text>();
        }

        var portraits = new[]
        {
            new SpeakerPortrait { SpeakerName = "Elder Veylan", Portrait = LoadFirstSprite(ElderPortraitPath) },
            new SpeakerPortrait { SpeakerName = "The Echo", Portrait = LoadFirstSprite(TitleCrestPath) },
            new SpeakerPortrait { SpeakerName = "Warrior", Portrait = LoadFirstSprite(HeroPortraitPath) }
        };

        var view = parent.gameObject.AddComponent<DialogueUIView>();
        view.Configure(runner, rootGo, speakerText, bodyText, portraitImg, advanceBtn, choiceButtons, choiceLabels, portraits, playerMovement);
        EditorUtility.SetDirty(view);
        return view;
    }

    private static Sprite LoadFirstSprite(string path) =>
        AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();

    private static Button CreateButton(Transform parent, string name, string text, Font font, Sprite bg,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, int fontSize)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        var img = go.AddComponent<Image>();
        img.sprite = bg;
        img.type = bg != null ? Image.Type.Sliced : Image.Type.Simple;
        img.color = bg != null ? Color.white : new Color(0.18f, 0.27f, 0.40f, 1f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(go.transform, false);
        var lRect = labelGo.AddComponent<RectTransform>();
        lRect.anchorMin = Vector2.zero;
        lRect.anchorMax = Vector2.one;
        lRect.offsetMin = Vector2.zero;
        lRect.offsetMax = Vector2.zero;
        var label = labelGo.AddComponent<Text>();
        label.text = text;
        label.font = font;
        label.fontSize = fontSize;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = new Color(0.957f, 0.827f, 0.710f, 1f);
        return btn;
    }
}
