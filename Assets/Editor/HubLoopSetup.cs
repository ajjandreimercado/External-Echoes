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

// Wires DialogueUIView, QuestObjectiveBannerUI, PlayerHUDCanvas, and ExpeditionPortalTrigger into LastHavenHub.unity.
public static class HubLoopSetup
{
    public const string HubScenePath = "Assets/Scenes/LastHavenHub.unity";
    private const string HudPrefabPath = "Assets/Prefabs/UI/PlayerHUDCanvas.prefab";
    private const string QuestAssetPath = "Assets/ScriptableObjects/Dialogue/Quest_FallenCrown.asset";
    private const string QuestIconPath = "Assets/Art/Sprites/UI/Icon_Quest.aseprite";
    private const string PanelFramePath = "Assets/Art/Sprites/UI/Panel_GothicFrame.aseprite";

    [MenuItem("Eternal Echoes/Setup/Wire Last Haven Hub Loop")]
    public static void Execute()
    {
        var scene = EditorSceneManager.OpenScene(HubScenePath, OpenSceneMode.Single);

        // Ensure EventSystem exists for touch controls & dialogue buttons
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
        }

        // Ensure touch controls HUD exists so mobile players can walk in the Hub
        if (GameObject.Find("PlayerHUDCanvas") == null)
        {
            var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HudPrefabPath);
            if (hudPrefab != null)
            {
                var hudInstance = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab);
                hudInstance.name = "PlayerHUDCanvas";
            }
        }

        var runner = Object.FindFirstObjectByType<DialogueRunner>();
        var tracker = Object.FindFirstObjectByType<StoryStateTracker>();
        var player = GameObject.Find("Player");
        var playerMovement = player != null ? player.GetComponent<PlayerMovement>() : null;

        // Rebuild HubOverlayCanvas cleanly (idempotent)
        var existingOverlay = GameObject.Find("HubOverlayCanvas");
        if (existingOverlay != null) Object.DestroyImmediate(existingOverlay);

        var canvasGo = new GameObject("HubOverlayCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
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

        // Dialogue UI wired to Elder Veylan's DialogueRunner
        IntroCutsceneSetup.BuildDialogueOverlay(safeGo.transform, runner, playerMovement);

        // Compact Quest Objective Banner (top-left, below HUD bars)
        BuildQuestBanner(safeGo.transform, tracker);

        // Wire ExpeditionPortalTrigger on ExpeditionPortal (without altering its CircleCollider2D)
        var portal = GameObject.Find("ExpeditionPortal");
        if (portal != null)
        {
            var trigger = portal.GetComponent<ExpeditionPortalTrigger>() ?? portal.AddComponent<ExpeditionPortalTrigger>();
            trigger.Configure("GameScene");
            EditorUtility.SetDirty(trigger);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, HubScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("[HubLoopSetup] Wired LastHavenHub.unity successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void BuildQuestBanner(Transform parent, StoryStateTracker tracker)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var quest = AssetDatabase.LoadAssetAtPath<QuestDefinitionSO>(QuestAssetPath);
        Sprite panelSprite = AssetDatabase.LoadAllAssetsAtPath(PanelFramePath).OfType<Sprite>().FirstOrDefault();
        Sprite iconSprite = AssetDatabase.LoadAllAssetsAtPath(QuestIconPath).OfType<Sprite>().FirstOrDefault();

        var bannerGo = new GameObject("QuestObjectiveBanner");
        bannerGo.transform.SetParent(parent, false);
        var rect = bannerGo.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(24f, -118f);
        rect.sizeDelta = new Vector2(430f, 74f);

        var bg = bannerGo.AddComponent<Image>();
        bg.sprite = panelSprite;
        bg.type = panelSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        bg.color = new Color(0.14f, 0.10f, 0.22f, 0.88f);

        var iconGo = new GameObject("QuestIcon");
        iconGo.transform.SetParent(bannerGo.transform, false);
        var iRect = iconGo.AddComponent<RectTransform>();
        iRect.anchorMin = new Vector2(0f, 0.5f);
        iRect.anchorMax = new Vector2(0f, 0.5f);
        iRect.anchoredPosition = new Vector2(30f, 0f);
        iRect.sizeDelta = new Vector2(32f, 32f);
        var iconImg = iconGo.AddComponent<Image>();
        iconImg.sprite = iconSprite;
        iconImg.preserveAspect = true;

        var titleGo = new GameObject("QuestTitle");
        titleGo.transform.SetParent(bannerGo.transform, false);
        var tRect = titleGo.AddComponent<RectTransform>();
        tRect.anchorMin = new Vector2(0f, 1f);
        tRect.anchorMax = new Vector2(1f, 1f);
        tRect.offsetMin = new Vector2(56f, -32f);
        tRect.offsetMax = new Vector2(-12f, -8f);
        var titleText = titleGo.AddComponent<Text>();
        titleText.font = font;
        titleText.fontSize = 16;
        titleText.fontStyle = FontStyle.Bold;
        titleText.color = new Color(0.949f, 0.757f, 0.306f, 1f);

        var objGo = new GameObject("QuestObjective");
        objGo.transform.SetParent(bannerGo.transform, false);
        var oRect = objGo.AddComponent<RectTransform>();
        oRect.anchorMin = new Vector2(0f, 0f);
        oRect.anchorMax = new Vector2(1f, 1f);
        oRect.offsetMin = new Vector2(56f, 8f);
        oRect.offsetMax = new Vector2(-12f, -32f);
        var objText = objGo.AddComponent<Text>();
        objText.font = font;
        objText.fontSize = 15;
        objText.color = new Color(0.957f, 0.910f, 0.855f, 1f);

        var banner = bannerGo.AddComponent<QuestObjectiveBannerUI>();
        banner.Configure(tracker, quest, titleText, objText);
        EditorUtility.SetDirty(banner);
    }
}
