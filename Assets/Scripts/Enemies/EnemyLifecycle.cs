using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;

namespace EternalEchoes.Enemies
{
    /// <summary>
    /// Initializes enemy vitals from EnemyStatsSO and manages death/pooling reset.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyLifecycle : MonoBehaviour
    {
        [SerializeField] private EnemyStatsSO _stats;
        [SerializeField] private GameEvent _onEnemyDiedEvent;

        private HealthComponent _health;
        private EnemyAI _ai;
        private KnockbackReceiver _knockback;
        private Collider2D _collider;

        private void Awake()
        {
            CacheComponents();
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

            if (_ai != null) _ai.ResetState();
            if (_collider != null) _collider.enabled = true;
        }

        public void HandleDied()
        {
            CacheComponents();
            if (_ai != null) _ai.MarkDead();
            if (_collider != null) _collider.enabled = false;
            if (_onEnemyDiedEvent != null) _onEnemyDiedEvent.Raise();
            gameObject.SetActive(false);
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
