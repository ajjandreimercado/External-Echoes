using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Progression;

public static class ProgressionAssetsSetup
{
    private const string UpgradesDir = "Assets/ScriptableObjects/Upgrades";
    private const string ItemsDir = "Assets/ScriptableObjects/Items";

    [MenuItem("Eternal Echoes/Setup/Create Progression Assets")]
    public static void Execute()
    {
        Debug.Log("[ProgressionAssetsSetup] Creating PermanentUpgradeSO and EquipmentItemSO assets...");

        var vitality = LoadOrCreate<PermanentUpgradeSO>($"{UpgradesDir}/Perm_Vitality.asset", UpgradesDir);
        vitality.Configure("perm_vitality", "Vitality Echo", PermanentStatType.MaxHealth, maxLevel: 5, baseCost: 20, costStep: 15, bonusPerLevel: 10f);
        EditorUtility.SetDirty(vitality);

        var might = LoadOrCreate<PermanentUpgradeSO>($"{UpgradesDir}/Perm_Might.asset", UpgradesDir);
        might.Configure("perm_might", "Might Echo", PermanentStatType.AttackDamage, maxLevel: 5, baseCost: 25, costStep: 20, bonusPerLevel: 5f);
        EditorUtility.SetDirty(might);

        var ironSword = LoadOrCreate<EquipmentItemSO>($"{ItemsDir}/Weapon_IronSword.asset", ItemsDir);
        ironSword.Configure("wpn_iron_sword", "Iron Sword", unlockCost: 0, damageBonus: 0f, unlockedByDefault: true);
        EditorUtility.SetDirty(ironSword);

        var echoBlade = LoadOrCreate<EquipmentItemSO>($"{ItemsDir}/Weapon_EchoBlade.asset", ItemsDir);
        echoBlade.Configure("wpn_echo_blade", "Echo Blade", unlockCost: 50, damageBonus: 12f, unlockedByDefault: false);
        EditorUtility.SetDirty(echoBlade);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ProgressionAssetsSetup] Completed successfully.");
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
