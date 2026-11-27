using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class ConfigurePixelPerfectCamera
{
    public static void Execute()
    {
        Debug.Log("[PixelPerfectCamera] Configuring Pixel Perfect Camera in SampleScene...");
        string scenePath = "Assets/Scenes/SampleScene.unity";
        var scene = EditorSceneManager.OpenScene(scenePath);

        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            var camObj = GameObject.Find("Main Camera");
            if (camObj != null) mainCam = camObj.GetComponent<Camera>();
        }

        if (mainCam == null)
        {
            Debug.LogError("[PixelPerfectCamera] Main Camera not found in scene!");
            EditorApplication.Exit(1);
            return;
        }

        var ppc = mainCam.GetComponent<PixelPerfectCamera>();
        if (ppc == null)
        {
            ppc = mainCam.gameObject.AddComponent<PixelPerfectCamera>();
        }

        ppc.assetsPPU = 16;
        ppc.refResolutionX = 320;
        ppc.refResolutionY = 180;
        ppc.upscaleRT = true;
        ppc.pixelSnapping = true;
        ppc.cropFrameX = false;
        ppc.cropFrameY = false;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Debug.Log("[PixelPerfectCamera] Pixel Perfect Camera successfully configured and saved!");
        EditorApplication.Exit(0);
    }
}
