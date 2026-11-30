using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using EternalEchoes.Movement;
using EternalEchoes.Story;
using EternalEchoes.UI;

namespace EternalEchoes.Tests.EditMode
{
    public class DialogueUITests
    {
        [Test]
        public void IntroCutscene_AssetAndSceneExist_AndRegisteredInBuildSettings()
        {
            var seq = AssetDatabase.LoadAssetAtPath<DialogueSequenceSO>("Assets/ScriptableObjects/Dialogue/Intro_Awakening.asset");
            Assert.NotNull(seq, "Intro_Awakening.asset should exist.");
            Assert.GreaterOrEqual(seq.Lines.Count, 3, "Intro sequence should have at least 3 story lines.");

            const string scenePath = "Assets/Scenes/IntroCutscene.unity";
            Assert.IsTrue(File.Exists(scenePath), "IntroCutscene.unity should exist.");
            Assert.IsTrue(EditorBuildSettings.scenes.Any(s => s.path == scenePath && s.enabled));
        }

        [Test]
        public void DialogueUIView_ShowsLineAndChoices_LocksMovement_AndHidesOnEnd()
        {
            var rootGo = new GameObject("TestDialogue");
            var runner = rootGo.AddComponent<DialogueRunner>();
            var playerGo = new GameObject("Player");
            var movement = playerGo.AddComponent<PlayerMovement>();

            var panel = new GameObject("Panel");
            var speaker = new GameObject("Speaker").AddComponent<Text>();
            var body = new GameObject("Body").AddComponent<Text>();
            var portrait = new GameObject("Portrait").AddComponent<Image>();
            var advance = new GameObject("Advance").AddComponent<Button>();
            var choiceBtn = new GameObject("Choice0").AddComponent<Button>();
            var choiceLbl = new GameObject("ChoiceLbl0").AddComponent<Text>();

            var seq = ScriptableObject.CreateInstance<DialogueSequenceSO>();
            seq.Configure("test_ui", new List<DialogueLine>
            {
                new DialogueLine
                {
                    Speaker = "Elder Veylan",
                    Text = "Welcome to The Last Haven.",
                    NextLineIndex = -1,
                    Choices = new List<DialogueChoice>
                    {
                        new DialogueChoice { ChoiceText = "Tell me more.", TargetLineIndex = -1 }
                    }
                }
            });

            try
            {
                var view = rootGo.AddComponent<DialogueUIView>();
                view.Configure(runner, panel, speaker, body, portrait, advance, new[] { choiceBtn }, new[] { choiceLbl }, null, movement);

                Assert.IsFalse(view.IsVisible);
                runner.StartDialogue(seq);

                Assert.IsTrue(view.IsVisible);
                Assert.AreEqual("Elder Veylan", speaker.text);
                Assert.AreEqual("Welcome to The Last Haven.", body.text);
                Assert.IsTrue(movement.MovementLocked);
                Assert.IsTrue(choiceBtn.gameObject.activeSelf);
                Assert.AreEqual("Tell me more.", choiceLbl.text);

                runner.SelectChoice(0);
                Assert.IsFalse(view.IsVisible);
                Assert.IsFalse(movement.MovementLocked);
            }
            finally
            {
                Object.DestroyImmediate(seq);
                Object.DestroyImmediate(rootGo);
                Object.DestroyImmediate(playerGo);
                Object.DestroyImmediate(panel);
                Object.DestroyImmediate(speaker.gameObject);
                Object.DestroyImmediate(body.gameObject);
                Object.DestroyImmediate(portrait.gameObject);
                Object.DestroyImmediate(advance.gameObject);
                Object.DestroyImmediate(choiceBtn.gameObject);
                Object.DestroyImmediate(choiceLbl.gameObject);
            }
        }
    }
}
