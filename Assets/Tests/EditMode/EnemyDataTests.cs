using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Enemies;

namespace EternalEchoes.Tests.EditMode
{
    public class EnemyDataTests
    {
        [Test]
        public void TransformRuntimeSet_AddRemoveAndDeduplicate_WorksCleanly()
        {
            var set = ScriptableObject.CreateInstance<TransformRuntimeSet>();
            var go = new GameObject("Player");

            set.Add(go.transform);
            set.Add(go.transform);
            Assert.AreEqual(1, set.Items.Count);
            Assert.AreEqual(go.transform, set.GetFirstOrNull());

            set.Remove(go.transform);
            Assert.AreEqual(0, set.Items.Count);
            Assert.IsNull(set.GetFirstOrNull());

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(set);
        }

        [Test]
        public void EnemyStatsSO_Configure_StoresValues()
        {
            var stats = ScriptableObject.CreateInstance<EnemyStatsSO>();
            stats.Configure(60f, 0.2f, 3.2f, 7f, 1.1f, 15f, 1.2f, 0.25f, 4f);

            Assert.AreEqual(60f, stats.MaxHealth, 0.001f);
            Assert.AreEqual(0.2f, stats.KnockbackResistance, 0.001f);
            Assert.AreEqual(3.2f, stats.MoveSpeed, 0.001f);
            Assert.AreEqual(15f, stats.AttackDamage, 0.001f);

            Object.DestroyImmediate(stats);
        }

        [Test]
        public void KnockbackReceiver_AppliesResistanceAndDecays()
        {
            var go = new GameObject("Target");
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            go.AddComponent<HealthComponent>();
            var kb = go.AddComponent<KnockbackReceiver>();
            kb.SetResistance(0.5f);

            kb.HandleDamaged(new DamageInfo(10f, new Vector2(10f, 0f)));
            Assert.IsTrue(kb.IsKnockedBack);
            Assert.AreEqual(5f, kb.KnockbackVelocity.x, 0.001f);

            kb.StepKnockback(0.5f);
            Assert.IsFalse(kb.IsKnockedBack);

            Object.DestroyImmediate(go);
        }
    }
}
