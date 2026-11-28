using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Story;

namespace EternalEchoes.Tests.EditMode
{
    public class M8EndingTests
    {
        private GameObject _host;
        private StoryStateTracker _story;
        private List<EndingDefinitionSO> _endings;

        [SetUp]
        public void SetUp()
        {
            _host = new GameObject("M8EndingTestHost");
            _story = _host.AddComponent<StoryStateTracker>();

            var cycle = AssetDatabase.LoadAssetAtPath<EndingDefinitionSO>("Assets/ScriptableObjects/Dialogue/Ending_CycleContinues.asset");
            var crown = AssetDatabase.LoadAssetAtPath<EndingDefinitionSO>("Assets/ScriptableObjects/Dialogue/Ending_CrownReclaimed.asset");
            var awakening = AssetDatabase.LoadAssetAtPath<EndingDefinitionSO>("Assets/ScriptableObjects/Dialogue/Ending_EternalAwakening.asset");

            Assert.NotNull(cycle);
            Assert.NotNull(crown);
            Assert.NotNull(awakening);

            // Intentionally unsorted to verify deterministic priority resolution
            _endings = new List<EndingDefinitionSO> { cycle, awakening, crown };
        }

        [TearDown]
        public void TearDown()
        {
            if (_host != null)
            {
                Object.DestroyImmediate(_host);
            }
        }

        [Test]
        public void EndingEvaluator_ResolvesCycleContinues_WhenNoFlagsSet()
        {
            EndingDefinitionSO result = EndingEvaluator.Evaluate(_story, _endings);

            Assert.NotNull(result);
            Assert.AreEqual("ending_cycle_continues", result.EndingId);
        }

        [Test]
        public void EndingEvaluator_ResolvesCrownReclaimed_WhenSovereignFallFlagSet()
        {
            _story.SetFlag("found_sovereign_fall");

            EndingDefinitionSO result = EndingEvaluator.Evaluate(_story, _endings);

            Assert.NotNull(result);
            Assert.AreEqual("ending_crown_reclaimed", result.EndingId);
        }

        [Test]
        public void EndingEvaluator_ResolvesEternalAwakening_RegardlessOfAssetOrder()
        {
            _story.SetFlag("found_sovereign_fall");
            _story.SetFlag("found_haven_oath");
            _story.SetFlag("elder_acknowledged_echo");

            EndingDefinitionSO result = EndingEvaluator.Evaluate(_story, _endings);
            Assert.NotNull(result);
            Assert.AreEqual("ending_eternal_awakening", result.EndingId);

            // Reverse list order and verify identical deterministic output
            _endings.Reverse();
            EndingDefinitionSO reversedResult = EndingEvaluator.Evaluate(_story, _endings);
            Assert.NotNull(reversedResult);
            Assert.AreEqual("ending_eternal_awakening", reversedResult.EndingId);
        }

        [Test]
        public void EndingEvaluator_HandlesNullInputsSafely()
        {
            Assert.IsNull(EndingEvaluator.Evaluate(null, _endings));
            Assert.IsNull(EndingEvaluator.Evaluate(_story, null));
            Assert.IsNull(EndingEvaluator.Evaluate(_story, new List<EndingDefinitionSO>()));
        }

        [Test]
        public void ElderFinaleDialogue_LoadsAndFiltersChoicesByStoryFlags()
        {
            var seq = AssetDatabase.LoadAssetAtPath<DialogueSequenceSO>("Assets/ScriptableObjects/Dialogue/Elder_FinaleDialogue.asset");
            Assert.NotNull(seq);
            Assert.AreEqual("elder_finale_dialogue", seq.SequenceId);

            var runner = _host.AddComponent<DialogueRunner>();
            runner.Configure(_story);

            // No flags -> only fallback choice visible
            runner.StartDialogue(seq);
            Assert.IsTrue(runner.IsActive);
            Assert.AreEqual(1, runner.GetAvailableChoices().Count);
            Assert.IsTrue(runner.SelectChoice(0));
            Assert.IsFalse(runner.IsActive);

            // With both flags -> all 3 choices visible; selecting Haven Oath grants finale flag and branches
            _story.SetFlag("found_sovereign_fall");
            _story.SetFlag("found_haven_oath");
            runner.StartDialogue(seq);
            Assert.AreEqual(3, runner.GetAvailableChoices().Count);
            Assert.IsTrue(runner.SelectChoice(0));
            Assert.IsTrue(_story.HasFlag("elder_finale_witnessed"));
            Assert.IsTrue(runner.IsActive);
            Assert.That(runner.CurrentLine.Text, Does.Contain("Eternal Awakening"));

            runner.Advance();
            Assert.IsFalse(runner.IsActive);
        }
    }
}
