using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Story;

public static class MemoryQuestSetup
{
    private const string SpritePath = "Assets/Art/Sprites/Items/MemoryOrbPlaceholder.png";
    private const string QuestPath = "Assets/ScriptableObjects/Dialogue/Quest_FallenCrown.asset";
    private const string MemoryPath = "Assets/ScriptableObjects/Dialogue/Memory_FirstEcho.asset";
    private const string PrefabPath = "Assets/Prefabs/Dungeon/MemoryEchoPickup.prefab";

    [MenuItem("Eternal Echoes/Setup/Create Memory Pickup & First Quest")]
    public static void Execute()
    {
        Debug.Log("[MemoryQuestSetup] Creating MemoryOrbPlaceholder, Quest_FallenCrown, and MemoryEchoPickup.prefab...");

        CreatePlaceholderOrbIfNeeded();

        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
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
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;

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

    private static void CreatePlaceholderOrbIfNeeded()
    {
        if (File.Exists(SpritePath)) return;

        EnsureDirectory(Path.GetDirectoryName(SpritePath));
        var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        var clear = new Color32(0, 0, 0, 0);
        var aura = new Color32(145, 95, 225, 255);
        var core = new Color32(235, 200, 110, 255);

        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                float dx = x - 7.5f;
                float dy = y - 7.5f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d <= 2.5f) tex.SetPixel(x, y, core);
                else if (d <= 5.5f) tex.SetPixel(x, y, aura);
                else tex.SetPixel(x, y, clear);
            }
        }

        tex.Apply();
        File.WriteAllBytes(SpritePath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(SpritePath, ImportAssetOptions.ForceUpdate);
    }

    private static void EnsureDirectory(string dir)
    {
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
    }
}
