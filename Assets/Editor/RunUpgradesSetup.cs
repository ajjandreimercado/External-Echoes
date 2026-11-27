using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Roguelite;

public static class RunUpgradesSetup
{
    private const string UpgradesDir = "Assets/ScriptableObjects/Upgrades";

    [MenuItem("Eternal Echoes/Setup/Create Starter Run Upgrades")]
    public static void Execute()
    {
        Debug.Log("[RunUpgradesSetup] Creating starter RunUpgradeSO assets...");

        CreateUpgrade("EchoingEdge", "echoing_edge", "Echoing Edge", "+10 Attack Damage [PLACEHOLDER]", UpgradeStatType.AttackDamage, 10f);
        CreateUpgrade("PhantomStride", "phantom_stride", "Phantom Stride", "+0.75 Move Speed [PLACEHOLDER]", UpgradeStatType.MoveSpeed, 0.75f);
        CreateUpgrade("IronResolve", "iron_resolve", "Iron Resolve", "+25 Max Health [PLACEHOLDER]", UpgradeStatType.MaxHealth, 25f);
        CreateUpgrade("EndlessBreath", "endless_breath", "Endless Breath", "+5 Stamina Regen [PLACEHOLDER]", UpgradeStatType.StaminaRegen, 5f);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[RunUpgradesSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void CreateUpgrade(string fileName, string id, string title, string desc, UpgradeStatType stat, float bonus)
    {
        if (!Directory.Exists(UpgradesDir)) Directory.CreateDirectory(UpgradesDir);
        string path = $"{UpgradesDir}/{fileName}.asset";
        var asset = AssetDatabase.LoadAssetAtPath<RunUpgradeSO>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<RunUpgradeSO>();
            AssetDatabase.CreateAsset(asset, path);
        }
        asset.Configure(id, title, desc, stat, bonus);
        EditorUtility.SetDirty(asset);
    }
}
