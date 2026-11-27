using UnityEngine;

namespace EternalEchoes.Combat
{
    /// <summary>
    /// Applies and decays knockback velocity on Rigidbody2D when HealthComponent takes damage.
    /// </summary>
    [DefaultExecutionOrder(50)]
    [RequireComponent(typeof(Rigidbody2D), typeof(HealthComponent))]
    public class KnockbackReceiver : MonoBehaviour
    {
        [Range(0f, 1f)]
        [SerializeField] private float _knockbackResistance = 0f;

        [Min(1f)]
        [SerializeField] private float _decayRate = 18f;

        private Rigidbody2D _rb;
        private HealthComponent _health;
        private Vector2 _knockbackVelocity;

        public Vector2 KnockbackVelocity => _knockbackVelocity;
        public bool IsKnockedBack => _knockbackVelocity.sqrMagnitude > 0.01f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _health = GetComponent<HealthComponent>();
        }

        private void OnEnable()
        {
            if (_health == null) _health = GetComponent<HealthComponent>();
            if (_health != null) _health.OnDamaged += HandleDamaged;
        }

        private void OnDisable()
        {
            if (_health != null) _health.OnDamaged -= HandleDamaged;
            _knockbackVelocity = Vector2.zero;
        }

        private void FixedUpdate()
        {
            StepKnockback(Time.fixedDeltaTime);
        }

        public void SetResistance(float resistance) => _knockbackResistance = Mathf.Clamp01(resistance);

        public void HandleDamaged(DamageInfo info)
        {
            if (info.Knockback.sqrMagnitude <= 0.0001f) return;
            _knockbackVelocity = info.Knockback * (1f - _knockbackResistance);
        }

        public void StepKnockback(float deltaTime)
        {
            if (!IsKnockedBack)
            {
                _knockbackVelocity = Vector2.zero;
                return;
            }

            if (_rb != null) _rb.linearVelocity = _knockbackVelocity;
            _knockbackVelocity = Vector2.MoveTowards(_knockbackVelocity, Vector2.zero, _decayRate * deltaTime);
        }
    }
}
