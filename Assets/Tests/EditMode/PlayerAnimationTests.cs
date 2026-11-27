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
    }
}
