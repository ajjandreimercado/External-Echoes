using UnityEngine;

namespace EternalEchoes.Combat
{
    /// <summary>
    /// Briefly tints the SpriteRenderer when damaged.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class DamageFlashFeedback : MonoBehaviour
    {
        [Header("Feedback [PLACEHOLDER]")]
        [SerializeField] private Color _flashColor = new Color(1f, 0.35f, 0.4f, 1f);
        [Min(0.01f)]
        [SerializeField] private float _flashDuration = 0.1f;

        private SpriteRenderer _spriteRenderer;
        private HealthComponent _health;
        private Color _originalColor = Color.white;
        private float _flashTimer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _health = GetComponent<HealthComponent>();
            if (_spriteRenderer != null) _originalColor = _spriteRenderer.color;
        }

        private void OnEnable()
        {
            if (_health != null) _health.OnDamaged += HandleDamaged;
        }

        private void OnDisable()
        {
            if (_health != null) _health.OnDamaged -= HandleDamaged;
            if (_spriteRenderer != null) _spriteRenderer.color = _originalColor;
        }

        private void Update()
        {
            if (_flashTimer <= 0f) return;

            _flashTimer -= Time.deltaTime;
            if (_flashTimer <= 0f && _spriteRenderer != null)
            {
                _spriteRenderer.color = _originalColor;
            }
        }

        private void HandleDamaged(DamageInfo _) => TriggerFlash();

        public void TriggerFlash()
        {
            if (_spriteRenderer == null) return;
            _spriteRenderer.color = _flashColor;
            _flashTimer = _flashDuration;
        }
    }
}
