using UnityEngine;

namespace EternalEchoes.Combat
{
    /// <summary>
    /// Reusable configuration for melee attacks and active skills.
    /// Numerical defaults are [PLACEHOLDER] values pending playtesting.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Combat/Ability")]
    public class CombatAbilitySO : ScriptableObject
    {
        [Header("Damage & Range [PLACEHOLDER]")]
        [Min(0f)]
        [SerializeField] private float _damage = 25f;

        [Min(0.1f)]
        [SerializeField] private float _hitRadius = 0.85f;

        [Min(0f)]
        [SerializeField] private float _forwardOffset = 0.7f;

        [Header("Timing & Cost [PLACEHOLDER]")]
        [Min(0f)]
        [SerializeField] private float _cooldown = 0.35f;

        [Min(0f)]
        [SerializeField] private float _staminaCost = 0f;

        [Min(0f)]
        [SerializeField] private float _knockbackForce = 4f;

        [SerializeField] private LayerMask _targetLayers = ~0;

        public float Damage => _damage;
        public float HitRadius => _hitRadius;
        public float ForwardOffset => _forwardOffset;
        public float Cooldown => _cooldown;
        public float StaminaCost => _staminaCost;
        public float KnockbackForce => _knockbackForce;
        public LayerMask TargetLayers => _targetLayers;

        public void Configure(
            float damage,
            float hitRadius,
            float forwardOffset,
            float cooldown,
            float staminaCost,
            float knockbackForce,
            LayerMask? targetLayers = null)
        {
            _damage = damage;
            _hitRadius = hitRadius;
            _forwardOffset = forwardOffset;
            _cooldown = cooldown;
            _staminaCost = staminaCost;
            _knockbackForce = knockbackForce;
            if (targetLayers.HasValue) _targetLayers = targetLayers.Value;
        }
    }
}
