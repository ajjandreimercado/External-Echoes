using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Audio
{
    /// <summary>
    /// Pre-allocated AudioSource pool for mobile-friendly SFX and music playback.
    /// </summary>
    public class AudioPoolPlayer : MonoBehaviour
    {
        [Min(1)]
        [SerializeField] private int _defaultPoolSize = 8;

        private readonly List<AudioSource> _sfxPool = new List<AudioSource>();
        private AudioSource _musicSource;
        private int _roundRobinIndex;

        public int SfxPoolCount => _sfxPool.Count;
        public AudioSource MusicSource => _musicSource;

        private void Awake()
        {
            Prewarm(_defaultPoolSize);
        }

        public void Prewarm(int count)
        {
            if (_musicSource == null)
            {
                _musicSource = gameObject.AddComponent<AudioSource>();
                _musicSource.playOnAwake = false;
                _musicSource.loop = true;
            }

            for (int i = _sfxPool.Count; i < count; i++)
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                _sfxPool.Add(src);
            }
        }

        public AudioSource PlaySfx(SoundCueSO cue)
        {
            if (cue == null || cue.Clip == null) return null;
            if (_sfxPool.Count == 0) Prewarm(_defaultPoolSize);

            AudioSource source = AcquireSfxSource();
            source.clip = cue.Clip;
            source.volume = cue.Volume;
            source.pitch = cue.PickPitch();
            source.loop = false;
            source.Play();
            return source;
        }

        public void PlayMusic(SoundCueSO cue)
        {
            if (_musicSource == null) Prewarm(_defaultPoolSize);
            if (cue == null || cue.Clip == null) return;

            _musicSource.clip = cue.Clip;
            _musicSource.volume = cue.Volume;
            _musicSource.pitch = 1f;
            _musicSource.loop = true;
            _musicSource.Play();
        }

        public void StopMusic()
        {
            if (_musicSource != null) _musicSource.Stop();
        }

        private AudioSource AcquireSfxSource()
        {
            for (int i = 0; i < _sfxPool.Count; i++)
            {
                if (!_sfxPool[i].isPlaying) return _sfxPool[i];
            }

            AudioSource fallback = _sfxPool[_roundRobinIndex % _sfxPool.Count];
            _roundRobinIndex = (_roundRobinIndex + 1) % _sfxPool.Count;
            return fallback;
        }
    }
}
