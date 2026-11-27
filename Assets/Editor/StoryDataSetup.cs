using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Core;
using EternalEchoes.Story;

public static class StoryDataSetup
{
    private const string DialogueDir = "Assets/ScriptableObjects/Dialogue";
    private const string EventsDir = "Assets/ScriptableObjects/Events";
    private const string FirstMemoryPath = "Assets/ScriptableObjects/Dialogue/Memory_FirstEcho.asset";
    private const string MemoryCollectedEventPath = "Assets/ScriptableObjects/Events/MemoryCollectedEvent.asset";

    [MenuItem("Eternal Echoes/Setup/Create Story Data Assets")]
    public static void Execute()
    {
        Debug.Log("[StoryDataSetup] Creating Memory_FirstEcho.asset and MemoryCollectedEvent.asset...");

        var memory = LoadOrCreate<MemoryFragmentSO>(FirstMemoryPath, DialogueDir);
        memory.Configure(
            "mem_first_echo",
            "Shattered Banner",
            "A torn violet standard of the Fallen Kingdom, still warm with fading echo light.",
            "found_first_echo");
        EditorUtility.SetDirty(memory);

        LoadOrCreate<GameEvent>(MemoryCollectedEventPath, EventsDir);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[StoryDataSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static T LoadOrCreate<T>(string path, string dir) where T : ScriptableObject
    {
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        return asset;
    }
}
