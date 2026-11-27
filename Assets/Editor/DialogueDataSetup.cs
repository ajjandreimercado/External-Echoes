using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Story;

public static class DialogueDataSetup
{
    private const string DialogueDir = "Assets/ScriptableObjects/Dialogue";
    private const string ElderGreetingPath = "Assets/ScriptableObjects/Dialogue/Elder_HavenGreeting.asset";

    [MenuItem("Eternal Echoes/Setup/Create Sample Dialogue Asset")]
    public static void Execute()
    {
        Debug.Log("[DialogueDataSetup] Creating Elder_HavenGreeting.asset...");

        if (!Directory.Exists(DialogueDir)) Directory.CreateDirectory(DialogueDir);
        var asset = AssetDatabase.LoadAssetAtPath<DialogueSequenceSO>(ElderGreetingPath);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<DialogueSequenceSO>();
            AssetDatabase.CreateAsset(asset, ElderGreetingPath);
        }

        var lines = new List<DialogueLine>
        {
            new DialogueLine
            {
                Speaker = "Elder Veylan",
                Text = "Another cycle turns, warrior. What did you uncover in the ruins?",
                NextLineIndex = -1,
                Choices = new List<DialogueChoice>
                {
                    new DialogueChoice
                    {
                        ChoiceText = "Show the Shattered Banner.",
                        RequiredFlag = "found_first_echo",
                        GrantedFlag = "elder_acknowledged_echo",
                        TargetLineIndex = 1
                    },
                    new DialogueChoice
                    {
                        ChoiceText = "I will return soon.",
                        RequiredFlag = string.Empty,
                        GrantedFlag = string.Empty,
                        TargetLineIndex = -1
                    }
                }
            },
            new DialogueLine
            {
                Speaker = "Elder Veylan",
                Text = "The Fallen Crown's crest... Seek the Ruined Warden in the deep halls.",
                NextLineIndex = -1
            }
        };

        asset.Configure("elder_haven_greeting", lines);
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[DialogueDataSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
