using UnityEngine;
using EternalEchoes.Core;

namespace EternalEchoes.Movement
{
    /// <summary>
    /// Handles 8-directional top-down player movement via Rigidbody2D and InputReader.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private PlayerStatsSO _stats;

        private Rigidbody2D _rb;
        private Vector2 _moveInput;
        private Vector2? _velocityOverride;
        private bool _movementLocked;

        public Vector2 FacingDirection { get; private set; } = Vector2.down;
        public Vector2 MoveInput => _moveInput;
        public Vector2? VelocityOverride => _velocityOverride;
        public bool MovementLocked => _movementLocked;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        private void OnEnable()
        {
            if (_inputReader != null)
            {
                _inputReader.MoveEvent += HandleMove;
            }
        }

        private void Start()
        {
            _inputReader?.EnablePlayerInput();
        }

        private void OnDisable()
        {
            if (_inputReader != null)
            {
                _inputReader.MoveEvent -= HandleMove;
            }

            if (_rb != null)
            {
                _rb.linearVelocity = Vector2.zero;
            }
        }

        private void FixedUpdate()
        {
            if (_rb == null || _stats == null) return;
            if (_movementLocked)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }
            _rb.linearVelocity = _velocityOverride ?? ComputeVelocity(_moveInput, _stats.MoveSpeed);
        }

        public void SetVelocityOverride(Vector2? velocity) => _velocityOverride = velocity;

        public void SetMovementLocked(bool locked)
        {
            _movementLocked = locked;
            if (locked)
            {
                _moveInput = Vector2.zero;
                _velocityOverride = null;
                if (_rb != null) _rb.linearVelocity = Vector2.zero;
            }
        }

        public void Configure(InputReader inputReader, PlayerStatsSO stats)
        {
            if (isActiveAndEnabled && _inputReader != null)
            {
                _inputReader.MoveEvent -= HandleMove;
            }

            _inputReader = inputReader;
            _stats = stats;

            if (isActiveAndEnabled && _inputReader != null)
            {
                _inputReader.MoveEvent += HandleMove;
            }
        }

        public void HandleMove(Vector2 rawInput)
        {
            if (_movementLocked)
            {
                _moveInput = Vector2.zero;
                return;
            }
            _moveInput = Vector2.ClampMagnitude(rawInput, 1f);
            if (_moveInput.sqrMagnitude > 0.0001f)
            {
                FacingDirection = _moveInput.normalized;
            }
        }

        public static Vector2 ComputeVelocity(Vector2 clampedInput, float moveSpeed)
        {
            return Vector2.ClampMagnitude(clampedInput, 1f) * moveSpeed;
        }
    }
}
