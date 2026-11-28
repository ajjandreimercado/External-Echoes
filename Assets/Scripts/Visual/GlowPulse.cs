using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace EternalEchoes.Visual
{
    /// <summary>
    /// Visual only: slow breathing pulse for magical glow (crystal lights, magic-circle glow tiles, ambient drift).
    /// Drives whichever targets are assigned: a 2D light's intensity and/or a sprite or tilemap's alpha.
    /// </summary>
    public class GlowPulse : MonoBehaviour
    {
        [SerializeField] private Light2D _light;
        [SerializeField] private SpriteRenderer _sprite;
        [SerializeField] private Tilemap _tilemap;
        [SerializeField] private float _period = 3f;
        [SerializeField, Range(0f, 1f)] private float _min = 0.7f;
        [SerializeField, Range(0f, 2f)] private float _max = 1f;

        private float _baseIntensity = 1f;
        private float _phase;

        public void Configure(Light2D light, SpriteRenderer sprite, Tilemap tilemap, float period, float min, float max)
        {
            _light = light; _sprite = sprite; _tilemap = tilemap; _period = period; _min = min; _max = max;
        }

        /// <summary>Smooth value between min and max with the given period (seconds).</summary>
        public static float Evaluate(float time, float period, float min, float max, float phase = 0f)
        {
            if (period <= 0f) return max;
            float s = 0.5f - 0.5f * Mathf.Cos((time / period + phase) * Mathf.PI * 2f);
            return Mathf.Lerp(min, max, s);
        }

        private void Awake()
        {
            if (_light != null) _baseIntensity = _light.intensity;
            _phase = Mathf.Repeat(transform.position.x * 0.137f + transform.position.y * 0.071f, 1f);
        }

        private void Update()
        {
            float v = Evaluate(Time.time, _period, _min, _max, _phase);
            if (_light != null) _light.intensity = _baseIntensity * v;
            if (_sprite != null) { var c = _sprite.color; c.a = Mathf.Clamp01(v); _sprite.color = c; }
            if (_tilemap != null) { var c = _tilemap.color; c.a = Mathf.Clamp01(v); _tilemap.color = c; }
        }
    }
}
