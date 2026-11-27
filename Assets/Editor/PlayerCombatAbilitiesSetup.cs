using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;

public static class PlayerCombatAbilitiesSetup
{
    private const string AbilitiesDir = "Assets/ScriptableObjects/Abilities";
    private const string InputReaderPath = "Assets/ScriptableObjects/Core/InputReader.asset";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";

    [MenuItem("Eternal Echoes/Setup/Setup Player Combat Abilities")]
    public static void Execute()
    {
        Debug.Log("[PlayerCombatAbilitiesSetup] Creating ability SOs and wiring PlayerCombat...");

        if (!Directory.Exists(AbilitiesDir)) Directory.CreateDirectory(AbilitiesDir);

        var basicSlash = LoadOrCreate($"{AbilitiesDir}/BasicSlash.asset");
        basicSlash.Configure(damage: 25f, hitRadius: 0.85f, forwardOffset: 0.7f, cooldown: 0.35f, staminaCost: 0f, knockbackForce: 4f);
        EditorUtility.SetDirty(basicSlash);

        var echoBurst = LoadOrCreate($"{AbilitiesDir}/EchoBurst.asset");
        echoBurst.Configure(damage: 45f, hitRadius: 1.6f, forwardOffset: 0f, cooldown: 2.5f, staminaCost: 30f, knockbackForce: 6f);
        EditorUtility.SetDirty(echoBurst);

        var inputReader = AssetDatabase.LoadAssetAtPath<InputReader>(InputReaderPath);
        if (inputReader == null)
        {
            Debug.LogError($"[PlayerCombatAbilitiesSetup] Missing InputReader at {InputReaderPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var prefabRoot = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
        try
        {
            var combat = prefabRoot.GetComponent<PlayerCombat>();
            if (combat == null) combat = prefabRoot.AddComponent<PlayerCombat>();
            combat.Configure(inputReader, basicSlash, echoBurst);
            PrefabUtility.SaveAsPrefabAsset(prefabRoot, PlayerPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[PlayerCombatAbilitiesSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static CombatAbilitySO LoadOrCreate(string path)
    {
        var asset = AssetDatabase.LoadAssetAtPath<CombatAbilitySO>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<CombatAbilitySO>();
            AssetDatabase.CreateAsset(asset, path);
        }
        return asset;
    }
}
