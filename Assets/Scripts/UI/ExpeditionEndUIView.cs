using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EternalEchoes.UI
{
    /// <summary>
    /// Victory / Defeat overlay shown when an expedition ends, with Return to Hub and Retry actions.
    /// </summary>
    public class ExpeditionEndUIView : MonoBehaviour
    {
        [SerializeField] private GameObject _rootPanel;
        [SerializeField] private Text _headingText;
        [SerializeField] private Text _summaryText;
        [SerializeField] private Button _returnToHubButton;
        [SerializeField] private Button _retryButton;
        [SerializeField] private string _hubSceneName = "LastHavenHub";
        [SerializeField] private string _gameSceneName = "GameScene";

        public bool IsVisible => _rootPanel != null && _rootPanel.activeSelf;

        public void Configure(
            GameObject rootPanel,
            Text headingText,
            Text summaryText,
            Button returnToHubButton,
            Button retryButton,
            string hubSceneName = "LastHavenHub",
            string gameSceneName = "GameScene")
        {
            _rootPanel = rootPanel;
            _headingText = headingText;
            _summaryText = summaryText;
            _returnToHubButton = returnToHubButton;
            _retryButton = retryButton;
            _hubSceneName = hubSceneName;
            _gameSceneName = gameSceneName;
            if (_rootPanel != null) _rootPanel.SetActive(false);
        }

        private void OnEnable()
        {
            if (_returnToHubButton != null) _returnToHubButton.onClick.AddListener(ReturnToHub);
            if (_retryButton != null) _retryButton.onClick.AddListener(RetryExpedition);
        }

        private void OnDisable()
        {
            if (_returnToHubButton != null) _returnToHubButton.onClick.RemoveListener(ReturnToHub);
            if (_retryButton != null) _retryButton.onClick.RemoveListener(RetryExpedition);
        }

        public void Show(bool victory, int roomsCleared)
        {
            if (_rootPanel != null) _rootPanel.SetActive(true);
            if (_headingText != null)
            {
                _headingText.text = victory ? "EXPEDITION COMPLETE" : "YOU HAVE FALLEN";
            }
            if (_summaryText != null)
            {
                _summaryText.text = victory
                    ? $"The Ruined Warden fell after {roomsCleared} rooms. Your Echoes return to The Last Haven."
                    : $"The cycle claims you after {roomsCleared} rooms. Your memories endure in The Last Haven.";
            }
        }

        public void ReturnToHub()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(_hubSceneName);
        }

        public void RetryExpedition()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(_gameSceneName);
        }
    }
}
