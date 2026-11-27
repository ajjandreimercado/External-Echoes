using UnityEngine;
using EternalEchoes.Core;
using EternalEchoes.Movement;

namespace EternalEchoes.Combat
{
    /// <summary>
    /// Handles directional dodge dash with stamina cost, cooldown, and temporary i-frames.
    /// </summary>
    public class PlayerDodge : MonoBehaviour
    {
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private DodgeConfigSO _config;

        private PlayerMovement _movement;
        private PlayerAnimator _animator;
        private HealthComponent _health;
        private StaminaComponent _stamina;

        private float _dashTimer;
        private float _iFrameTimer;
        private float _cooldownTimer;

        public bool IsDodging => _dashTimer > 0f;

        private void Awake()
        {
            CacheComponents();
        }

        private void OnEnable()
        {
            if (_inputReader != null) _inputReader.DodgeEvent += HandleDodgeInput;
        }

        private void OnDisable()
        {
            if (_inputReader != null) _inputReader.DodgeEvent -= HandleDodgeInput;
            _dashTimer = 0f;
            _iFrameTimer = 0f;
            if (_movement != null) _movement.SetVelocityOverride(null);
            if (_health != null) _health.IsInvulnerable = false;
        }

        private void Update()
        {
            StepTimers(Time.deltaTime);
        }

        public void Configure(InputReader inputReader, DodgeConfigSO config)
        {
            if (isActiveAndEnabled && _inputReader != null) _inputReader.DodgeEvent -= HandleDodgeInput;
            _inputReader = inputReader;
            _config = config;
            if (isActiveAndEnabled && _inputReader != null) _inputReader.DodgeEvent += HandleDodgeInput;
        }

        private void HandleDodgeInput() => TryDodge();

        public bool TryDodge()
        {
            CacheComponents();

            if (_config == null || IsDodging || _cooldownTimer > 0f) return false;
            if (_health != null && !_health.IsAlive) return false;
            if (_config.StaminaCost > 0f && (_stamina == null || !_stamina.TryConsume(_config.StaminaCost)))
            {
                return false;
            }

            Vector2 dir = Vector2.down;
            if (_movement != null)
            {
                dir = _movement.MoveInput.sqrMagnitude > 0.0001f
                    ? _movement.MoveInput.normalized
                    : _movement.FacingDirection;
                _movement.SetVelocityOverride(dir * _config.DodgeSpeed);
            }

            _dashTimer = _config.DodgeDuration;
            _iFrameTimer = _config.IFrameDuration;
            _cooldownTimer = _config.Cooldown;

            if (_health != null && _iFrameTimer > 0f) _health.IsInvulnerable = true;
            if (_animator != null) _animator.TriggerDodge();
            return true;
        }

        public void StepTimers(float deltaTime)
        {
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer = Mathf.Max(0f, _cooldownTimer - deltaTime);
            }

            if (_dashTimer > 0f)
            {
                _dashTimer = Mathf.Max(0f, _dashTimer - deltaTime);
                if (_dashTimer <= 0f && _movement != null)
                {
                    _movement.SetVelocityOverride(null);
                }
            }

            if (_iFrameTimer > 0f)
            {
                _iFrameTimer = Mathf.Max(0f, _iFrameTimer - deltaTime);
                if (_iFrameTimer <= 0f && _health != null)
                {
                    _health.IsInvulnerable = false;
                }
            }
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
