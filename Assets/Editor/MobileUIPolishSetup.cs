using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using EternalEchoes.Core;
using EternalEchoes.UI;

public static class MobileUIPolishSetup
{
    private const string HudPrefabPath = "Assets/Prefabs/UI/PlayerHUDCanvas.prefab";
    private const string InputReaderPath = "Assets/ScriptableObjects/Core/InputReader.asset";
    private const string UiSpritePath = "Assets/Art/Sprites/UI/UIWhiteSquare.png";

    [MenuItem("Eternal Echoes/Setup/Wire SafeArea & PauseMenu on HUD")]
    public static void Execute()
    {
        Debug.Log("[MobileUIPolishSetup] Wiring SafeAreaFitter and PauseMenuController onto PlayerHUDCanvas.prefab...");

        var inputReader = AssetDatabase.LoadAssetAtPath<InputReader>(InputReaderPath);
        var uiSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiSpritePath);

        var prefabRoot = PrefabUtility.LoadPrefabContents(HudPrefabPath);
        try
        {
            if (prefabRoot.GetComponent<SafeAreaFitter>() == null)
            {
                prefabRoot.AddComponent<SafeAreaFitter>();
            }

            Transform existingPanel = prefabRoot.transform.Find("PausePanel");
            GameObject pausePanel;
            if (existingPanel == null)
            {
                pausePanel = new GameObject("PausePanel");
                pausePanel.transform.SetParent(prefabRoot.transform, false);
                var rect = pausePanel.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;

                var img = pausePanel.AddComponent<Image>();
                img.sprite = uiSprite;
                img.color = new Color(0.05f, 0.04f, 0.08f, 0.72f);
            }
            else
            {
                pausePanel = existingPanel.gameObject;
            }
            pausePanel.SetActive(false);

            var pauseCtrl = prefabRoot.GetComponent<PauseMenuController>();
            if (pauseCtrl == null) pauseCtrl = prefabRoot.AddComponent<PauseMenuController>();
            pauseCtrl.Configure(inputReader, pausePanel);

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, HudPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MobileUIPolishSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
