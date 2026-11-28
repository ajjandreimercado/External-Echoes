using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Story;

public static class MemoryQuestSetup
{
    private const string OrbArtPath = "Assets/Art/Sprites/Items/MemoryOrb.aseprite";
    private const string OrbAnimDir = "Assets/Art/Animations/Items";
    private const string QuestPath = "Assets/ScriptableObjects/Dialogue/Quest_FallenCrown.asset";
    private const string MemoryPath = "Assets/ScriptableObjects/Dialogue/Memory_FirstEcho.asset";
    private const string PrefabPath = "Assets/Prefabs/Dungeon/MemoryEchoPickup.prefab";

    /// <summary>M9.5: animated orb art on the existing pickup prefab.</summary>
    public static void ApplyArt()
    {
        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            AsepriteAnimation.Animate(root, OrbArtPath, "MemoryOrb", OrbAnimDir);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    [MenuItem("Eternal Echoes/Setup/Create Memory Pickup & First Quest")]
    public static void Execute()
    {
        Debug.Log("[MemoryQuestSetup] Creating Quest_FallenCrown, and MemoryEchoPickup.prefab...");

        var memory = AssetDatabase.LoadAssetAtPath<MemoryFragmentSO>(MemoryPath);

        EnsureDirectory(Path.GetDirectoryName(QuestPath));
        var quest = AssetDatabase.LoadAssetAtPath<QuestDefinitionSO>(QuestPath);
        if (quest == null)
        {
            quest = ScriptableObject.CreateInstance<QuestDefinitionSO>();
            AssetDatabase.CreateAsset(quest, QuestPath);
        }
        quest.Configure(
            "quest_fallen_crown",
            "Echoes of the Fallen Crown",
            new[]
            {
                "Recover the Shattered Banner memory in the ruins.",
                "Speak with Elder Veylan in The Last Haven.",
                "Defeat the Ruined Warden."
            });
        EditorUtility.SetDirty(quest);

        EnsureDirectory(Path.GetDirectoryName(PrefabPath));
        var go = new GameObject("MemoryEchoPickup");
        go.AddComponent<SpriteRenderer>();
        AsepriteAnimation.Animate(go, OrbArtPath, "MemoryOrb", OrbAnimDir);

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.6f;

        var pickup = go.AddComponent<MemoryPickup>();
        pickup.Configure(memory, quest, 1);

        PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
        Object.DestroyImmediate(go);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MemoryQuestSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void EnsureDirectory(string dir)
    {
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
    }
}
