using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Core;
using EternalEchoes.Dungeon;
using EternalEchoes.Roguelite;

namespace EternalEchoes.Tests.EditMode
{
    public class ExpeditionLifecycleTests
    {
        [Test]
        public void ExpeditionManager_VictoryAndDefeat_ResetTemporaryRunStateCleanly()
        {
            var layout = AssetDatabase.LoadAssetAtPath<DungeonLayoutConfigSO>("Assets/ScriptableObjects/Dungeon/RuinedKingdomLayout.asset");
            var upgrade = AssetDatabase.LoadAssetAtPath<RunUpgradeSO>("Assets/ScriptableObjects/Upgrades/EchoingEdge.asset");
            var runCurrency = ScriptableObject.CreateInstance<FloatVariable>();

            var host = new GameObject("ExpeditionHost");
            var pool = host.AddComponent<EnemyPool>();
            var encounterCtrl = host.AddComponent<RoomEncounterController>();
            encounterCtrl.Configure(pool, null);
            var roomMgr = host.AddComponent<DungeonRoomManager>();
            roomMgr.Configure(pool, encounterCtrl);
            var tracker = host.AddComponent<RunUpgradeTracker>();
            var expedition = host.AddComponent<ExpeditionManager>();
            expedition.Configure(roomMgr, encounterCtrl, pool, tracker, runCurrency);

            bool? lastOutcome = null;
            expedition.OnExpeditionEnded += v => lastOutcome = v;

            // 1. Start run & apply temporary upgrade
            expedition.StartExpedition(layout, 777);
            Assert.AreEqual(ExpeditionState.Active, expedition.State);
            tracker.ApplyUpgrade(upgrade);
            Assert.AreEqual(10f, tracker.GetTotalBonus(UpgradeStatType.AttackDamage), 0.001f);

            // Clear first combat room -> awards +15 currency
            expedition.HandleRoomCleared();
            Assert.AreEqual(15f, runCurrency.Value, 0.001f);

            // Simulate player death -> Defeat resets run state
            expedition.HandlePlayerDied();
            Assert.AreEqual(ExpeditionState.Defeat, expedition.State);
            Assert.IsFalse(lastOutcome.Value);
            Assert.AreEqual(0f, runCurrency.Value, 0.001f);
            Assert.AreEqual(0, tracker.ActiveUpgrades.Count);

            // 2. Start second run and clear all 5 rooms -> Victory
            expedition.StartExpedition(layout, 777);
            for (int i = 0; i < 5; i++)
            {
                expedition.HandleRoomCleared();
            }
            Assert.AreEqual(ExpeditionState.Victory, expedition.State);
            Assert.IsTrue(lastOutcome.Value);
            Assert.AreEqual(0f, runCurrency.Value, 0.001f);

            Object.DestroyImmediate(host);
            Object.DestroyImmediate(runCurrency);
        }
    }
}
