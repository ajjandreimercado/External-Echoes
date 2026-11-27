using System;
using UnityEngine;
using EternalEchoes.Core;

namespace EternalEchoes.Combat
{
    /// <summary>
    /// Manages entity health, invulnerability, and death notifications.
    /// </summary>
    public class HealthComponent : MonoBehaviour, IDamageable
    {
        [Header("Health [PLACEHOLDER]")]
        [Min(1f)]
        [SerializeField] private float _maxHealth = 100f;

        [Header("Optional ScriptableObject Channels")]
        [SerializeField] private FloatVariable _currentHealthVar;
        [SerializeField] private FloatVariable _maxHealthVar;
        [SerializeField] private GameEvent _onDamagedEvent;
        [SerializeField] private GameEvent _onDiedEvent;

        private float _currentHealth;
        private bool _isDead;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;
        public bool IsAlive => !_isDead && _currentHealth > 0f;
        public bool IsInvulnerable { get; set; }

        public event Action<DamageInfo> OnDamaged;
        public event Action OnDied;

        private void Awake()
        {
            ResetHealth();
        }

        public void Configure(
            FloatVariable currentHealthVar,
            FloatVariable maxHealthVar,
            GameEvent onDamagedEvent,
            GameEvent onDiedEvent)
        {
            _currentHealthVar = currentHealthVar;
            _maxHealthVar = maxHealthVar;
            _onDamagedEvent = onDamagedEvent;
            _onDiedEvent = onDiedEvent;
            SyncVariables();
        }

        public void SetMaxHealth(float maxHealth, bool reset = true)
        {
            _maxHealth = Mathf.Max(1f, maxHealth);
            if (reset) ResetHealth();
            else SyncVariables();
        }

        public void ResetHealth()
        {
            _currentHealth = _maxHealth;
            _isDead = false;
            IsInvulnerable = false;
            SyncVariables();
        }

        public void TakeDamage(DamageInfo info)
        {
            if (_isDead || IsInvulnerable || info.Amount <= 0f) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - info.Amount);
            SyncVariables();

            OnDamaged?.Invoke(info);
            if (_onDamagedEvent != null) _onDamagedEvent.Raise();

            if (_currentHealth <= 0f)
            {
                _isDead = true;
                OnDied?.Invoke();
                if (_onDiedEvent != null) _onDiedEvent.Raise();
            }
        }

        public void Heal(float amount)
        {
            if (_isDead || amount <= 0f) return;
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            SyncVariables();
        }

        private void SyncVariables()
        {
            if (_maxHealthVar != null) _maxHealthVar.SetValue(_maxHealth);
            if (_currentHealthVar != null) _currentHealthVar.SetValue(_currentHealth);
        }
    }
}
