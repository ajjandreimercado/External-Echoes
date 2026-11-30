using UnityEngine;
using UnityEngine.SceneManagement;

namespace EternalEchoes.UI
{
    /// <summary>
    /// Loads the expedition scene when the Player steps into the ExpeditionPortal trigger collider.
    /// Does not modify the portal's existing CircleCollider2D or PortalVisualController.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ExpeditionPortalTrigger : MonoBehaviour
    {
        [SerializeField] private string _targetSceneName = "GameScene";

        private bool _triggered;

        public string TargetSceneName => _targetSceneName;

        public void Configure(string targetSceneName) => _targetSceneName = targetSceneName;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered || other == null || !other.CompareTag("Player")) return;
            if (string.IsNullOrEmpty(_targetSceneName)) return;

            _triggered = true;
            Time.timeScale = 1f;
            SceneManager.LoadScene(_targetSceneName);
        }
    }
}
