using UnityEngine;

namespace EternalEchoes.Combat
{
    public struct DamageInfo
    {
        public float Amount;
        public Vector2 Knockback;
        public Vector2 SourcePosition;

        public DamageInfo(float amount, Vector2 knockback = default, Vector2 sourcePosition = default)
        {
            Amount = amount;
            Knockback = knockback;
            SourcePosition = sourcePosition;
        }
    }

    /// <summary>
    /// Shared damage contract implemented by Player and Enemies.
    /// </summary>
    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(DamageInfo info);
    }
}
