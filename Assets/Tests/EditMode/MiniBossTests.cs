using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Dungeon;
using EternalEchoes.Enemies;

namespace EternalEchoes.Tests.EditMode
{
    public class MiniBossTests
    {
        [Test]
        public void RuinedWarden_SpawnsInBossRoom_AndClearsOnDefeat()
        {
            var layout = AssetDatabase.LoadAssetAtPath<DungeonLayoutConfigSO>("Assets/ScriptableObjects/Dungeon/RuinedKingdomLayout.asset");
            var bossEncounter = AssetDatabase.LoadAssetAtPath<EncounterConfigSO>("Assets/ScriptableObjects/Dungeon/RuinedWardenEncounter.asset");
            Assert.NotNull(layout);
            Assert.NotNull(bossEncounter);
            Assert.AreSame(bossEncounter, layout.MiniBossEncounter);

            var host = new GameObject("BossRoomHost");
            var pool = host.AddComponent<EnemyPool>();
            var controller = host.AddComponent<RoomEncounterController>();
            controller.Configure(pool, null);

            controller.StartEncounter(bossEncounter, Vector2.zero);
            Assert.AreEqual(1, controller.RemainingEnemies);

            var bossHealth = host.GetComponentInChildren<HealthComponent>(true);
            Assert.NotNull(bossHealth);
            Assert.AreEqual(220f, bossHealth.MaxHealth, 0.001f);

            bossHealth.TakeDamage(new DamageInfo(220f));
            Assert.IsTrue(controller.IsRoomCleared);
            Assert.AreEqual(0, controller.RemainingEnemies);

            Object.DestroyImmediate(host);
        }
    }
}
