using UnityEngine;

namespace EternalEchoes.Enemies
{
    /// <summary>
    /// Archetype configuration for an enemy type.
    /// Numerical defaults are [PLACEHOLDER] values pending playtesting.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Enemies/Enemy Stats")]
    public class EnemyStatsSO : ScriptableObject
    {
        [Header("Vitals [PLACEHOLDER]")]
        [Min(1f)]
        [SerializeField] private float _maxHealth = 60f;

        [Range(0f, 1f)]
        [SerializeField] private float _knockbackResistance = 0f;

        [Header("Movement & Detection [PLACEHOLDER]")]
        [Min(0.1f)]
        [SerializeField] private float _moveSpeed = 3.2f;

        [Min(0.5f)]
        [SerializeField] private float _detectionRange = 7f;

        [Header("Attack [PLACEHOLDER]")]
        [Min(0.2f)]
        [SerializeField] private float _attackRange = 1.1f;

        [Min(1f)]
        [SerializeField] private float _attackDamage = 15f;

        [Min(0.1f)]
        [SerializeField] private float _attackCooldown = 1.2f;

        [Min(0f)]
        [SerializeField] private float _attackWindup = 0.25f;

        [Min(0f)]
        [SerializeField] private float _attackKnockback = 4f;

        public float MaxHealth => _maxHealth;
        public float KnockbackResistance => _knockbackResistance;
        public float MoveSpeed => _moveSpeed;
        public float DetectionRange => _detectionRange;
        public float AttackRange => _attackRange;
        public float AttackDamage => _attackDamage;
        public float AttackCooldown => _attackCooldown;
        public float AttackWindup => _attackWindup;
        public float AttackKnockback => _attackKnockback;

        public void Configure(
            float maxHealth,
            float knockbackResistance,
            float moveSpeed,
            float detectionRange,
            float attackRange,
            float attackDamage,
            float attackCooldown,
            float attackWindup,
            float attackKnockback)
        {
            _maxHealth = maxHealth;
            _knockbackResistance = knockbackResistance;
            _moveSpeed = moveSpeed;
            _detectionRange = detectionRange;
            _attackRange = attackRange;
            _attackDamage = attackDamage;
            _attackCooldown = attackCooldown;
            _attackWindup = attackWindup;
            _attackKnockback = attackKnockback;
        }
    }
}
