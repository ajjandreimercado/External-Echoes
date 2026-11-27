using UnityEngine;

namespace EternalEchoes.Combat
{
    /// <summary>
    /// Tuning configuration for player dodge roll and invulnerability frames.
    /// Numerical defaults are [PLACEHOLDER] values pending playtesting.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Combat/Dodge Config")]
    public class DodgeConfigSO : ScriptableObject
    {
        [Header("Dodge [PLACEHOLDER]")]
        [Min(0.1f)]
        [SerializeField] private float _dodgeSpeed = 12f;

        [Min(0.05f)]
        [SerializeField] private float _dodgeDuration = 0.2f;

        [Min(0f)]
        [SerializeField] private float _iFrameDuration = 0.22f;

        [Min(0f)]
        [SerializeField] private float _cooldown = 0.65f;

        [Min(0f)]
        [SerializeField] private float _staminaCost = 20f;

        public float DodgeSpeed => _dodgeSpeed;
        public float DodgeDuration => _dodgeDuration;
        public float IFrameDuration => _iFrameDuration;
        public float Cooldown => _cooldown;
        public float StaminaCost => _staminaCost;

        public void Configure(float dodgeSpeed, float dodgeDuration, float iFrameDuration, float cooldown, float staminaCost)
        {
            _dodgeSpeed = dodgeSpeed;
            _dodgeDuration = dodgeDuration;
            _iFrameDuration = iFrameDuration;
            _cooldown = cooldown;
            _staminaCost = staminaCost;
        }
    }
}
