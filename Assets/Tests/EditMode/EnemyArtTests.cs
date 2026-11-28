using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using EternalEchoes.Enemies;

namespace EternalEchoes.Tests.EditMode
{
    public class EnemyArtTests
    {
        private static readonly string[] Enemies = { "SkeletonSentinel", "ShadowStalker", "VoidAcolyte", "RuinedWarden", "AbyssalSovereign" };

        [Test]
        public void ClipFor_MapsEveryAiStateToAnAsepriteTag()
        {
            Assert.AreEqual("Idle", EnemyAnimator.ClipFor(EnemyState.Idle));
            Assert.AreEqual("Move", EnemyAnimator.ClipFor(EnemyState.Chase));
            Assert.AreEqual("Attack", EnemyAnimator.ClipFor(EnemyState.WindupAttack));
            Assert.AreEqual("Death", EnemyAnimator.ClipFor(EnemyState.Dead));
        }

        [Test]
        public void EnemyPrefabs_UseAsepriteArtAndAnimate()
        {
            foreach (string name in Enemies)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Enemies/{name}.prefab");
                Assert.NotNull(prefab, name);

                var sprite = prefab.GetComponent<SpriteRenderer>().sprite;
                Assert.AreEqual($"Assets/Art/Sprites/Enemies/{name}.aseprite", AssetDatabase.GetAssetPath(sprite), name);

                var controller = prefab.GetComponent<Animator>()?.runtimeAnimatorController as AnimatorController;
                Assert.NotNull(controller, $"{name} Animator");
                var states = controller.layers[0].stateMachine.states.Select(s => s.state.name).ToArray();
                CollectionAssert.IsSupersetOf(states, new[] { "Idle", "Move", "Attack" }, name);
                Assert.NotNull(prefab.GetComponent<EnemyAnimator>(), name);
            }
        }

        [Test]
        public void ProjectilePrefab_UsesAsepriteArt()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/EnemyProjectile.prefab");
            var sprite = prefab.GetComponent<SpriteRenderer>().sprite;
            Assert.AreEqual("Assets/Art/Sprites/Effects/EnemyProjectile.aseprite", AssetDatabase.GetAssetPath(sprite));
        }
    }
}
