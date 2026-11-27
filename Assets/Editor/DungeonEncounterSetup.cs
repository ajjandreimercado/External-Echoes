using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Core;
using EternalEchoes.Dungeon;

public static class DungeonEncounterSetup
{
    private const string DungeonDir = "Assets/ScriptableObjects/Dungeon";
    private const string EventsDir = "Assets/ScriptableObjects/Events";
    private const string StarterEncounterPath = "Assets/ScriptableObjects/Dungeon/StarterEncounter.asset";
    private const string RoomClearedEventPath = "Assets/ScriptableObjects/Events/RoomClearedEvent.asset";
    private const string SentinelPrefabPath = "Assets/Prefabs/Enemies/SkeletonSentinel.prefab";

    [MenuItem("Eternal Echoes/Setup/Create Dungeon Encounter Assets")]
    public static void Execute()
    {
        Debug.Log("[DungeonEncounterSetup] Creating StarterEncounter.asset and RoomClearedEvent.asset...");

        var sentinel = AssetDatabase.LoadAssetAtPath<GameObject>(SentinelPrefabPath);
        if (sentinel == null)
        {
            Debug.LogError($"[DungeonEncounterSetup] Missing {SentinelPrefabPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var encounter = LoadOrCreate<EncounterConfigSO>(StarterEncounterPath, DungeonDir);
        encounter.SetSpawns(new[]
        {
            new EncounterSpawnEntry(sentinel, new Vector2(4.5f, 1.5f)),
            new EncounterSpawnEntry(sentinel, new Vector2(5.5f, -2.0f))
        });
        EditorUtility.SetDirty(encounter);

        LoadOrCreate<GameEvent>(RoomClearedEventPath, EventsDir);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[DungeonEncounterSetup] Completed successfully.");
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
