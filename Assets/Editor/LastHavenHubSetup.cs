using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using EternalEchoes.Movement;
using EternalEchoes.Story;

public static class LastHavenHubSetup
{
    private const string HubScenePath = "Assets/Scenes/LastHavenHub.unity";
    private const string GameScenePath = "Assets/Scenes/GameScene.unity";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";
    private const string HudPrefabPath = "Assets/Prefabs/UI/PlayerHUDCanvas.prefab";
    private const string InputActionsPath = "Assets/Settings/GameInputActions.inputactions";
    private const string ElderDialoguePath = "Assets/ScriptableObjects/Dialogue/Elder_HavenGreeting.asset";
    private const string ElderArtPath = "Assets/Art/Sprites/Characters/ElderVeylan.aseprite";
    private const string PortalArtPath = "Assets/Art/Sprites/Environment/ExpeditionPortal.aseprite";
    public const string HubAnimDir = "Assets/Art/Animations/Hub";

    /// <summary>M9.5: puts the Aseprite art on the Elder and portal already in the hub scene.</summary>
    [MenuItem("Eternal Echoes/Setup/Apply Hub Art")]
    public static void ApplyArt()
    {
        var scene = EditorSceneManager.OpenScene(HubScenePath, OpenSceneMode.Single);
        foreach (var go in scene.GetRootGameObjects())
        {
            if (go.name == "ElderVeylan") AsepriteAnimation.Animate(go, ElderArtPath, "ElderVeylan", HubAnimDir);
            if (go.name == "ExpeditionPortal") AsepriteAnimation.Animate(go, PortalArtPath, "ExpeditionPortal", HubAnimDir);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        MemoryQuestSetup.ApplyArt();
        AssetDatabase.SaveAssets();
        Debug.Log("[LastHavenHubSetup] Hub art applied.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    [MenuItem("Eternal Echoes/Setup/Create Last Haven Hub Scene")]
    public static void Execute()
    {
        Debug.Log("[LastHavenHubSetup] Creating LastHavenHub.unity...");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 1. Main Camera
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        camGo.transform.position = new Vector3(0f, 0f, -10f);
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.625f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(18, 16, 28, 255); // #12101C hub sanctuary
        camGo.AddComponent<UniversalAdditionalCameraData>();

        var ppc = camGo.AddComponent<PixelPerfectCamera>();
        ppc.assetsPPU = 16;
        ppc.refResolutionX = 320;
        ppc.refResolutionY = 180;
        ppc.gridSnapping = PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
        ppc.cropFrame = PixelPerfectCamera.CropFrame.None;

        var camFollow = camGo.AddComponent<PixelPerfectCameraFollow>();

        // 2. Global Light 2D
        var lightGo = new GameObject("Global Light 2D");
        var light2D = lightGo.AddComponent<Light2D>();
        light2D.lightType = Light2D.LightType.Global;
        light2D.intensity = 1.0f;
        light2D.color = new Color(1f, 0.96f, 0.92f, 1f);

        // 3. EventSystem
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        var uiModule = esGo.AddComponent<InputSystemUIInputModule>();
        uiModule.actionsAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);

        // 4. Story Systems
        var storyGo = new GameObject("StorySystems");
        var storyTracker = storyGo.AddComponent<StoryStateTracker>();
        var dialogueRunner = storyGo.AddComponent<DialogueRunner>();
        dialogueRunner.Configure(storyTracker);

        // 5. Player & HUD
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        if (playerPrefab != null)
        {
            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab, scene);
            player.name = "Player";
            player.transform.position = Vector3.zero;
            camFollow.SetTarget(player.transform);
        }

        var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HudPrefabPath);
        if (hudPrefab != null)
        {
            var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, scene);
            hud.name = "PlayerHUDCanvas";
        }

        // 6. Elder Veylan NPC
        var elderGo = new GameObject("ElderVeylan");
        elderGo.transform.position = new Vector3(-3f, 1f, 0f);
        elderGo.AddComponent<SpriteRenderer>();
        AsepriteAnimation.Animate(elderGo, ElderArtPath, "ElderVeylan", HubAnimDir);
        var elderCol = elderGo.AddComponent<CircleCollider2D>();
        elderCol.isTrigger = true;
        elderCol.radius = 1.1f;
        var interactable = elderGo.AddComponent<DialogueInteractable>();
        var elderSeq = AssetDatabase.LoadAssetAtPath<DialogueSequenceSO>(ElderDialoguePath);
        interactable.Configure(elderSeq, dialogueRunner);

        // 7. Expedition Portal
        var portalGo = new GameObject("ExpeditionPortal");
        portalGo.transform.position = new Vector3(4f, 0f, 0f);
        portalGo.AddComponent<SpriteRenderer>();
        AsepriteAnimation.Animate(portalGo, PortalArtPath, "ExpeditionPortal", HubAnimDir);
        var portalCol = portalGo.AddComponent<CircleCollider2D>();
        portalCol.isTrigger = true;
        portalCol.radius = 1.0f;

        EditorSceneManager.SaveScene(scene, HubScenePath);
        // Re-run Eternal Echoes/Setup/Paint Rooms after this: a new hub scene has no room yet.

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(GameScenePath, true),
            new EditorBuildSettingsScene(HubScenePath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[LastHavenHubSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
