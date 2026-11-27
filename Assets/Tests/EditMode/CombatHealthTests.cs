using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;

namespace EternalEchoes.Tests.EditMode
{
    public class CombatHealthTests
    {
        [Test]
        public void HealthComponent_TakeDamageAndDeath_UpdatesFloatVarAndFiresDeathOnce()
        {
            var curHpVar = ScriptableObject.CreateInstance<FloatVariable>();
            var maxHpVar = ScriptableObject.CreateInstance<FloatVariable>();
            var diedEvent = ScriptableObject.CreateInstance<GameEvent>();

            var go = new GameObject("TestEntity");
            var health = go.AddComponent<HealthComponent>();
            health.Configure(curHpVar, maxHpVar, null, diedEvent);
            health.ResetHealth();

            int diedCount = 0;
            health.OnDied += () => diedCount++;

            health.TakeDamage(new DamageInfo(35f));
            Assert.AreEqual(65f, health.CurrentHealth, 0.001f);
            Assert.AreEqual(65f, curHpVar.Value, 0.001f);
            Assert.IsTrue(health.IsAlive);
            Assert.AreEqual(0, diedCount);

            health.TakeDamage(new DamageInfo(200f));
            Assert.AreEqual(0f, health.CurrentHealth, 0.001f);
            Assert.AreEqual(0f, curHpVar.Value, 0.001f);
            Assert.IsFalse(health.IsAlive);
            Assert.AreEqual(1, diedCount);

            // Further damage after death must not re-fire death
            health.TakeDamage(new DamageInfo(10f));
            Assert.AreEqual(1, diedCount);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(curHpVar);
            Object.DestroyImmediate(maxHpVar);
            Object.DestroyImmediate(diedEvent);
        }

        [Test]
        public void HealthComponent_Invulnerable_IgnoresDamage()
        {
            var go = new GameObject("TestEntity");
            var health = go.AddComponent<HealthComponent>();
            health.ResetHealth();
            health.IsInvulnerable = true;

            health.TakeDamage(new DamageInfo(50f));
            Assert.AreEqual(health.MaxHealth, health.CurrentHealth, 0.001f);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void StaminaComponent_TryConsumeAndRegen_RespectsDelayAndMax()
        {
            var curStamVar = ScriptableObject.CreateInstance<FloatVariable>();
            var maxStamVar = ScriptableObject.CreateInstance<FloatVariable>();

            var go = new GameObject("TestEntity");
            var stamina = go.AddComponent<StaminaComponent>();
            stamina.Configure(curStamVar, maxStamVar);
            stamina.ResetStamina();

            Assert.IsTrue(stamina.TryConsume(40f));
            Assert.AreEqual(60f, stamina.CurrentStamina, 0.001f);
            Assert.IsFalse(stamina.TryConsume(70f));

            // During 0.6s delay, regen should not increase stamina
            stamina.StepRegen(0.5f);
            Assert.AreEqual(60f, stamina.CurrentStamina, 0.001f);

            // Finish delay, then regen
            stamina.StepRegen(0.2f);
            stamina.StepRegen(1.0f);
            Assert.Greater(stamina.CurrentStamina, 60f);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(curStamVar);
            Object.DestroyImmediate(maxStamVar);
        }
    }
}
