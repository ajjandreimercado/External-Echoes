using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Story;

namespace EternalEchoes.Tests.EditMode
{
    public class MemoryQuestTests
    {
        [Test]
        public void MemoryPickup_Collect_UnlocksMemoryAdvancesQuestAndDeactivates()
        {
            var memory = AssetDatabase.LoadAssetAtPath<MemoryFragmentSO>("Assets/ScriptableObjects/Dialogue/Memory_FirstEcho.asset");
            var quest = AssetDatabase.LoadAssetAtPath<QuestDefinitionSO>("Assets/ScriptableObjects/Dialogue/Quest_FallenCrown.asset");
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Dungeon/MemoryEchoPickup.prefab");

            Assert.NotNull(memory);
            Assert.NotNull(quest);
            Assert.NotNull(prefab);
            Assert.AreEqual(3, quest.Steps.Count);

            var trackerGo = new GameObject("StoryTracker");
            var tracker = trackerGo.AddComponent<StoryStateTracker>();

            var pickupGo = Object.Instantiate(prefab);
            var pickup = pickupGo.GetComponent<MemoryPickup>();
            Assert.NotNull(pickup);

            Assert.IsTrue(pickup.Collect(tracker));
            Assert.IsTrue(tracker.HasMemory(memory.MemoryId));
            Assert.IsTrue(tracker.HasFlag(memory.GrantedStoryFlag));
            Assert.AreEqual(1, tracker.GetQuestStage(quest.QuestId));
            Assert.IsFalse(pickupGo.activeSelf);

            Object.DestroyImmediate(trackerGo);
            Object.DestroyImmediate(pickupGo);
        }
    }
}
