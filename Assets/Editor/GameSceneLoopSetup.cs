using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Dungeon;
using EternalEchoes.Roguelite;
using EternalEchoes.UI;

// Wires ExpeditionManager, DungeonRoomManager, RoomEncounterController, EnemyPool, UpgradeSelectionUIView,
// and ExpeditionEndUIView into Assets/Scenes/GameScene.unity without disturbing DungeonArt or starter test enemies.
public static class GameSceneLoopSetup
{
    public const string GameScenePath = "Assets/Scenes/GameScene.unity";
    private const string LayoutPath = "Assets/ScriptableObjects/Dungeon/RuinedKingdomLayout.asset";
    private const string RoomClearedEventPath = "Assets/ScriptableObjects/Events/RoomClearedEvent.asset";
    private const string RunCurrencyPath = "Assets/ScriptableObjects/Variables/RunCurrency.asset";
    private const string UpgradeCardPath = "Assets/Art/Sprites/UI/UpgradeCard.aseprite";
    private const string PanelFramePath = "Assets/Art/Sprites/UI/Panel_GothicFrame.aseprite";
    private const string ButtonFramePath = "Assets/Art/Sprites/UI/MenuButtonFrame.aseprite";

    [MenuItem("Eternal Echoes/Setup/Wire GameScene Expedition Loop")]
    public static void Execute()
    {
        var scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);

        // Rebuild ExpeditionSystems cleanly (idempotent)
        var oldSys = GameObject.Find("ExpeditionSystems");
        if (oldSys != null) Object.DestroyImmediate(oldSys);
        var oldOverlay = GameObject.Find("ExpeditionOverlayCanvas");
        if (oldOverlay != null) Object.DestroyImmediate(oldOverlay);

        var sysGo = new GameObject("ExpeditionSystems");
        var pool = sysGo.AddComponent<EnemyPool>();
        var encounterCtrl = sysGo.AddComponent<RoomEncounterController>();
        var roomMgr = sysGo.AddComponent<DungeonRoomManager>();
        var upgradeTracker = sysGo.AddComponent<RunUpgradeTracker>();
        var expMgr = sysGo.AddComponent<ExpeditionManager>();
        var bootstrap = sysGo.AddComponent<GameSceneRunBootstrap>();

        var roomClearedEvent = AssetDatabase.LoadAssetAtPath<GameEvent>(RoomClearedEventPath);
        var runCurrency = AssetDatabase.LoadAssetAtPath<FloatVariable>(RunCurrencyPath);
        var layout = AssetDatabase.LoadAssetAtPath<DungeonLayoutConfigSO>(LayoutPath);

        var upgradePool = AssetDatabase.FindAssets("t:RunUpgradeSO", new[] { "Assets/ScriptableObjects/Upgrades" })
            .Select(g => AssetDatabase.LoadAssetAtPath<RunUpgradeSO>(AssetDatabase.GUIDToAssetPath(g)))
            .Where(u => u != null)
            .ToArray();

        encounterCtrl.Configure(pool, roomClearedEvent);
        roomMgr.Configure(pool, encounterCtrl);
        expMgr.Configure(roomMgr, encounterCtrl, pool, upgradeTracker, runCurrency);

        // Build ExpeditionOverlayCanvas (Upgrade cards + Victory/Defeat panel)
        var canvasGo = new GameObject("ExpeditionOverlayCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;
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

        var upgradeUI = BuildUpgradeOverlay(safeGo.transform);
        var endUI = BuildEndOverlay(safeGo.transform);

        var player = GameObject.Find("Player");
        var playerHealth = player != null ? player.GetComponent<HealthComponent>() : null;

        bootstrap.Configure(expMgr, roomMgr, upgradeTracker, layout, upgradePool, playerHealth, upgradeUI, endUI);
        EditorUtility.SetDirty(bootstrap);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, GameScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log($"[GameSceneLoopSetup] Wired GameScene.unity with {upgradePool.Length} RunUpgradeSOs.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static UpgradeSelectionUIView BuildUpgradeOverlay(Transform parent)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite cardSprite = LoadFirstSprite(UpgradeCardPath);

        var rootGo = new GameObject("UpgradeSelectionPanel");
        rootGo.transform.SetParent(parent, false);
        var rootRect = rootGo.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;
        var dim = rootGo.AddComponent<Image>();
        dim.color = new Color(0.05f, 0.03f, 0.09f, 0.82f);

        CreateText(rootGo.transform, "Header", "CHOOSE AN ECHO UPGRADE", font, 32,
            new Color(0.949f, 0.757f, 0.306f, 1f), new Vector2(0.5f, 0.84f), new Vector2(640f, 52f));

        var buttons = new Button[3];
        var titles = new Text[3];
        var descs = new Text[3];
        float[] xs = { -320f, 0f, 320f };

        for (int i = 0; i < 3; i++)
        {
            var cardGo = new GameObject($"UpgradeCard_{i}");
            cardGo.transform.SetParent(rootGo.transform, false);
            var cRect = cardGo.AddComponent<RectTransform>();
            cRect.anchorMin = new Vector2(0.5f, 0.46f);
            cRect.anchorMax = new Vector2(0.5f, 0.46f);
            cRect.anchoredPosition = new Vector2(xs[i], 0f);
            cRect.sizeDelta = new Vector2(276f, 360f);

            var img = cardGo.AddComponent<Image>();
            img.sprite = cardSprite;
            img.type = cardSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            img.color = Color.white;

            var btn = cardGo.AddComponent<Button>();
            btn.targetGraphic = img;
            buttons[i] = btn;

            titles[i] = CreateText(cardGo.transform, "Title", "Upgrade", font, 22,
                new Color(0.949f, 0.757f, 0.306f, 1f), new Vector2(0.5f, 0.78f), new Vector2(236f, 56f));
            descs[i] = CreateText(cardGo.transform, "Desc", "Bonus", font, 18,
                new Color(0.957f, 0.910f, 0.855f, 1f), new Vector2(0.5f, 0.44f), new Vector2(236f, 150f));
        }

        var view = parent.gameObject.AddComponent<UpgradeSelectionUIView>();
        view.Configure(rootGo, buttons, titles, descs);
        EditorUtility.SetDirty(view);
        return view;
    }

    private static ExpeditionEndUIView BuildEndOverlay(Transform parent)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite panelSprite = LoadFirstSprite(PanelFramePath);
        Sprite btnSprite = LoadFirstSprite(ButtonFramePath);

        var rootGo = new GameObject("ExpeditionEndPanel");
        rootGo.transform.SetParent(parent, false);
        var rootRect = rootGo.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;
        var dim = rootGo.AddComponent<Image>();
        dim.color = new Color(0.05f, 0.03f, 0.09f, 0.86f);

        var cardGo = new GameObject("EndCard");
        cardGo.transform.SetParent(rootGo.transform, false);
        var cardRect = cardGo.AddComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = new Vector2(620f, 380f);
        var cardImg = cardGo.AddComponent<Image>();
        cardImg.sprite = panelSprite;
        cardImg.type = panelSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        cardImg.color = new Color(0.16f, 0.12f, 0.25f, 0.96f);

        var heading = CreateText(cardGo.transform, "Heading", "YOU HAVE FALLEN", font, 34,
            new Color(0.949f, 0.757f, 0.306f, 1f), new Vector2(0.5f, 0.78f), new Vector2(560f, 54f));
        var summary = CreateText(cardGo.transform, "Summary", "", font, 20,
            new Color(0.957f, 0.910f, 0.855f, 1f), new Vector2(0.5f, 0.55f), new Vector2(540f, 92f));

        var hubBtn = CreateButton(cardGo.transform, "ReturnToHubButton", "RETURN TO LAST HAVEN", font, btnSprite, new Vector2(0f, -68f), new Vector2(360f, 58f));
        var retryBtn = CreateButton(cardGo.transform, "RetryButton", "TRY AGAIN", font, btnSprite, new Vector2(0f, -138f), new Vector2(360f, 58f));

        var view = parent.gameObject.AddComponent<ExpeditionEndUIView>();
        view.Configure(rootGo, heading, summary, hubBtn, retryBtn, "LastHavenHub", "GameScene");
        EditorUtility.SetDirty(view);
        return view;
    }

    private static Sprite LoadFirstSprite(string path) =>
        AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();

    private static Text CreateText(Transform parent, string name, string value, Font font, int size, Color color, Vector2 anchor, Vector2 dims)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var r = go.AddComponent<RectTransform>();
        r.anchorMin = anchor;
        r.anchorMax = anchor;
        r.sizeDelta = dims;
        var t = go.AddComponent<Text>();
        t.text = value;
        t.font = font;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        return t;
    }

    private static Button CreateButton(Transform parent, string name, string text, Font font, Sprite bg, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var r = go.AddComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        var img = go.AddComponent<Image>();
        img.sprite = bg;
        img.type = bg != null ? Image.Type.Sliced : Image.Type.Simple;
        img.color = bg != null ? Color.white : new Color(0.18f, 0.27f, 0.40f, 1f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        CreateText(go.transform, "Label", text, font, 20, new Color(0.957f, 0.827f, 0.710f, 1f), new Vector2(0.5f, 0.5f), size);
        return btn;
    }
}
