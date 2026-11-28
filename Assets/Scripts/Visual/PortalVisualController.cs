using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace EternalEchoes.Visual
{
    /// <summary>
    /// Visual only: wakes the portal when the player comes near (Activate -> Active) and lets it fall dormant
    /// when they leave (Deactivate -> Dormant). It reads distance itself and does not touch the portal's
    /// trigger collider or any interaction logic.
    /// </summary>
    public class PortalVisualController : MonoBehaviour
    {
        public const string ActiveParam = "Active";

        [SerializeField] private Animator _animator;
        [SerializeField] private Light2D _light;
        [SerializeField] private SpriteRenderer _floorGlow;
        [SerializeField] private ParticleSystem _particles;
        [SerializeField] private Transform _target;
        [SerializeField] private float _activateRadius = 3f;
        [SerializeField] private float _deactivateRadius = 3.75f;   // hysteresis so it does not flicker at the edge
        [SerializeField] private float _dormantLight = 0.45f;
        [SerializeField] private float _activeLight = 1.6f;
        [SerializeField] private float _dormantGlow = 0.25f;
        [SerializeField] private float _activeGlow = 0.85f;
        [SerializeField] private float _dormantParticles = 1f;
        [SerializeField] private float _activeParticles = 8f;
        [SerializeField] private float _blendSeconds = 0.45f;

        private bool _active;
        private float _blend;   // 0 dormant .. 1 active

        public bool IsActive => _active;

        public void Configure(Animator animator, Light2D light, SpriteRenderer floorGlow, ParticleSystem particles)
        {
            _animator = animator; _light = light; _floorGlow = floorGlow; _particles = particles;
        }

        /// <summary>Hysteresis rule: turn on inside activateRadius, turn off only beyond deactivateRadius.</summary>
        public static bool NextActive(bool current, float distance, float activateRadius, float deactivateRadius)
        {
            if (!current && distance <= activateRadius) return true;
            if (current && distance > deactivateRadius) return false;
            return current;
        }

        private void Start()
        {
            if (_target == null)
            {
                var player = GameObject.Find("Player");
                if (player != null) _target = player.transform;
            }
            Apply(0f);
        }

        private void Update()
        {
            if (_target != null)
            {
                bool next = NextActive(_active, Vector2.Distance(_target.position, transform.position), _activateRadius, _deactivateRadius);
                if (next != _active)
                {
                    _active = next;
                    if (_animator != null) _animator.SetBool(ActiveParam, _active);
                }
            }
            float step = _blendSeconds > 0f ? Time.deltaTime / _blendSeconds : 1f;
            _blend = Mathf.MoveTowards(_blend, _active ? 1f : 0f, step);
            Apply(_blend);
        }

        private void Apply(float t)
        {
            if (_light != null) _light.intensity = Mathf.Lerp(_dormantLight, _activeLight, t);
            if (_floorGlow != null) { var c = _floorGlow.color; c.a = Mathf.Lerp(_dormantGlow, _activeGlow, t); _floorGlow.color = c; }
            if (_particles != null) { var e = _particles.emission; e.rateOverTime = Mathf.Lerp(_dormantParticles, _activeParticles, t); }
        }
    }
}
