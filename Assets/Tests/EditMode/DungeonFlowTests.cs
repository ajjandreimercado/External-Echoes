using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Dungeon;

namespace EternalEchoes.Tests.EditMode
{
    public class DungeonFlowTests
    {
        [Test]
        public void DungeonRunGenerator_ProducesDeterministicSequenceEndingInMiniBoss()
        {
            var encounter = AssetDatabase.LoadAssetAtPath<EncounterConfigSO>("Assets/ScriptableObjects/Dungeon/StarterEncounter.asset");
            var layout = ScriptableObject.CreateInstance<DungeonLayoutConfigSO>();
            layout.Configure(5, new[] { encounter }, encounter);

            var runA = DungeonRunGenerator.Generate(layout, 12345);
            var runB = DungeonRunGenerator.Generate(layout, 12345);

            Assert.AreEqual(5, runA.Count);
            Assert.AreEqual(RoomType.Combat, runA[0].Type);
            Assert.AreEqual(RoomType.MiniBoss, runA[4].Type);
            Assert.AreEqual(1, runA.Count(r => r.Type == RoomType.Treasure));

            for (int i = 0; i < 5; i++)
            {
                Assert.AreEqual(runA[i].Type, runB[i].Type);
            }

            Object.DestroyImmediate(layout);
        }

        [Test]
        public void DungeonRoomManager_AdvancesThroughRunAndFiresCompletion()
        {
            var encounter = AssetDatabase.LoadAssetAtPath<EncounterConfigSO>("Assets/ScriptableObjects/Dungeon/StarterEncounter.asset");
            var layout = ScriptableObject.CreateInstance<DungeonLayoutConfigSO>();
            layout.Configure(3, new[] { encounter }, encounter);

            var host = new GameObject("DungeonHost");
            var pool = host.AddComponent<EnemyPool>();
            var controller = host.AddComponent<RoomEncounterController>();
            controller.Configure(pool, null);
            var manager = host.AddComponent<DungeonRoomManager>();
            manager.Configure(pool, controller);

            int entered = 0;
            int completed = 0;
            manager.OnRoomEntered += _ => entered++;
            manager.OnDungeonCompleted += () => completed++;

            manager.StartRun(layout, 42);
            Assert.AreEqual(0, manager.CurrentRoomIndex);
            Assert.AreEqual(RoomType.Combat, manager.CurrentRoom.Type);

            Assert.IsTrue(manager.AdvanceToNextRoom());
            Assert.AreEqual(RoomType.Treasure, manager.CurrentRoom.Type);
            Assert.IsTrue(controller.IsRoomCleared);

            Assert.IsTrue(manager.AdvanceToNextRoom());
            Assert.AreEqual(RoomType.MiniBoss, manager.CurrentRoom.Type);

            Assert.IsFalse(manager.AdvanceToNextRoom());
            Assert.AreEqual(3, entered);
            Assert.AreEqual(1, completed);

            Object.DestroyImmediate(host);
            Object.DestroyImmediate(layout);
        }
    }
}
