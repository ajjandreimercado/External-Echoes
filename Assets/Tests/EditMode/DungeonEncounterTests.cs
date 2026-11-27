using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Dungeon;
using EternalEchoes.Enemies;

namespace EternalEchoes.Tests.EditMode
{
    public class DungeonEncounterTests
    {
        [Test]
        public void EnemyPool_PrewarmAndReuse_DoesNotAllocateExtraInstances()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/SkeletonSentinel.prefab");
            Assert.NotNull(prefab);

            var poolGo = new GameObject("TestPool");
            var pool = poolGo.AddComponent<EnemyPool>();

            pool.Prewarm(prefab, 2);
            Assert.AreEqual(2, pool.TotalAllocatedCount);

            var e1 = pool.Spawn(prefab, new Vector3(1f, 0f, 0f));
            var e2 = pool.Spawn(prefab, new Vector3(2f, 0f, 0f));
            Assert.AreEqual(2, pool.TotalAllocatedCount);

            e1.SetActive(false);
            var reused = pool.Spawn(prefab, new Vector3(3f, 0f, 0f));
            Assert.AreSame(e1, reused);
            Assert.AreEqual(2, pool.TotalAllocatedCount);

            Object.DestroyImmediate(poolGo);
        }

        [Test]
        public void RoomEncounterController_FiresOnRoomCleared_WhenAllEnemiesDie()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/SkeletonSentinel.prefab");
            var encounter = ScriptableObject.CreateInstance<EncounterConfigSO>();
            encounter.SetSpawns(new[]
            {
                new EncounterSpawnEntry(prefab, new Vector2(2f, 0f)),
                new EncounterSpawnEntry(prefab, new Vector2(4f, 0f))
            });

            var host = new GameObject("EncounterHost");
            var pool = host.AddComponent<EnemyPool>();
            var controller = host.AddComponent<RoomEncounterController>();
            controller.Configure(pool, null);

            int clearedCount = 0;
            controller.OnRoomCleared += () => clearedCount++;

            controller.StartEncounter(encounter, Vector2.zero);
            Assert.AreEqual(2, controller.RemainingEnemies);
            Assert.IsFalse(controller.IsRoomCleared);

            var enemies = host.GetComponentsInChildren<HealthComponent>(true);
            Assert.AreEqual(2, enemies.Length);

            enemies[0].TakeDamage(new DamageInfo(999f));
            Assert.AreEqual(1, controller.RemainingEnemies);
            Assert.AreEqual(0, clearedCount);

            enemies[1].TakeDamage(new DamageInfo(999f));
            Assert.AreEqual(0, controller.RemainingEnemies);
            Assert.IsTrue(controller.IsRoomCleared);
            Assert.AreEqual(1, clearedCount);

            Object.DestroyImmediate(host);
            Object.DestroyImmediate(encounter);
        }
    }
}
