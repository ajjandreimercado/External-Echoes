using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;

public static class PlayerDodgeSetup
{
    private const string AbilitiesDir = "Assets/ScriptableObjects/Abilities";
    private const string DodgeConfigPath = "Assets/ScriptableObjects/Abilities/PlayerDodgeConfig.asset";
    private const string InputReaderPath = "Assets/ScriptableObjects/Core/InputReader.asset";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";

    [MenuItem("Eternal Echoes/Setup/Setup Player Dodge")]
    public static void Execute()
    {
        Debug.Log("[PlayerDodgeSetup] Creating PlayerDodgeConfig.asset and wiring PlayerDodge...");

        if (!Directory.Exists(AbilitiesDir)) Directory.CreateDirectory(AbilitiesDir);

        var config = AssetDatabase.LoadAssetAtPath<DodgeConfigSO>(DodgeConfigPath);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<DodgeConfigSO>();
            AssetDatabase.CreateAsset(config, DodgeConfigPath);
        }
        config.Configure(dodgeSpeed: 12f, dodgeDuration: 0.2f, iFrameDuration: 0.22f, cooldown: 0.65f, staminaCost: 20f);
        EditorUtility.SetDirty(config);

        var inputReader = AssetDatabase.LoadAssetAtPath<InputReader>(InputReaderPath);
        if (inputReader == null)
        {
            Debug.LogError($"[PlayerDodgeSetup] Missing InputReader at {InputReaderPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var prefabRoot = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
        try
        {
            var dodge = prefabRoot.GetComponent<PlayerDodge>();
            if (dodge == null) dodge = prefabRoot.AddComponent<PlayerDodge>();
            dodge.Configure(inputReader, config);
            PrefabUtility.SaveAsPrefabAsset(prefabRoot, PlayerPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[PlayerDodgeSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
