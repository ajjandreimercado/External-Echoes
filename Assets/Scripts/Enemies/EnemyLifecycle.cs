using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;

namespace EternalEchoes.Enemies
{
    /// <summary>
    /// Initializes enemy vitals from EnemyStatsSO and manages death/pooling reset.
    /// </summary>
    [RequireComponent(typeof(HealthComponent), typeof(EnemyAI))]
    public class EnemyLifecycle : MonoBehaviour
    {
        [SerializeField] private EnemyStatsSO _stats;
        [SerializeField] private GameEvent _onEnemyDiedEvent;
        [Min(0f)]
        [SerializeField] private float _deathDeactivateDelay = 0.5f;

        private HealthComponent _health;
        private EnemyAI _ai;
        private KnockbackReceiver _knockback;
        private Collider2D _collider;
        private float _deactivateTimer;
        private bool _pendingDeactivate;

        private void Awake()
        {
            CacheComponents();
        }

        private void Update()
        {
            StepDeathDeactivation(Time.deltaTime);
        }

        private void OnEnable()
        {
            CacheComponents();
            if (_health != null) _health.OnDied += HandleDied;
            ResetEnemy();
        }

        private void OnDisable()
        {
            if (_health != null) _health.OnDied -= HandleDied;
            _pendingDeactivate = false;
            _deactivateTimer = 0f;
        }

        public void Configure(EnemyStatsSO stats, GameEvent onEnemyDiedEvent)
        {
            _stats = stats;
            _onEnemyDiedEvent = onEnemyDiedEvent;
        }

        public void ResetEnemy()
        {
            CacheComponents();
            if (_stats != null)
            {
                _health.SetMaxHealth(_stats.MaxHealth, reset: true);
                if (_knockback != null) _knockback.SetResistance(_stats.KnockbackResistance);
            }
            else
            {
                _health.ResetHealth();
            }

            _pendingDeactivate = false;
            _deactivateTimer = 0f;
            _ai.ResetState();
            if (_collider != null) _collider.enabled = true;
        }

        public void HandleDied()
        {
            CacheComponents();
            _ai.MarkDead();
            if (_collider != null) _collider.enabled = false;
            if (_onEnemyDiedEvent != null) _onEnemyDiedEvent.Raise();

            // Delay deactivation in PlayMode so the enemy Death clip can play before returning to the pool.
            if (Application.isPlaying && _deathDeactivateDelay > 0f)
            {
                _pendingDeactivate = true;
                _deactivateTimer = _deathDeactivateDelay;
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        public void StepDeathDeactivation(float deltaTime)
        {
            if (!_pendingDeactivate) return;
            _deactivateTimer -= deltaTime;
            if (_deactivateTimer <= 0f)
            {
                _pendingDeactivate = false;
                gameObject.SetActive(false);
            }
        }

        private void CacheComponents()
        {
            if (_health == null) _health = GetComponent<HealthComponent>();
            if (_ai == null) _ai = GetComponent<EnemyAI>();
            if (_knockback == null) _knockback = GetComponent<KnockbackReceiver>();
            if (_collider == null) _collider = GetComponent<Collider2D>();
        }
    }
}
