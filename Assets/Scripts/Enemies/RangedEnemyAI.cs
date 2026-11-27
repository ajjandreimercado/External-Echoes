using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;

namespace EternalEchoes.Enemies
{
    public enum RangedEnemyState
    {
        Idle,
        Engage,
        WindupShot,
        Dead
    }

    /// <summary>
    /// Ranged enemy AI that maintains distance and fires EnemyProjectile toward target.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class RangedEnemyAI : MonoBehaviour
    {
        [SerializeField] private EnemyStatsSO _stats;
        [SerializeField] private TransformRuntimeSet _playerSet;
        [SerializeField] private EnemyProjectile _projectilePrefab;
        [SerializeField] private float _projectileSpeed = 7f;
        [SerializeField] private float _projectileLifetime = 2.5f;

        private Rigidbody2D _rb;
        private KnockbackReceiver _knockback;
        private HealthComponent _health;
        private float _cooldownTimer;
        private float _windupTimer;
        private Vector2 _desiredVelocity;

        public RangedEnemyState CurrentState { get; private set; } = RangedEnemyState.Idle;
        public EnemyProjectile LastFiredProjectile { get; private set; }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _knockback = GetComponent<KnockbackReceiver>();
            _health = GetComponent<HealthComponent>();
        }

        private void OnEnable()
        {
            CurrentState = RangedEnemyState.Idle;
            if (_health != null) _health.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            if (_health != null) _health.OnDied -= HandleDied;
        }

        private void Update() => StepAI(Time.deltaTime);

        private void FixedUpdate()
        {
            if (_rb == null) return;
            if (_knockback != null && _knockback.IsKnockedBack) return;
            _rb.linearVelocity = _desiredVelocity;
        }

        public void Configure(EnemyStatsSO stats, TransformRuntimeSet playerSet, EnemyProjectile projectilePrefab)
        {
            _stats = stats;
            _playerSet = playerSet;
            _projectilePrefab = projectilePrefab;
        }

        public void StepAI(float deltaTime)
        {
            if (CurrentState == RangedEnemyState.Dead || _stats == null)
            {
                _desiredVelocity = Vector2.zero;
                return;
            }

            if (_cooldownTimer > 0f) _cooldownTimer = Mathf.Max(0f, _cooldownTimer - deltaTime);

            Transform target = _playerSet != null ? _playerSet.GetFirstOrNull() : null;
            if (target == null)
            {
                CurrentState = RangedEnemyState.Idle;
                _desiredVelocity = Vector2.zero;
                return;
            }

            Vector2 toTarget = (Vector2)target.position - (Vector2)transform.position;
            float dist = toTarget.magnitude;

            switch (CurrentState)
            {
                case RangedEnemyState.Idle:
                    _desiredVelocity = Vector2.zero;
                    if (dist <= _stats.DetectionRange) CurrentState = RangedEnemyState.Engage;
                    break;

                case RangedEnemyState.Engage:
                    if (dist > _stats.DetectionRange * 1.2f)
                    {
                        CurrentState = RangedEnemyState.Idle;
                        _desiredVelocity = Vector2.zero;
                    }
                    else if (dist <= _stats.AttackRange && _cooldownTimer <= 0f)
                    {
                        CurrentState = RangedEnemyState.WindupShot;
                        _windupTimer = _stats.AttackWindup;
                        _desiredVelocity = Vector2.zero;
                    }
                    else
                    {
                        Vector2 dir = dist > 0.001f ? toTarget / dist : Vector2.zero;
                        _desiredVelocity = dist > _stats.AttackRange * 0.85f ? dir * _stats.MoveSpeed : Vector2.zero;
                    }
                    break;

                case RangedEnemyState.WindupShot:
                    _desiredVelocity = Vector2.zero;
                    _windupTimer -= deltaTime;
                    if (_windupTimer <= 0f)
                    {
                        FireShot(toTarget);
                        _cooldownTimer = _stats.AttackCooldown;
                        CurrentState = RangedEnemyState.Engage;
                    }
                    break;
            }
        }

        private void FireShot(Vector2 toTarget)
        {
            if (_projectilePrefab == null || _stats == null) return;
            var proj = Instantiate(_projectilePrefab);
            proj.Launch(transform.position, toTarget, _projectileSpeed, _stats.AttackDamage, _projectileLifetime, gameObject);
            LastFiredProjectile = proj;
        }

        private void HandleDied()
        {
            CurrentState = RangedEnemyState.Dead;
            _desiredVelocity = Vector2.zero;
        }
    }
}
