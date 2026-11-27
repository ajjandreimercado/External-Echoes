using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Core;

public static class CreateCoreAssets
{
    private const string CoreSoDir = "Assets/ScriptableObjects/Core";
    private const string InputReaderPath = "Assets/ScriptableObjects/Core/InputReader.asset";

    [MenuItem("Eternal Echoes/Setup/Create Core InputReader Asset")]
    public static void Execute()
    {
        if (!Directory.Exists(CoreSoDir))
        {
            Directory.CreateDirectory(CoreSoDir);
        }

        var existing = AssetDatabase.LoadAssetAtPath<InputReader>(InputReaderPath);
        if (existing == null)
        {
            var reader = ScriptableObject.CreateInstance<InputReader>();
            AssetDatabase.CreateAsset(reader, InputReaderPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[CreateCoreAssets] Created {InputReaderPath}");
        }
        else
        {
            Debug.Log($"[CreateCoreAssets] Verified existing {InputReaderPath}");
        }

        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
