using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Story;

namespace EternalEchoes.Tests.EditMode
{
    public class DialogueEngineTests
    {
        [Test]
        public void DialogueRunner_FiltersFlagGatedChoices_GrantsFlag_AndBranches()
        {
            var seq = AssetDatabase.LoadAssetAtPath<DialogueSequenceSO>("Assets/ScriptableObjects/Dialogue/Elder_HavenGreeting.asset");
            Assert.NotNull(seq);

            var go = new GameObject("DialogueHost");
            var story = go.AddComponent<StoryStateTracker>();
            var runner = go.AddComponent<DialogueRunner>();
            runner.Configure(story);

            // Without 'found_first_echo', only 1 fallback choice is visible
            runner.StartDialogue(seq);
            Assert.IsTrue(runner.IsActive);
            Assert.AreEqual(1, runner.GetAvailableChoices().Count);

            // Selecting fallback ends dialogue
            Assert.IsTrue(runner.SelectChoice(0));
            Assert.IsFalse(runner.IsActive);

            // With 'found_first_echo', both choices appear; selecting index 0 grants flag and branches to line 1
            story.SetFlag("found_first_echo");
            runner.StartDialogue(seq);
            Assert.AreEqual(2, runner.GetAvailableChoices().Count);
            Assert.IsTrue(runner.SelectChoice(0));
            Assert.IsTrue(story.HasFlag("elder_acknowledged_echo"));
            Assert.IsTrue(runner.IsActive);
            Assert.That(runner.CurrentLine.Text, Does.Contain("Ruined Warden"));

            runner.Advance();
            Assert.IsFalse(runner.IsActive);

            Object.DestroyImmediate(go);
        }
    }
}
