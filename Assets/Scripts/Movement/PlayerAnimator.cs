using UnityEngine;

namespace EternalEchoes.Movement
{
    /// <summary>
    /// Translates PlayerMovement and action triggers into Animator parameters and sprite facing.
    /// Single responsibility: presentation state only.
    /// </summary>
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer), typeof(PlayerMovement))]
    public class PlayerAnimator : MonoBehaviour
    {
        public static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        public static readonly int MoveXHash = Animator.StringToHash("MoveX");
        public static readonly int MoveYHash = Animator.StringToHash("MoveY");
        public static readonly int AttackHash = Animator.StringToHash("Attack");
        public static readonly int DodgeHash = Animator.StringToHash("Dodge");
        public static readonly int HurtHash = Animator.StringToHash("Hurt");
        public static readonly int IsDeadHash = Animator.StringToHash("IsDead");

        private Animator _animator;
        private SpriteRenderer _spriteRenderer;
        private PlayerMovement _movement;
        private Vector2 _cardinalFacing = Vector2.down;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _movement = GetComponent<PlayerMovement>();
        }

        private void Update()
        {
            if (_movement == null || _animator == null) return;

            Vector2 moveInput = _movement.MoveInput;
            Vector2 facing = _movement.FacingDirection;
            bool isMoving = moveInput.sqrMagnitude > 0.0001f;

            // Snap BlendTree coordinates to a cardinal axis with hysteresis so diagonal joystick input never flickers clips.
            _cardinalFacing = Cardinalize(facing, _cardinalFacing);

            _animator.SetBool(IsMovingHash, isMoving);
            _animator.SetFloat(MoveXHash, _cardinalFacing.x);
            _animator.SetFloat(MoveYHash, _cardinalFacing.y);

            if (_spriteRenderer != null)
            {
                _spriteRenderer.flipX = _cardinalFacing.x < -0.01f;
            }
        }

        public static Vector2 Cardinalize(Vector2 facing, Vector2 currentCardinal)
        {
            if (facing.sqrMagnitude < 0.0001f) return currentCardinal.sqrMagnitude > 0.5f ? currentCardinal : Vector2.down;
            float ax = Mathf.Abs(facing.x);
            float ay = Mathf.Abs(facing.y);
            const float hysteresis = 0.15f;
            bool preferHorizontal = Mathf.Abs(currentCardinal.x) > 0.5f;
            bool useHorizontal = preferHorizontal ? (ax + hysteresis >= ay) : (ax > ay + hysteresis);
            if (useHorizontal) return facing.x < 0f ? Vector2.left : Vector2.right;
            return facing.y < 0f ? Vector2.down : Vector2.up;
        }

        public static bool ShouldFlipX(float facingX, bool currentFlipX)
        {
            if (facingX < -0.01f) return true;
            if (facingX > 0.01f) return false;
            return currentFlipX;
        }

        public void TriggerAttack() => _animator?.SetTrigger(AttackHash);

        public void TriggerDodge() => _animator?.SetTrigger(DodgeHash);

        public void TriggerHurt() => _animator?.SetTrigger(HurtHash);

        public void SetDead(bool isDead) => _animator?.SetBool(IsDeadHash, isDead);
    }
}
