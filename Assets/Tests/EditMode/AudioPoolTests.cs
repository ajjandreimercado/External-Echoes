using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Audio;

namespace EternalEchoes.Tests.EditMode
{
    public class AudioPoolTests
    {
        [Test]
        public void AudioPoolPlayer_PrewarmsAndReusesPooledSourcesWithoutExtraAllocations()
        {
            var clip = AudioClip.Create("TestTone", 4410, 1, 44100, false);
            var cue = ScriptableObject.CreateInstance<SoundCueSO>();
            cue.Configure(clip, volume: 0.7f, minPitch: 0.95f, maxPitch: 1.05f, loop: false);

            var go = new GameObject("AudioPoolTest");
            var pool = go.AddComponent<AudioPoolPlayer>();
            pool.Prewarm(4);

            Assert.AreEqual(4, pool.SfxPoolCount);
            Assert.NotNull(pool.MusicSource);

            // Play 6 times against a pool of 4 -> no extra AudioSources allocated
            for (int i = 0; i < 6; i++)
            {
                AudioSource used = pool.PlaySfx(cue);
                Assert.NotNull(used);
                Assert.AreEqual(0.7f, used.volume, 0.001f);
            }

            Assert.AreEqual(4, pool.SfxPoolCount);

            pool.PlayMusic(cue);
            Assert.AreSame(clip, pool.MusicSource.clip);
            Assert.IsTrue(pool.MusicSource.loop);
            pool.StopMusic();

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(cue);
            Object.DestroyImmediate(clip);
        }

        [Test]
        public void AudioPoolPlayerPrefab_Exists()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Audio/AudioPoolPlayer.prefab");
            Assert.NotNull(prefab);
            Assert.NotNull(prefab.GetComponent<AudioPoolPlayer>());
        }
    }
}
