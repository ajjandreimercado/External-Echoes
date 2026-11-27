using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Movement;

namespace EternalEchoes.Tests.EditMode
{
    public class PlayerDodgeTests
    {
        [Test]
        public void TryDodge_GrantsIFrames_AppliesVelocityOverride_AndExpiresCleanly()
        {
            var config = ScriptableObject.CreateInstance<DodgeConfigSO>();
            config.Configure(dodgeSpeed: 12f, dodgeDuration: 0.2f, iFrameDuration: 0.22f, cooldown: 0.65f, staminaCost: 20f);

            var go = new GameObject("Player");
            var movement = go.AddComponent<PlayerMovement>();
            movement.HandleMove(Vector2.right);
            var health = go.AddComponent<HealthComponent>();
            health.ResetHealth();
            var stamina = go.AddComponent<StaminaComponent>();
            stamina.ResetStamina();
            var dodge = go.AddComponent<PlayerDodge>();
            dodge.Configure(null, config);

            Assert.IsTrue(dodge.TryDodge());
            Assert.IsTrue(dodge.IsDodging);
            Assert.IsTrue(health.IsInvulnerable);
            Assert.AreEqual(80f, stamina.CurrentStamina, 0.001f);
            Assert.IsTrue(movement.VelocityOverride.HasValue);
            Assert.AreEqual(12f, movement.VelocityOverride.Value.x, 0.001f);

            // Damage blocked during i-frames
            health.TakeDamage(new DamageInfo(50f));
            Assert.AreEqual(100f, health.CurrentHealth, 0.001f);

            // Step past dashDuration (0.20s) but before iFrameDuration (0.22s)
            dodge.StepTimers(0.205f);
            Assert.IsFalse(dodge.IsDodging);
            Assert.IsFalse(movement.VelocityOverride.HasValue);
            Assert.IsTrue(health.IsInvulnerable);

            // Step past iFrameDuration -> vulnerable again
            dodge.StepTimers(0.05f);
            Assert.IsFalse(health.IsInvulnerable);
            health.TakeDamage(new DamageInfo(25f));
            Assert.AreEqual(75f, health.CurrentHealth, 0.001f);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(config);
        }

        [Test]
        public void TryDodge_RespectsCooldownAndStamina()
        {
            var config = ScriptableObject.CreateInstance<DodgeConfigSO>();
            config.Configure(dodgeSpeed: 12f, dodgeDuration: 0.2f, iFrameDuration: 0.22f, cooldown: 0.65f, staminaCost: 60f);

            var go = new GameObject("Player");
            var stamina = go.AddComponent<StaminaComponent>();
            stamina.ResetStamina();
            var dodge = go.AddComponent<PlayerDodge>();
            dodge.Configure(null, config);

            Assert.IsTrue(dodge.TryDodge());
            // Blocked while dodging / on cooldown
            Assert.IsFalse(dodge.TryDodge());

            // Cooldown clears, but stamina is 40 < 60
            dodge.StepTimers(0.7f);
            Assert.IsFalse(dodge.TryDodge());

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(config);
        }
    }
}
