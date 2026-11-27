using UnityEngine;

namespace EternalEchoes.Movement
{
    /// <summary>
    /// Smoothly tracks a target transform in LateUpdate and snaps to the pixel grid.
    /// </summary>
    public class PixelPerfectCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private PlayerStatsSO _stats;
        [SerializeField] private bool _snapToPixelGrid = true;

        private Vector3 _logicalPosition;

        private void Awake()
        {
            _logicalPosition = transform.position;
        }

        private void LateUpdate()
        {
            StepFollow(Time.deltaTime);
        }

        public void SetTarget(Transform target, PlayerStatsSO stats = null)
        {
            _target = target;
            if (stats != null) _stats = stats;
            if (_target != null)
            {
                _logicalPosition = new Vector3(_target.position.x, _target.position.y, transform.position.z);
            }
        }

        public void StepFollow(float deltaTime)
        {
            if (_target == null) return;

            float followSpeed = _stats != null ? _stats.CameraFollowSpeed : 12f;
            int ppu = _stats != null ? _stats.PixelsPerUnit : 16;

            Vector3 desired = new Vector3(_target.position.x, _target.position.y, transform.position.z);
            _logicalPosition = Vector3.Lerp(_logicalPosition, desired, 1f - Mathf.Exp(-followSpeed * deltaTime));

            if (_snapToPixelGrid && ppu > 0)
            {
                float snappedX = Mathf.Round(_logicalPosition.x * ppu) / ppu;
                float snappedY = Mathf.Round(_logicalPosition.y * ppu) / ppu;
                transform.position = new Vector3(snappedX, snappedY, _logicalPosition.z);
            }
            else
            {
                transform.position = _logicalPosition;
            }
        }
    }
}
