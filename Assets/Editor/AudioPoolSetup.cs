using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Audio;

public static class AudioPoolSetup
{
    private const string PrefabPath = "Assets/Prefabs/Audio/AudioPoolPlayer.prefab";

    [MenuItem("Eternal Echoes/Setup/Create AudioPoolPlayer Prefab")]
    public static void Execute()
    {
        Debug.Log("[AudioPoolSetup] Creating AudioPoolPlayer.prefab...");

        string dir = Path.GetDirectoryName(PrefabPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

        var go = new GameObject("AudioPoolPlayer");
        go.AddComponent<AudioPoolPlayer>();

        PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
        Object.DestroyImmediate(go);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[AudioPoolSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
