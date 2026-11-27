using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Enemies;

namespace EternalEchoes.Tests.EditMode
{
    public class ContentExpansionEnemyTests
    {
        [TestCase("Assets/Prefabs/Enemies/ShadowStalker.prefab", 35f)]
        [TestCase("Assets/Prefabs/Enemies/VoidAcolyte.prefab", 45f)]
        public void ArchetypePrefab_InitializesWithConfiguredStats(string path, float expectedHealth)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.IsNotNull(prefab, path);
            Assert.IsNotNull(prefab.GetComponent<EnemyAI>());

            var go = Object.Instantiate(prefab);
            try
            {
                go.GetComponent<EnemyLifecycle>().ResetEnemy(); // EditMode skips OnEnable
                Assert.AreEqual(expectedHealth, go.GetComponent<HealthComponent>().CurrentHealth, 0.001f);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void RangedEnemyAI_IdleChaseWindup_SpawnsProjectile_AndHoldsRange()
        {
            var stats = ScriptableObject.CreateInstance<EnemyStatsSO>();
            stats.Configure(45f, 0f, 2.4f, 10f, 6f, 18f, 1.8f, 0.4f, 3f);
            var playerSet = ScriptableObject.CreateInstance<TransformRuntimeSet>();
            var playerGo = new GameObject("Player");
            playerGo.transform.position = new Vector3(20f, 0f, 0f);
            playerSet.Add(playerGo.transform);

            var projectilePrefab = new GameObject("ProjectilePrefab");
            projectilePrefab.AddComponent<EnemyProjectile>();

            var enemyGo = new GameObject("Acolyte");
            var ai = enemyGo.AddComponent<RangedEnemyAI>();
            ai.Configure(stats, playerSet);
            ai.ConfigureProjectile(projectilePrefab.GetComponent<EnemyProjectile>(), 7f, 3f);

            try
            {
                ai.StepAI(0.016f);
                Assert.AreEqual(EnemyState.Idle, ai.CurrentState);

                playerGo.transform.position = new Vector3(8f, 0f, 0f);
                ai.StepAI(0.016f);
                Assert.AreEqual(EnemyState.Chase, ai.CurrentState);

                playerGo.transform.position = new Vector3(5f, 0f, 0f);
                ai.StepAI(0.016f);
                Assert.AreEqual(EnemyState.WindupAttack, ai.CurrentState);

                ai.StepAI(0.5f);
                Assert.AreEqual(EnemyState.Chase, ai.CurrentState);
                var shot = Object.FindObjectsByType<EnemyProjectile>(FindObjectsSortMode.None);
                Assert.AreEqual(2, shot.Length, "prefab + one spawned projectile");
                var spawned = shot[0].gameObject == projectilePrefab ? shot[1] : shot[0];
                Assert.IsTrue(spawned.gameObject.activeSelf);
                Assert.AreEqual(Vector2.right, spawned.Direction);

                // On cooldown inside attack range: holds position instead of closing to melee.
                ai.StepAI(0.016f);
                Assert.AreEqual(Vector2.zero, ai.DesiredVelocity);
                Object.DestroyImmediate(spawned.gameObject);
            }
            finally
            {
                Object.DestroyImmediate(enemyGo);
                Object.DestroyImmediate(playerGo);
                Object.DestroyImmediate(projectilePrefab);
                Object.DestroyImmediate(stats);
                Object.DestroyImmediate(playerSet);
            }
        }

        [Test]
        public void EnemyProjectile_DamagesTarget_IgnoresOwnerAndEnemies_AndExpires()
        {
            var owner = new GameObject("Owner");
            var enemy = new GameObject("OtherEnemy");
            enemy.AddComponent<HealthComponent>();
            enemy.AddComponent<EnemyAI>();
            var player = new GameObject("Player");
            var playerHealth = player.AddComponent<HealthComponent>();
            playerHealth.ResetHealth();

            var projGo = new GameObject("Projectile");
            var proj = projGo.AddComponent<EnemyProjectile>();

            try
            {
                proj.Launch(Vector2.zero, Vector2.right, 5f, 18f, 1f, owner);
                proj.StepProjectile(0.5f);
                Assert.AreEqual(2.5f, projGo.transform.position.x, 0.001f);

                Assert.IsFalse(proj.TryHit(owner));
                Assert.IsFalse(proj.TryHit(enemy));
                Assert.IsTrue(projGo.activeSelf);

                Assert.IsTrue(proj.TryHit(player));
                Assert.AreEqual(82f, playerHealth.CurrentHealth, 0.001f);
                Assert.IsFalse(projGo.activeSelf);

                proj.Launch(Vector2.zero, Vector2.right, 5f, 18f, 1f, owner);
                Assert.IsTrue(projGo.activeSelf);
                proj.StepProjectile(1.1f);
                Assert.IsFalse(projGo.activeSelf);
            }
            finally
            {
                Object.DestroyImmediate(projGo);
                Object.DestroyImmediate(player);
                Object.DestroyImmediate(enemy);
                Object.DestroyImmediate(owner);
            }
        }
    }
}
