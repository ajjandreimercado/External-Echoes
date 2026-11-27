using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Story;

namespace EternalEchoes.Tests.EditMode
{
    public class StoryStateTests
    {
        [Test]
        public void StoryStateTracker_CollectsMemory_AdvancesQuest_AndRoundTripsState()
        {
            var memory = ScriptableObject.CreateInstance<MemoryFragmentSO>();
            memory.Configure("mem_01", "First Echo", "Lore", "flag_first_echo");

            var go = new GameObject("StoryTracker");
            var tracker = go.AddComponent<StoryStateTracker>();

            Assert.IsTrue(tracker.CollectMemory(memory));
            // Duplicate collect should return false
            Assert.IsFalse(tracker.CollectMemory(memory));

            Assert.IsTrue(tracker.HasMemory("mem_01"));
            Assert.IsTrue(tracker.HasFlag("flag_first_echo"));
            Assert.AreEqual(1, tracker.CollectedMemoryCount);

            tracker.AdvanceQuest("quest_crown", 2);
            Assert.AreEqual(2, tracker.GetQuestStage("quest_crown"));

            // Cannot regress quest stage
            tracker.AdvanceQuest("quest_crown", 1);
            Assert.AreEqual(2, tracker.GetQuestStage("quest_crown"));

            // Round-trip export/import
            StoryStateData snapshot = tracker.ExportState();
            var go2 = new GameObject("StoryTracker2");
            var tracker2 = go2.AddComponent<StoryStateTracker>();
            tracker2.ImportState(snapshot);

            Assert.IsTrue(tracker2.HasMemory("mem_01"));
            Assert.IsTrue(tracker2.HasFlag("flag_first_echo"));
            Assert.AreEqual(2, tracker2.GetQuestStage("quest_crown"));

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(go2);
            Object.DestroyImmediate(memory);
        }
    }
}
