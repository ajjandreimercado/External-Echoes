using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Dungeon;
using EternalEchoes.Roguelite;
using EternalEchoes.Story;

namespace EternalEchoes.Tests.EditMode
{
    public class M8ContentTests
    {
        [Test]
        public void AbyssalSovereign_SpawnsInSunkenSanctumBossRoom_AndClearsOnDefeat()
        {
            var layout = AssetDatabase.LoadAssetAtPath<DungeonLayoutConfigSO>("Assets/ScriptableObjects/Dungeon/SunkenSanctumLayout.asset");
            var bossEncounter = AssetDatabase.LoadAssetAtPath<EncounterConfigSO>("Assets/ScriptableObjects/Dungeon/AbyssalSovereignEncounter.asset");
            Assert.NotNull(layout);
            Assert.NotNull(bossEncounter);
            Assert.AreSame(bossEncounter, layout.MiniBossEncounter);

            var host = new GameObject("Area2BossHost");
            var pool = host.AddComponent<EnemyPool>();
            var controller = host.AddComponent<RoomEncounterController>();
            controller.Configure(pool, null);

            controller.StartEncounter(bossEncounter, Vector2.zero);
            Assert.AreEqual(1, controller.RemainingEnemies);

            var bossHealth = host.GetComponentInChildren<HealthComponent>(true);
            Assert.NotNull(bossHealth);
            Assert.AreEqual(350f, bossHealth.MaxHealth, 0.001f);

            bossHealth.TakeDamage(new DamageInfo(350f));
            Assert.IsTrue(controller.IsRoomCleared);

            Object.DestroyImmediate(host);
        }

        [Test]
        public void ExpandedMemoriesAndUpgrades_ExistAndAreConfigured()
        {
            var mem1 = AssetDatabase.LoadAssetAtPath<MemoryFragmentSO>("Assets/ScriptableObjects/Dialogue/Memory_SovereignFall.asset");
            var mem2 = AssetDatabase.LoadAssetAtPath<MemoryFragmentSO>("Assets/ScriptableObjects/Dialogue/Memory_HavenOath.asset");
            var up1 = AssetDatabase.LoadAssetAtPath<RunUpgradeSO>("Assets/ScriptableObjects/Upgrades/SovereignFury.asset");
            var up2 = AssetDatabase.LoadAssetAtPath<RunUpgradeSO>("Assets/ScriptableObjects/Upgrades/AbyssalWard.asset");

            Assert.NotNull(mem1);
            Assert.NotNull(mem2);
            Assert.AreEqual("found_sovereign_fall", mem1.GrantedStoryFlag);
            Assert.AreEqual("found_haven_oath", mem2.GrantedStoryFlag);

            Assert.NotNull(up1);
            Assert.NotNull(up2);
            Assert.AreEqual(18f, up1.BonusAmount, 0.001f);
            Assert.AreEqual(40f, up2.BonusAmount, 0.001f);
        }
    }
}
