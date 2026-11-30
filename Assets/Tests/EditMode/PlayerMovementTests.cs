using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Movement;

namespace EternalEchoes.Tests.EditMode
{
    public class PlayerMovementTests
    {
        [Test]
        public void ComputeVelocity_DiagonalInput_ClampsMagnitudeToMoveSpeed()
        {
            Vector2 rawDiagonal = new Vector2(1f, 1f);
            float moveSpeed = 5f;

            Vector2 velocity = PlayerMovement.ComputeVelocity(rawDiagonal, moveSpeed);

            Assert.AreEqual(moveSpeed, velocity.magnitude, 0.001f);
            Assert.Greater(velocity.x, 0f);
            Assert.Greater(velocity.y, 0f);
        }

        [Test]
        public void HandleMove_UpdatesAndPreservesFacingDirection()
        {
            var go = new GameObject("TestPlayer");
            var movement = go.AddComponent<PlayerMovement>();

            movement.HandleMove(new Vector2(1f, 1f));
            Vector2 expectedFacing = new Vector2(1f, 1f).normalized;
            Assert.AreEqual(expectedFacing.x, movement.FacingDirection.x, 0.001f);
            Assert.AreEqual(expectedFacing.y, movement.FacingDirection.y, 0.001f);

            // Releasing input should preserve the last facing direction
            movement.HandleMove(Vector2.zero);
            Assert.AreEqual(expectedFacing.x, movement.FacingDirection.x, 0.001f);
            Assert.AreEqual(expectedFacing.y, movement.FacingDirection.y, 0.001f);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void SetMovementLocked_ClearsInputAndBlocksFurtherMoveInput()
        {
            var go = new GameObject("TestPlayer");
            var movement = go.AddComponent<PlayerMovement>();

            movement.HandleMove(Vector2.right);
            Assert.Greater(movement.MoveInput.sqrMagnitude, 0.5f);

            movement.SetMovementLocked(true);
            Assert.IsTrue(movement.MovementLocked);
            Assert.AreEqual(Vector2.zero, movement.MoveInput);

            movement.HandleMove(Vector2.up);
            Assert.AreEqual(Vector2.zero, movement.MoveInput);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void PixelPerfectCameraFollow_StepFollow_SnapsToPixelGridAndPreservesZ()
        {
            var targetGo = new GameObject("Target");
            targetGo.transform.position = new Vector3(2.5f, -1.25f, 0f);

            var camGo = new GameObject("TestCam");
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            var follow = camGo.AddComponent<PixelPerfectCameraFollow>();
            follow.SetTarget(targetGo.transform);

            // Reset camera away from target and step forward
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            follow.SetTarget(targetGo.transform);
            // Move target slightly and step follow
            targetGo.transform.position = new Vector3(3.0f, -2.0f, 0f);
            follow.StepFollow(0.5f);

            Assert.AreEqual(-10f, camGo.transform.position.z, 0.0001f);
            // Position must be an exact multiple of 1/16 world units
            float scaledX = camGo.transform.position.x * 16f;
            float scaledY = camGo.transform.position.y * 16f;
            Assert.AreEqual(Mathf.Round(scaledX), scaledX, 0.0001f);
            Assert.AreEqual(Mathf.Round(scaledY), scaledY, 0.0001f);

            Object.DestroyImmediate(targetGo);
            Object.DestroyImmediate(camGo);
        }
    }
}
