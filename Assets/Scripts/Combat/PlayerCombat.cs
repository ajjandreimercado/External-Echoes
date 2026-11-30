using System.Collections.Generic;
using UnityEngine;
using EternalEchoes.Core;
using EternalEchoes.Movement;

namespace EternalEchoes.Combat
{
    /// <summary>
    /// Handles player melee attacks and skill abilities with cooldown and stamina gating.
    /// </summary>
    public class PlayerCombat : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private CombatAbilitySO _basicAttack;
        [SerializeField] private CombatAbilitySO _skillAbility;

        private PlayerMovement _movement;
        private PlayerAnimator _animator;
        private HealthComponent _health;
        private StaminaComponent _stamina;

        private float _attackCooldownTimer;
        private float _skillCooldownTimer;

        private void Awake()
        {
            CacheComponents();
        }

        private void OnEnable()
        {
            CacheComponents();
            if (_inputReader != null)
            {
                _inputReader.AttackEvent += HandleAttackInput;
                _inputReader.SkillEvent += HandleSkillInput;
            }
            if (_health != null)
            {
                _health.OnDamaged += HandleDamaged;
                _health.OnDied += HandleDied;
            }
        }

        private void OnDisable()
        {
            if (_inputReader != null)
            {
                _inputReader.AttackEvent -= HandleAttackInput;
                _inputReader.SkillEvent -= HandleSkillInput;
            }
            if (_health != null)
            {
                _health.OnDamaged -= HandleDamaged;
                _health.OnDied -= HandleDied;
            }
        }

        private void Update()
        {
            StepCooldowns(Time.deltaTime);
        }

        public void Configure(InputReader inputReader, CombatAbilitySO basicAttack, CombatAbilitySO skillAbility)
        {
            if (isActiveAndEnabled && _inputReader != null)
            {
                _inputReader.AttackEvent -= HandleAttackInput;
                _inputReader.SkillEvent -= HandleSkillInput;
            }

            _inputReader = inputReader;
            _basicAttack = basicAttack;
            _skillAbility = skillAbility;

            if (isActiveAndEnabled && _inputReader != null)
            {
                _inputReader.AttackEvent += HandleAttackInput;
                _inputReader.SkillEvent += HandleSkillInput;
            }
        }

        public void StepCooldowns(float deltaTime)
        {
            if (_attackCooldownTimer > 0f) _attackCooldownTimer = Mathf.Max(0f, _attackCooldownTimer - deltaTime);
            if (_skillCooldownTimer > 0f) _skillCooldownTimer = Mathf.Max(0f, _skillCooldownTimer - deltaTime);
        }

        private void HandleAttackInput() => TryAttack();
        private void HandleSkillInput() => TrySkill();

        private void HandleDamaged(DamageInfo _)
        {
            CacheComponents();
            if (_health != null && _health.IsAlive && _animator != null)
            {
                _animator.TriggerHurt();
            }
        }

        public void HandleDied()
        {
            CacheComponents();
            if (_movement != null) _movement.SetMovementLocked(true);
            if (_animator != null) _animator.SetDead(true);
        }

        public bool TryAttack() => TryExecuteAbility(_basicAttack, ref _attackCooldownTimer);

        public bool TrySkill() => TryExecuteAbility(_skillAbility, ref _skillCooldownTimer);

        private bool TryExecuteAbility(CombatAbilitySO ability, ref float cooldownTimer)
        {
            CacheComponents();

            if (ability == null || cooldownTimer > 0f) return false;
            if (_health != null && !_health.IsAlive) return false;
            if (ability.StaminaCost > 0f && (_stamina == null || !_stamina.TryConsume(ability.StaminaCost)))
            {
                return false;
            }

            cooldownTimer = ability.Cooldown;

            Vector2 origin = transform.position;
            Vector2 facing = _movement != null ? _movement.FacingDirection : Vector2.down;
            Vector2 hitCenter = origin + facing * ability.ForwardOffset;

            Collider2D[] hits = Physics2D.OverlapCircleAll(hitCenter, ability.HitRadius, ability.TargetLayers);
            var hitTargets = new HashSet<IDamageable>();

            foreach (Collider2D col in hits)
            {
                if (col == null || col.gameObject == gameObject) continue;
                var damageable = col.GetComponentInParent<IDamageable>();
                if (damageable == null || !damageable.IsAlive || !hitTargets.Add(damageable)) continue;
                if (ReferenceEquals(damageable, _health)) continue;

                Vector2 away = ((Vector2)col.transform.position - origin);
                Vector2 dir = away.sqrMagnitude > 0.0001f ? away.normalized : facing;
                damageable.TakeDamage(new DamageInfo(ability.Damage, dir * ability.KnockbackForce, origin));
            }

            if (_animator != null) _animator.TriggerAttack();
            return true;
        }

        private void CacheComponents()
        {
            if (_movement == null) _movement = GetComponent<PlayerMovement>();
            if (_animator == null) _animator = GetComponent<PlayerAnimator>();
            if (_health == null) _health = GetComponent<HealthComponent>();
            if (_stamina == null) _stamina = GetComponent<StaminaComponent>();
        }
    }
}
