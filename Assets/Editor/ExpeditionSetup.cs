using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Core;

public static class ExpeditionSetup
{
    private const string VariablesDir = "Assets/ScriptableObjects/Variables";
    private const string RunCurrencyPath = "Assets/ScriptableObjects/Variables/RunCurrency.asset";

    [MenuItem("Eternal Echoes/Setup/Create Expedition RunCurrency Asset")]
    public static void Execute()
    {
        Debug.Log("[ExpeditionSetup] Creating RunCurrency.asset...");

        if (!Directory.Exists(VariablesDir)) Directory.CreateDirectory(VariablesDir);
        var asset = AssetDatabase.LoadAssetAtPath<FloatVariable>(RunCurrencyPath);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<FloatVariable>();
            AssetDatabase.CreateAsset(asset, RunCurrencyPath);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ExpeditionSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
