using UnityEngine;

namespace EternalEchoes.Movement
{
    /// <summary>
    /// Tuning configuration for player movement and camera follow.
    /// Numerical defaults are [PLACEHOLDER] values pending playtesting.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Stats/Player Stats")]
    public class PlayerStatsSO : ScriptableObject
    {
        [Header("Movement [PLACEHOLDER]")]
        [Min(0.1f)]
        [SerializeField] private float _moveSpeed = 5f;

        [Header("Camera [PLACEHOLDER]")]
        [Min(0.1f)]
        [SerializeField] private float _cameraFollowSpeed = 12f;

        [Min(1)]
        [SerializeField] private int _pixelsPerUnit = 16;

        public float MoveSpeed => _moveSpeed;
        public float CameraFollowSpeed => _cameraFollowSpeed;
        public int PixelsPerUnit => _pixelsPerUnit;
    }
}
