using UnityEngine;
using EternalEchoes.Core;

namespace EternalEchoes.Combat
{
    /// <summary>
    /// Manages stamina/energy consumption and delayed regeneration.
    /// </summary>
    public class StaminaComponent : MonoBehaviour
    {
        [Header("Stamina [PLACEHOLDER]")]
        [Min(1f)]
        [SerializeField] private float _maxStamina = 100f;

        [Min(0f)]
        [SerializeField] private float _regenPerSecond = 20f;

        [Min(0f)]
        [SerializeField] private float _regenDelay = 0.6f;

        [Header("Optional ScriptableObject Channels")]
        [SerializeField] private FloatVariable _currentStaminaVar;
        [SerializeField] private FloatVariable _maxStaminaVar;

        private float _currentStamina;
        private float _regenCooldownTimer;

        public float CurrentStamina => _currentStamina;
        public float MaxStamina => _maxStamina;

        private void Awake()
        {
            ResetStamina();
        }

        private void Update()
        {
            StepRegen(Time.deltaTime);
        }

        public void Configure(FloatVariable currentStaminaVar, FloatVariable maxStaminaVar)
        {
            _currentStaminaVar = currentStaminaVar;
            _maxStaminaVar = maxStaminaVar;
            SyncVariables();
        }

        public void ResetStamina()
        {
            _currentStamina = _maxStamina;
            _regenCooldownTimer = 0f;
            SyncVariables();
        }

        public bool HasStamina(float amount) => _currentStamina >= amount;

        public bool TryConsume(float amount)
        {
            if (amount <= 0f) return true;
            if (_currentStamina < amount) return false;

            _currentStamina = Mathf.Max(0f, _currentStamina - amount);
            _regenCooldownTimer = _regenDelay;
            SyncVariables();
            return true;
        }

        public void StepRegen(float deltaTime)
        {
            if (_currentStamina >= _maxStamina) return;

            if (_regenCooldownTimer > 0f)
            {
                _regenCooldownTimer = Mathf.Max(0f, _regenCooldownTimer - deltaTime);
                return;
            }

            _currentStamina = Mathf.Min(_maxStamina, _currentStamina + _regenPerSecond * deltaTime);
            SyncVariables();
        }

        private void SyncVariables()
        {
            if (_maxStaminaVar != null) _maxStaminaVar.SetValue(_maxStamina);
            if (_currentStaminaVar != null) _currentStaminaVar.SetValue(_currentStamina);
        }
    }
}
