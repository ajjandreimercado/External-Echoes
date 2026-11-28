using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace EternalEchoes.Visual
{
    /// <summary>
    /// Visual only: flame-like intensity flicker for a 2D light. Steps at a low rate so it reads as pixel-art
    /// flicker rather than smooth shimmer. Never touches gameplay.
    /// </summary>
    [RequireComponent(typeof(Light2D))]
    public class LightFlicker : MonoBehaviour
    {
        [SerializeField, Range(0f, 0.5f)] private float _amplitude = 0.12f;
        [SerializeField] private float _speed = 6f;
        [SerializeField] private float _stepsPerSecond = 12f;

        private Light2D _light;
        private float _baseIntensity;
        private float _seed;

        public void Configure(float amplitude, float speed) { _amplitude = amplitude; _speed = speed; }

        /// <summary>Intensity multiplier in [1 - amplitude, 1 + amplitude] for a time and seed.</summary>
        public static float Evaluate(float time, float seed, float amplitude, float speed, float stepsPerSecond)
        {
            float stepped = stepsPerSecond > 0f ? Mathf.Floor(time * stepsPerSecond) / stepsPerSecond : time;
            float n = Mathf.PerlinNoise(seed, stepped * speed) * 2f - 1f;
            return 1f + amplitude * Mathf.Clamp(n, -1f, 1f);
        }

        private void Awake()
        {
            _light = GetComponent<Light2D>();
            _baseIntensity = _light.intensity;
            _seed = (transform.position.x * 13.37f + transform.position.y * 7.91f) % 100f;
        }

        private void Update()
        {
            _light.intensity = _baseIntensity * Evaluate(Time.time, _seed, _amplitude, _speed, _stepsPerSecond);
        }
    }
}
