using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Movement;

namespace EternalEchoes.Tests.EditMode
{
    public class PlayerCombatTests
    {
        [Test]
        public void TryAttack_DealsDamageInRange_RespectsCooldown_AndExcludesSelf()
        {
            var slash = ScriptableObject.CreateInstance<CombatAbilitySO>();
            slash.Configure(25f, 1.0f, 0.7f, 0.35f, 0f, 4f);

            var playerGo = new GameObject("Player");
            playerGo.transform.position = Vector3.zero;
            var movement = playerGo.AddComponent<PlayerMovement>();
            movement.HandleMove(Vector2.right);
            var selfHealth = playerGo.AddComponent<HealthComponent>();
            selfHealth.ResetHealth();
            playerGo.AddComponent<BoxCollider2D>();
            var combat = playerGo.AddComponent<PlayerCombat>();
            combat.Configure(null, slash, null);

            var targetGo = new GameObject("DummyTarget");
            targetGo.transform.position = new Vector3(0.8f, 0f, 0f);
            var targetHealth = targetGo.AddComponent<HealthComponent>();
            targetHealth.ResetHealth();
            targetGo.AddComponent<BoxCollider2D>();

            Physics2D.SyncTransforms();

            Assert.IsTrue(combat.TryAttack());
            Assert.AreEqual(75f, targetHealth.CurrentHealth, 0.001f);
            Assert.AreEqual(100f, selfHealth.CurrentHealth, 0.001f);

            // Cooldown should block immediate second attack
            Assert.IsFalse(combat.TryAttack());

            // After cooldown elapses, attack succeeds again
            combat.StepCooldowns(0.4f);
            Assert.IsTrue(combat.TryAttack());
            Assert.AreEqual(50f, targetHealth.CurrentHealth, 0.001f);

            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(targetGo);
            Object.DestroyImmediate(slash);
        }

        [Test]
        public void TrySkill_ConsumesStamina_AndRejectsWhenInsufficient()
        {
            var skill = ScriptableObject.CreateInstance<CombatAbilitySO>();
            skill.Configure(45f, 1.6f, 0f, 0.1f, 60f, 6f);

            var playerGo = new GameObject("Player");
            var stamina = playerGo.AddComponent<StaminaComponent>();
            stamina.ResetStamina();
            var combat = playerGo.AddComponent<PlayerCombat>();
            combat.Configure(null, null, skill);

            var targetGo = new GameObject("DummyTarget");
            targetGo.transform.position = new Vector3(1.0f, 0f, 0f);
            var targetHealth = targetGo.AddComponent<HealthComponent>();
            targetHealth.ResetHealth();
            targetGo.AddComponent<BoxCollider2D>();

            Physics2D.SyncTransforms();

            Assert.IsTrue(combat.TrySkill());
            Assert.AreEqual(40f, stamina.CurrentStamina, 0.001f);
            Assert.AreEqual(55f, targetHealth.CurrentHealth, 0.001f);

            // Cooldown clears, but stamina (40) < cost (60)
            combat.StepCooldowns(0.2f);
            Assert.IsFalse(combat.TrySkill());

            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(targetGo);
            Object.DestroyImmediate(skill);
        }

        [Test]
        public void PlayerDeath_LocksPlayerMovementAndPreventsAttack()
        {
            var slash = ScriptableObject.CreateInstance<CombatAbilitySO>();
            slash.Configure(25f, 1.0f, 0.7f, 0.35f, 0f, 4f);

            var playerGo = new GameObject("Player");
            var movement = playerGo.AddComponent<PlayerMovement>();
            var health = playerGo.AddComponent<HealthComponent>();
            health.ResetHealth();
            var combat = playerGo.AddComponent<PlayerCombat>();
            combat.Configure(null, slash, null);

            movement.HandleMove(Vector2.right);

            health.TakeDamage(new DamageInfo(100f));
            combat.HandleDied();
            Assert.IsFalse(health.IsAlive);
            Assert.IsTrue(movement.MovementLocked);
            Assert.AreEqual(Vector2.zero, movement.MoveInput);
            Assert.IsFalse(combat.TryAttack());

            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(slash);
        }
    }
}
