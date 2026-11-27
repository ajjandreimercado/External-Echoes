using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Dungeon;

public static class DungeonLayoutSetup
{
    private const string DungeonDir = "Assets/ScriptableObjects/Dungeon";
    private const string LayoutPath = "Assets/ScriptableObjects/Dungeon/RuinedKingdomLayout.asset";
    private const string StarterEncounterPath = "Assets/ScriptableObjects/Dungeon/StarterEncounter.asset";

    [MenuItem("Eternal Echoes/Setup/Create Dungeon Layout Asset")]
    public static void Execute()
    {
        Debug.Log("[DungeonLayoutSetup] Creating RuinedKingdomLayout.asset...");

        if (!Directory.Exists(DungeonDir)) Directory.CreateDirectory(DungeonDir);

        var starter = AssetDatabase.LoadAssetAtPath<EncounterConfigSO>(StarterEncounterPath);
        if (starter == null)
        {
            Debug.LogError($"[DungeonLayoutSetup] Missing {StarterEncounterPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var layout = AssetDatabase.LoadAssetAtPath<DungeonLayoutConfigSO>(LayoutPath);
        if (layout == null)
        {
            layout = ScriptableObject.CreateInstance<DungeonLayoutConfigSO>();
            AssetDatabase.CreateAsset(layout, LayoutPath);
        }

        layout.Configure(5, new[] { starter }, starter);
        EditorUtility.SetDirty(layout);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[DungeonLayoutSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
