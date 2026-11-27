using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Enemies;

namespace EternalEchoes.Tests.EditMode
{
    public class EnemyAITests
    {
        [Test]
        public void EnemyAI_TransitionsIdleChaseWindup_AndDealsDamage()
        {
            var stats = ScriptableObject.CreateInstance<EnemyStatsSO>();
            stats.Configure(60f, 0f, 3.2f, 7f, 1.1f, 15f, 1.2f, 0.25f, 4f);

            var playerSet = ScriptableObject.CreateInstance<TransformRuntimeSet>();

            var playerGo = new GameObject("Player");
            playerGo.transform.position = new Vector3(10f, 0f, 0f);
            var playerHealth = playerGo.AddComponent<HealthComponent>();
            playerHealth.ResetHealth();
            playerSet.Add(playerGo.transform);

            var enemyGo = new GameObject("Enemy");
            enemyGo.transform.position = Vector3.zero;
            var ai = enemyGo.AddComponent<EnemyAI>();
            ai.Configure(stats, playerSet);

            // Out of detection range (10 > 7) -> stays Idle
            ai.StepAI(0.016f);
            Assert.AreEqual(EnemyState.Idle, ai.CurrentState);

            // Enter detection range (5 <= 7) -> transitions to Chase
            playerGo.transform.position = new Vector3(5f, 0f, 0f);
            ai.StepAI(0.016f);
            Assert.AreEqual(EnemyState.Chase, ai.CurrentState);

            // Enter attack range (0.9 <= 1.1) -> transitions to WindupAttack
            playerGo.transform.position = new Vector3(0.9f, 0f, 0f);
            ai.StepAI(0.016f);
            Assert.AreEqual(EnemyState.WindupAttack, ai.CurrentState);
            Assert.AreEqual(100f, playerHealth.CurrentHealth, 0.001f);

            // Finish windup (0.25s) -> strikes player and returns to Chase
            ai.StepAI(0.3f);
            Assert.AreEqual(85f, playerHealth.CurrentHealth, 0.001f);
            Assert.AreEqual(EnemyState.Chase, ai.CurrentState);

            // Leave detection range -> returns to Idle
            playerGo.transform.position = new Vector3(15f, 0f, 0f);
            ai.StepAI(0.016f);
            Assert.AreEqual(EnemyState.Idle, ai.CurrentState);

            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(enemyGo);
            Object.DestroyImmediate(stats);
            Object.DestroyImmediate(playerSet);
        }
    }
}
