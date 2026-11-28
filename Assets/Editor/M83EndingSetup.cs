using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Story;

public static class M83EndingSetup
{
    private const string DialogueDir = "Assets/ScriptableObjects/Dialogue";
    private const string CycleContinuesPath = "Assets/ScriptableObjects/Dialogue/Ending_CycleContinues.asset";
    private const string CrownReclaimedPath = "Assets/ScriptableObjects/Dialogue/Ending_CrownReclaimed.asset";
    private const string EternalAwakeningPath = "Assets/ScriptableObjects/Dialogue/Ending_EternalAwakening.asset";
    private const string ElderFinalePath = "Assets/ScriptableObjects/Dialogue/Elder_FinaleDialogue.asset";

    [MenuItem("Eternal Echoes/Setup/M8.3 Endings & Finale")]
    public static void Execute()
    {
        Debug.Log("[M83EndingSetup] Creating M8.3 ending definitions and Elder finale dialogue...");

        if (!Directory.Exists(DialogueDir))
        {
            Directory.CreateDirectory(DialogueDir);
        }

        var cycleContinues = LoadOrCreate<EndingDefinitionSO>(CycleContinuesPath);
        cycleContinues.Configure(
            "ending_cycle_continues",
            "The Cycle Continues",
            "Without the kingdom's forgotten truths, the mist claims The Last Haven once more, and the warrior awakens at the threshold.",
            0,
            new string[0]);
        EditorUtility.SetDirty(cycleContinues);

        var crownReclaimed = LoadOrCreate<EndingDefinitionSO>(CrownReclaimedPath);
        crownReclaimed.Configure(
            "ending_crown_reclaimed",
            "Crown Reclaimed",
            "With the Abyssal Sovereign's fall laid bare, the warrior claims the shattered crown—halting the curse for a fragile age.",
            50,
            new[] { "found_sovereign_fall" });
        EditorUtility.SetDirty(crownReclaimed);

        var eternalAwakening = LoadOrCreate<EndingDefinitionSO>(EternalAwakeningPath);
        eternalAwakening.Configure(
            "ending_eternal_awakening",
            "Eternal Awakening",
            "Bearing the Sovereign's memory, the Haven Oath, and Elder Veylan's witness, the warrior unravels the repeating cycle forever.",
            100,
            new[] { "found_sovereign_fall", "found_haven_oath", "elder_acknowledged_echo" });
        EditorUtility.SetDirty(eternalAwakening);

        var finale = LoadOrCreate<DialogueSequenceSO>(ElderFinalePath);
        var lines = new List<DialogueLine>
        {
            new DialogueLine
            {
                Speaker = "Elder Veylan",
                Text = "The Sanctum's echoes converge upon you, warrior. What truth do you carry to the end of the cycle?",
                NextLineIndex = -1,
                Choices = new List<DialogueChoice>
                {
                    new DialogueChoice
                    {
                        ChoiceText = "Speak the Haven Oath and reveal the Sovereign's truth.",
                        RequiredFlag = "found_haven_oath",
                        GrantedFlag = "elder_finale_witnessed",
                        TargetLineIndex = 1
                    },
                    new DialogueChoice
                    {
                        ChoiceText = "Recount the Abyssal Sovereign's fall.",
                        RequiredFlag = "found_sovereign_fall",
                        GrantedFlag = "elder_finale_witnessed",
                        TargetLineIndex = 2
                    },
                    new DialogueChoice
                    {
                        ChoiceText = "I am not ready to end this yet.",
                        RequiredFlag = string.Empty,
                        GrantedFlag = string.Empty,
                        TargetLineIndex = -1
                    }
                }
            },
            new DialogueLine
            {
                Speaker = "Elder Veylan",
                Text = "The Haven Oath remembered at last... Then the Eternal Awakening is within your grasp.",
                NextLineIndex = -1
            },
            new DialogueLine
            {
                Speaker = "Elder Veylan",
                Text = "So the Sovereign has fallen. Yet without the Haven Oath, the crown's weight may bind you still.",
                NextLineIndex = -1
            }
        };
        finale.Configure("elder_finale_dialogue", lines);
        EditorUtility.SetDirty(finale);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[M83EndingSetup] Completed successfully.");
    }

    private static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }

        return asset;
    }
}
