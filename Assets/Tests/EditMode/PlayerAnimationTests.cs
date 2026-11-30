using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using EternalEchoes.Movement;

namespace EternalEchoes.Tests.EditMode
{
    public class PlayerAnimationTests
    {
        [Test]
        public void AnimatorController_ContainsAllRequiredStatesAndParameters()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                "Assets/Art/Animations/Player/PlayerAnimatorController.controller");
            Assert.NotNull(controller, "PlayerAnimatorController.controller should exist.");

            var stateNames = controller.layers[0].stateMachine.states
                .Select(s => s.state.name)
                .ToArray();
            foreach (string expected in new[] { "Idle", "Walk", "Attack", "Dodge", "Hurt", "Dead" })
            {
                Assert.Contains(expected, stateNames, $"Missing Animator state: {expected}");
            }

            var paramNames = controller.parameters.Select(p => p.name).ToArray();
            foreach (string expected in new[] { "IsMoving", "MoveX", "MoveY", "Attack", "Dodge", "Hurt", "IsDead" })
            {
                Assert.Contains(expected, paramNames, $"Missing Animator parameter: {expected}");
            }
        }

        [Test]
        public void DirectionalStates_BlendThreeAnimatedHeroClips()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                "Assets/Art/Animations/Player/PlayerAnimatorController.controller");
            var states = controller.layers[0].stateMachine.states.Select(s => s.state).ToArray();

            foreach (string name in new[] { "Idle", "Walk", "Attack", "Dodge", "Hurt" })
            {
                var tree = states.First(s => s.name == name).motion as BlendTree;
                Assert.NotNull(tree, $"{name} should be a MoveX/MoveY blend tree.");
                var clips = tree.children.Select(c => c.motion as AnimationClip).Distinct().ToArray();
                Assert.AreEqual(3, clips.Length, $"{name}: down, up and side clips.");
                foreach (var clip in clips)
                    Assert.Greater(SpriteFrameCount(clip), 1, $"{clip.name} should animate.");
            }

            var dead = states.First(s => s.name == "Dead").motion as AnimationClip;
            Assert.NotNull(dead);
            Assert.Greater(SpriteFrameCount(dead), 1);
        }

        private static int SpriteFrameCount(AnimationClip clip)
        {
            var binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
            var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
            return keys == null ? 0 : keys.Select(k => k.value).Distinct().Count();
        }

        [Test]
        public void PlayerPrefab_HasAnimatorAndPlayerAnimatorWired()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Player.prefab");
            Assert.NotNull(prefab);

            var animator = prefab.GetComponent<Animator>();
            Assert.NotNull(animator);
            Assert.NotNull(animator.runtimeAnimatorController);

            var playerAnimator = prefab.GetComponent<PlayerAnimator>();
            Assert.NotNull(playerAnimator);
        }

        [Test]
        public void ShouldFlipX_RespectsLeftRightAndPreservesVertical()
        {
            Assert.IsTrue(PlayerAnimator.ShouldFlipX(-1f, false));
            Assert.IsFalse(PlayerAnimator.ShouldFlipX(1f, true));
            Assert.IsTrue(PlayerAnimator.ShouldFlipX(0f, true));
            Assert.IsFalse(PlayerAnimator.ShouldFlipX(0f, false));
        }

        [Test]
        public void Cardinalize_HoldsAxisAcross45DegreeDiagonalJitter()
        {
            // Moving diagonally right-down while currently facing right stays right (no flicker)
            Vector2 diag = new Vector2(0.70f, -0.71f).normalized;
            Assert.AreEqual(Vector2.right, PlayerAnimator.Cardinalize(diag, Vector2.right));
            // Same diagonal while currently facing down stays down
            Assert.AreEqual(Vector2.down, PlayerAnimator.Cardinalize(diag, Vector2.down));
            // Clear vertical dominance switches to down
            Assert.AreEqual(Vector2.down, PlayerAnimator.Cardinalize(new Vector2(0.2f, -0.98f), Vector2.right));
        }
    }
}
