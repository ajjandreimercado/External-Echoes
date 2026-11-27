using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;

public static class PlayerCombatFoundationSetup
{
    private const string VariablesDir = "Assets/ScriptableObjects/Variables";
    private const string EventsDir = "Assets/ScriptableObjects/Events";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";

    [MenuItem("Eternal Echoes/Setup/Setup Player Health & Stamina")]
    public static void Execute()
    {
        Debug.Log("[PlayerCombatFoundationSetup] Creating SO channels and wiring Player prefab...");

        var curHp = LoadOrCreate<FloatVariable>($"{VariablesDir}/PlayerCurrentHealth.asset");
        var maxHp = LoadOrCreate<FloatVariable>($"{VariablesDir}/PlayerMaxHealth.asset");
        var curStam = LoadOrCreate<FloatVariable>($"{VariablesDir}/PlayerCurrentStamina.asset");
        var maxStam = LoadOrCreate<FloatVariable>($"{VariablesDir}/PlayerMaxStamina.asset");
        var diedEvent = LoadOrCreate<GameEvent>($"{EventsDir}/PlayerDiedEvent.asset");

        var prefabRoot = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
        try
        {
            var health = prefabRoot.GetComponent<HealthComponent>();
            if (health == null) health = prefabRoot.AddComponent<HealthComponent>();
            health.Configure(curHp, maxHp, null, diedEvent);

            var stamina = prefabRoot.GetComponent<StaminaComponent>();
            if (stamina == null) stamina = prefabRoot.AddComponent<StaminaComponent>();
            stamina.Configure(curStam, maxStam);

            if (prefabRoot.GetComponent<DamageFlashFeedback>() == null)
            {
                prefabRoot.AddComponent<DamageFlashFeedback>();
            }

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, PlayerPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[PlayerCombatFoundationSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        string dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        return asset;
    }
}
