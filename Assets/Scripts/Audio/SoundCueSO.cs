using UnityEngine;

namespace EternalEchoes.Audio
{
    /// <summary>
    /// ScriptableObject configuration for an SFX or music cue.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Audio/Sound Cue")]
    public class SoundCueSO : ScriptableObject
    {
        [SerializeField] private AudioClip _clip;
        [Range(0f, 1f)]
        [SerializeField] private float _volume = 0.8f;
        [Range(0.5f, 1.5f)]
        [SerializeField] private float _minPitch = 0.95f;
        [Range(0.5f, 1.5f)]
        [SerializeField] private float _maxPitch = 1.05f;
        [SerializeField] private bool _loop;

        public AudioClip Clip => _clip;
        public float Volume => _volume;
        public float MinPitch => _minPitch;
        public float MaxPitch => _maxPitch;
        public bool Loop => _loop;

        public float PickPitch() => Mathf.Approximately(_minPitch, _maxPitch)
            ? _minPitch
            : Random.Range(_minPitch, _maxPitch);

        public void Configure(AudioClip clip, float volume = 0.8f, float minPitch = 0.95f, float maxPitch = 1.05f, bool loop = false)
        {
            _clip = clip;
            _volume = Mathf.Clamp01(volume);
            _minPitch = minPitch;
            _maxPitch = maxPitch;
            _loop = loop;
        }
    }
}
