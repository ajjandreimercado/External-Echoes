using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;

namespace EternalEchoes.Enemies
{
    public enum EnemyState
    {
        Idle,
        Chase,
        WindupAttack,
        Dead
    }

    /// <summary>
    /// State-machine-driven melee enemy AI targeting via TransformRuntimeSet.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyAI : MonoBehaviour
    {
        [SerializeField] private EnemyStatsSO _stats;
        [SerializeField] private TransformRuntimeSet _playerSet;

        private Rigidbody2D _rb;
        private KnockbackReceiver _knockback;
        private SpriteRenderer _spriteRenderer;

        private float _cooldownTimer;
        private float _windupTimer;
        private Vector2 _desiredVelocity;

        public EnemyState CurrentState { get; private set; } = EnemyState.Idle;
        public Vector2 DesiredVelocity => _desiredVelocity;
        protected EnemyStatsSO Stats => _stats;

        /// <summary>Ranged archetypes stop at attack range while on cooldown instead of closing to melee.</summary>
        protected virtual bool HoldsRange => false;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            _knockback = GetComponent<KnockbackReceiver>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            StepAI(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if (_rb == null) return;
            if (_knockback != null && _knockback.IsKnockedBack) return;
            _rb.linearVelocity = _desiredVelocity;
        }

        public void Configure(EnemyStatsSO stats, TransformRuntimeSet playerSet)
        {
            _stats = stats;
            _playerSet = playerSet;
        }

        public void ResetState()
        {
            CurrentState = EnemyState.Idle;
            _cooldownTimer = 0f;
            _windupTimer = 0f;
            _desiredVelocity = Vector2.zero;
            if (_rb != null) _rb.linearVelocity = Vector2.zero;
        }

        public void MarkDead()
        {
            CurrentState = EnemyState.Dead;
            _desiredVelocity = Vector2.zero;
            if (_rb != null) _rb.linearVelocity = Vector2.zero;
        }

        public void StepAI(float deltaTime)
        {
            if (CurrentState == EnemyState.Dead || _stats == null)
            {
                _desiredVelocity = Vector2.zero;
                return;
            }

            if (_cooldownTimer > 0f)
            {
                _cooldownTimer = Mathf.Max(0f, _cooldownTimer - deltaTime);
            }

            Transform target = _playerSet != null ? _playerSet.GetFirstOrNull() : null;
            if (target == null)
            {
                CurrentState = EnemyState.Idle;
                _desiredVelocity = Vector2.zero;
                return;
            }

            Vector2 toTarget = (Vector2)target.position - (Vector2)transform.position;
            float dist = toTarget.magnitude;

            if (_spriteRenderer != null && Mathf.Abs(toTarget.x) > 0.01f)
            {
                _spriteRenderer.flipX = toTarget.x < 0f;
            }

            switch (CurrentState)
            {
                case EnemyState.Idle:
                    _desiredVelocity = Vector2.zero;
                    if (dist <= _stats.DetectionRange)
                    {
                        CurrentState = EnemyState.Chase;
                    }
                    break;

                case EnemyState.Chase:
                    if (dist > _stats.DetectionRange * 1.2f)
                    {
                        CurrentState = EnemyState.Idle;
                        _desiredVelocity = Vector2.zero;
                    }
                    else if (dist <= _stats.AttackRange && _cooldownTimer <= 0f)
                    {
                        CurrentState = EnemyState.WindupAttack;
                        _windupTimer = _stats.AttackWindup;
                        _desiredVelocity = Vector2.zero;
                    }
                    else if (HoldsRange && dist <= _stats.AttackRange)
                    {
                        _desiredVelocity = Vector2.zero;
                    }
                    else
                    {
                        Vector2 dir = dist > 0.001f ? toTarget / dist : Vector2.zero;
                        _desiredVelocity = dir * _stats.MoveSpeed;
                    }
                    break;

                case EnemyState.WindupAttack:
                    _desiredVelocity = Vector2.zero;
                    _windupTimer -= deltaTime;
                    if (_windupTimer <= 0f)
                    {
                        ExecuteAttack(target, dist, toTarget);
                        _cooldownTimer = _stats.AttackCooldown;
                        CurrentState = EnemyState.Chase;
                    }
                    break;
            }
        }

        protected virtual void ExecuteAttack(Transform target, float dist, Vector2 toTarget)
        {
            if (dist > _stats.AttackRange * 1.25f) return;

            var damageable = target.GetComponentInParent<IDamageable>();
            if (damageable == null || !damageable.IsAlive) return;

            Vector2 dir = dist > 0.001f ? toTarget / dist : Vector2.down;
            damageable.TakeDamage(new DamageInfo(_stats.AttackDamage, dir * _stats.AttackKnockback, transform.position));
        }
    }
}
