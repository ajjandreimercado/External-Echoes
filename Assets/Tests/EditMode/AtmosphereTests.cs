using System.Linq;
using EternalEchoes.Visual;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace EternalEchoes.Tests.EditMode
{
    // Sequence 4: atmosphere, lighting and the ancient portal (visual only).
    public class AtmosphereTests
    {
        private const int ParticleBudget = 100;   // all systems in GameScene combined (docs/art/sequence4)

        [Test]
        public void LightFlicker_StaysWithinAmplitude()
        {
            for (float t = 0f; t < 20f; t += 0.037f)
            {
                float v = LightFlicker.Evaluate(t, 3.3f, 0.14f, 6f, 12f);
                Assert.That(v, Is.InRange(1f - 0.14f, 1f + 0.14f));
            }
        }

        [Test]
        public void GlowPulse_StaysBetweenMinAndMax_AndHitsBoth()
        {
            float lo = float.MaxValue, hi = float.MinValue;
            for (float t = 0f; t < 6f; t += 0.01f)
            {
                float v = GlowPulse.Evaluate(t, 3f, 0.55f, 1f);
                lo = Mathf.Min(lo, v); hi = Mathf.Max(hi, v);
            }
            Assert.That(lo, Is.EqualTo(0.55f).Within(0.01f));
            Assert.That(hi, Is.EqualTo(1f).Within(0.01f));
        }

        [Test]
        public void PortalActivation_UsesHysteresis()
        {
            Assert.IsTrue(PortalVisualController.NextActive(false, 2.9f, 3f, 3.75f), "wakes inside the activate radius");
            Assert.IsFalse(PortalVisualController.NextActive(false, 3.5f, 3f, 3.75f), "stays dormant in the gap");
            Assert.IsTrue(PortalVisualController.NextActive(true, 3.5f, 3f, 3.75f), "stays active in the gap (no flicker)");
            Assert.IsFalse(PortalVisualController.NextActive(true, 3.8f, 3f, 3.75f), "sleeps beyond the deactivate radius");
        }

        [Test]
        public void GameScene_HasRestrainedAtmosphereAndFlickeringFlames()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity", OpenSceneMode.Single);
            var systems = Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None);
            Assert.IsTrue(systems.Any(s => s.name == "Dust") && systems.Any(s => s.name == "Fog"), "dust and fog present");
            Assert.LessOrEqual(systems.Sum(s => s.main.maxParticles), ParticleBudget, "particle budget");
            foreach (var s in systems)
            {
                var r = s.GetComponent<ParticleSystemRenderer>();
                Assert.That(r.sortingLayerName, Is.EqualTo("FX").Or.EqualTo("Atmosphere"), $"{s.name} renders in an effects layer");
            }
            var flames = Object.FindObjectsByType<Light2D>(FindObjectsSortMode.None)
                .Where(l => l.transform.parent != null && (l.transform.parent.name == "Anim_Torch" || l.transform.parent.name == "Column_Brazier")).ToArray();
            Assert.Greater(flames.Length, 0);
            Assert.IsTrue(flames.All(l => l.GetComponent<LightFlicker>() != null), "flame lights flicker");
            Assert.IsTrue(flames.All(l => l.shadowsEnabled), "flame lights cast footprint shadows");
            Assert.IsTrue(Object.FindObjectsByType<Light2D>(FindObjectsSortMode.None).Where(l => l.lightType != Light2D.LightType.Global && l.shadowsEnabled).All(l => flames.Contains(l)),
                "only flame lights pay for shadows");
        }

        [Test]
        public void HubPortal_KeepsItsTrigger_AndGainsTheAncientStateMachine()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/LastHavenHub.unity", OpenSceneMode.Single);
            var portal = scene.GetRootGameObjects().First(g => g.name == "ExpeditionPortal");
            Assert.AreEqual(new Vector3(4f, 0f, 0f), portal.transform.position, "position unchanged");
            var col = portal.GetComponent<CircleCollider2D>();
            Assert.IsTrue(col != null && col.isTrigger && Mathf.Approximately(col.radius, 1f), "interaction trigger unchanged");
            Assert.IsNull(portal.GetComponent<BoxCollider2D>(), "no new solid collider on the hub portal");
            Assert.NotNull(portal.GetComponent<PortalVisualController>());
            var anim = portal.GetComponent<Animator>();
            Assert.AreEqual("Assets/Art/Animations/Dungeon/Portal_Ancient.controller", AssetDatabase.GetAssetPath(anim.runtimeAnimatorController));
            foreach (var child in new[] { "Glow", "FloorGlow", "PortalLight", "PortalMotes" })
                Assert.NotNull(portal.transform.Find(child), child);
        }
    }
}
