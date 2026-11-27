using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Enemies;
using EternalEchoes.Movement;

namespace EternalEchoes.Tests.EditMode
{
    public class FirstEncounterTests
    {
        [Test]
        public void GameScene_ContainsPlayerHudCameraAndTwoEnemies()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity", OpenSceneMode.Single);
            Assert.IsTrue(scene.IsValid());

            var roots = scene.GetRootGameObjects();
            Assert.IsTrue(roots.Any(g => g.name == "Main Camera"));
            Assert.IsTrue(roots.Any(g => g.name == "Player"));
            Assert.IsTrue(roots.Any(g => g.name == "PlayerHUDCanvas"));

            int enemyCount = roots.Count(g => g.name.StartsWith("SkeletonSentinel"));
            Assert.AreEqual(2, enemyCount);
        }

        [Test]
        public void PlayerAndSkeletonSentinelPrefab_CanExchangeDamageUntilEnemyDefeat()
        {
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Player.prefab");
            var enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/SkeletonSentinel.prefab");
            Assert.NotNull(playerPrefab);
            Assert.NotNull(enemyPrefab);

            var player = Object.Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
            var enemy = Object.Instantiate(enemyPrefab, new Vector3(0.8f, 0f, 0f), Quaternion.identity);

            var playerMovement = player.GetComponent<PlayerMovement>();
            var playerCombat = player.GetComponent<PlayerCombat>();
            var enemyHealth = enemy.GetComponent<HealthComponent>();
            var enemyLifecycle = enemy.GetComponent<EnemyLifecycle>();

            enemyLifecycle.ResetEnemy();
            player.GetComponent<HealthComponent>().ResetHealth();
            playerMovement.HandleMove(Vector2.right);
            Physics2D.SyncTransforms();

            // BasicSlash deals 25 damage; SkeletonSentinel has 60 HP -> 3 hits to defeat
            Assert.IsTrue(playerCombat.TryAttack());
            Assert.AreEqual(35f, enemyHealth.CurrentHealth, 0.001f);

            playerCombat.StepCooldowns(0.5f);
            Assert.IsTrue(playerCombat.TryAttack());
            Assert.AreEqual(10f, enemyHealth.CurrentHealth, 0.001f);

            playerCombat.StepCooldowns(0.5f);
            Assert.IsTrue(playerCombat.TryAttack());
            Assert.AreEqual(0f, enemyHealth.CurrentHealth, 0.001f);
            Assert.IsFalse(enemyHealth.IsAlive);

            // Clean up
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(enemy);
        }
    }
}
