using UnityEngine;

namespace EternalEchoes.Enemies
{
    /// <summary>
    /// Plays the Aseprite tag that matches EnemyAI's state. Presentation only; facing is EnemyAI's flipX.
    /// </summary>
    [RequireComponent(typeof(Animator), typeof(EnemyAI))]
    public class EnemyAnimator : MonoBehaviour
    {
        private Animator _animator;
        private EnemyAI _ai;
        private EnemyState _shown = (EnemyState)(-1);

        public static string ClipFor(EnemyState state) => state switch
        {
            EnemyState.Chase => "Move",
            EnemyState.WindupAttack => "Attack",
            EnemyState.Dead => "Death",
            _ => "Idle"
        };

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _ai = GetComponent<EnemyAI>();
        }

        private void OnEnable() => _shown = (EnemyState)(-1); // pooled enemies restart their idle

        private void Update()
        {
            if (_ai.CurrentState == _shown) return;
            _shown = _ai.CurrentState;
            _animator.Play(ClipFor(_shown), 0, 0f);
        }
    }
}
