using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Enemies;

namespace EternalEchoes.Tests.EditMode
{
    public class EnemyLifecycleTests
    {
        [Test]
        public void EnemyLifecycle_AppliesStats_HandlesDeath_AndResetsForPooling()
        {
            var stats = ScriptableObject.CreateInstance<EnemyStatsSO>();
            stats.Configure(60f, 0.25f, 3.2f, 7f, 1.1f, 15f, 1.2f, 0.25f, 4f);

            var go = new GameObject("TestEnemy");
            go.AddComponent<SpriteRenderer>();
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            var col = go.AddComponent<BoxCollider2D>();
            var health = go.AddComponent<HealthComponent>();
            go.AddComponent<KnockbackReceiver>();
            var ai = go.AddComponent<EnemyAI>();
            ai.Configure(stats, null);
            var lifecycle = go.AddComponent<EnemyLifecycle>();
            lifecycle.Configure(stats, null);
            lifecycle.ResetEnemy();

            Assert.AreEqual(60f, health.MaxHealth, 0.001f);
            Assert.AreEqual(60f, health.CurrentHealth, 0.001f);
            Assert.IsTrue(col.enabled);

            // Simulate lethal damage + death handler
            health.TakeDamage(new DamageInfo(60f));
            lifecycle.HandleDied();
            Assert.AreEqual(EnemyState.Dead, ai.CurrentState);
            Assert.IsFalse(col.enabled);
            Assert.IsFalse(go.activeSelf);

            // Re-enable & reset for pooling
            go.SetActive(true);
            lifecycle.ResetEnemy();
            Assert.AreEqual(60f, health.CurrentHealth, 0.001f);
            Assert.IsTrue(health.IsAlive);
            Assert.AreEqual(EnemyState.Idle, ai.CurrentState);
            Assert.IsTrue(col.enabled);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(stats);
        }
    }
}
