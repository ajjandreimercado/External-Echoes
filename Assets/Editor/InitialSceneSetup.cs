using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;

public static class InitialSceneSetup
{
    private const string ScenePath = "Assets/Scenes/GameScene.unity";
    private const string InputActionsPath = "Assets/Settings/GameInputActions.inputactions";

    [MenuItem("Eternal Echoes/Setup/Create Initial Game Scene")]
    public static void Execute()
    {
        Debug.Log("[InitialSceneSetup] Creating initial GameScene...");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 1. Main Camera with URP 2D + PixelPerfectCamera
        var cameraGo = new GameObject("Main Camera")
        {
            tag = "MainCamera"
        };
        cameraGo.transform.position = new Vector3(0f, 0f, -10f);

        var cam = cameraGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.625f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(13, 11, 20, 255); // #0D0B14 dark fantasy void

        cameraGo.AddComponent<UniversalAdditionalCameraData>();

        var ppc = cameraGo.AddComponent<PixelPerfectCamera>();
        ppc.assetsPPU = 16;
        ppc.refResolutionX = 320;
        ppc.refResolutionY = 180;
        ppc.gridSnapping = PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
        ppc.cropFrame = PixelPerfectCamera.CropFrame.None;

        // 2. Global Light 2D
        var lightGo = new GameObject("Global Light 2D");
        var light2D = lightGo.AddComponent<Light2D>();
        light2D.lightType = Light2D.LightType.Global;
        light2D.intensity = 1.0f;
        light2D.color = Color.white;

        // 3. EventSystem with InputSystemUIInputModule
        var eventSystemGo = new GameObject("EventSystem");
        eventSystemGo.AddComponent<EventSystem>();
        var uiModule = eventSystemGo.AddComponent<InputSystemUIInputModule>();

        var inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
        if (inputActions == null)
        {
            Debug.LogError($"[InitialSceneSetup] Failed to load InputActionAsset at {InputActionsPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }
        uiModule.actionsAsset = inputActions;

        // 4. Save scene and register as primary build scene
        bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
        if (!saved)
        {
            Debug.LogError($"[InitialSceneSetup] Failed to save scene at {ScenePath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[InitialSceneSetup] Successfully created and registered {ScenePath}.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    public static void Verify()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        if (!scene.IsValid())
        {
            Debug.LogError($"[InitialSceneSetup] Scene invalid: {ScenePath}");
            EditorApplication.Exit(1);
            return;
        }

        var cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("[InitialSceneSetup] Main Camera missing!");
            EditorApplication.Exit(1);
            return;
        }

        var ppc = cam.GetComponent<PixelPerfectCamera>();
        if (ppc == null || ppc.assetsPPU != 16 || ppc.refResolutionX != 320 || ppc.refResolutionY != 180)
        {
            Debug.LogError("[InitialSceneSetup] PixelPerfectCamera missing or misconfigured!");
            EditorApplication.Exit(1);
            return;
        }

        var light2D = Object.FindFirstObjectByType<Light2D>();
        if (light2D == null || light2D.lightType != Light2D.LightType.Global)
        {
            Debug.LogError("[InitialSceneSetup] Global Light 2D missing or wrong type!");
            EditorApplication.Exit(1);
            return;
        }

        var uiModule = Object.FindFirstObjectByType<InputSystemUIInputModule>();
        if (uiModule == null || uiModule.actionsAsset == null)
        {
            Debug.LogError("[InitialSceneSetup] InputSystemUIInputModule missing or actionsAsset unassigned!");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log("[InitialSceneSetup] Scene verification PASSED.");
        EditorApplication.Exit(0);
    }
}
