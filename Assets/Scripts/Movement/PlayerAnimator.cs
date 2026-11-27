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

            _animator.SetBool(IsMovingHash, isMoving);
            _animator.SetFloat(MoveXHash, facing.x);
            _animator.SetFloat(MoveYHash, facing.y);

            if (_spriteRenderer != null)
            {
                _spriteRenderer.flipX = ShouldFlipX(facing.x, _spriteRenderer.flipX);
            }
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
