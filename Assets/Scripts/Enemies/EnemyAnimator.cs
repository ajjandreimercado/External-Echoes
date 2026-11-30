using UnityEngine;
using EternalEchoes.Combat;

namespace EternalEchoes.Enemies
{
    /// <summary>
    /// Plays the Aseprite tag that matches EnemyAI's state, plus Hurt/Damage on non-lethal hit.
    /// Presentation only; facing is EnemyAI's flipX.
    /// </summary>
    [RequireComponent(typeof(Animator), typeof(EnemyAI))]
    public class EnemyAnimator : MonoBehaviour
    {
        private const float HurtDisplayDuration = 0.22f;

        private Animator _animator;
        private EnemyAI _ai;
        private HealthComponent _health;
        private EnemyState _shown = (EnemyState)(-1);
        private float _hurtTimer;
        private string _hurtStateName;

        public static string ClipFor(EnemyState state) => state switch
        {
            EnemyState.Chase => "Move",
            EnemyState.WindupAttack => "Attack",
            EnemyState.Dead => "Death",
            _ => "Idle"
        };

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _ai = GetComponent<EnemyAI>();
            _health = GetComponent<HealthComponent>();
            ResolveHurtState();
        }

        private void OnEnable()
        {
            _shown = (EnemyState)(-1); // pooled enemies restart their idle
            _hurtTimer = 0f;
            if (_health == null) _health = GetComponent<HealthComponent>();
            if (_health != null) _health.OnDamaged += HandleDamaged;
        }

        private void OnDisable()
        {
            if (_health != null) _health.OnDamaged -= HandleDamaged;
        }

        private void Update()
        {
            if (_hurtTimer > 0f && _ai.CurrentState != EnemyState.Dead)
            {
                _hurtTimer -= Time.deltaTime;
                if (_hurtTimer > 0f) return;
                _shown = (EnemyState)(-1); // force resume of current AI state clip
            }

            if (_ai.CurrentState == _shown) return;
            _shown = _ai.CurrentState;
            _animator.Play(ClipFor(_shown), 0, 0f);
        }

        private void HandleDamaged(DamageInfo _)
        {
            if (_ai == null || _ai.CurrentState == EnemyState.Dead || _animator == null) return;
            if (_hurtStateName == null) ResolveHurtState();
            if (string.IsNullOrEmpty(_hurtStateName)) return;

            _hurtTimer = HurtDisplayDuration;
            _animator.Play(_hurtStateName, 0, 0f);
        }

        private void ResolveHurtState()
        {
            if (_animator == null || _animator.runtimeAnimatorController == null) return;
            if (_animator.HasState(0, Animator.StringToHash("Hurt"))) _hurtStateName = "Hurt";
            else if (_animator.HasState(0, Animator.StringToHash("Damage"))) _hurtStateName = "Damage";
            else _hurtStateName = string.Empty;
        }
    }
}
