using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using EternalEchoes.SaveSystem;

namespace EternalEchoes.UI
{
    /// <summary>
    /// Presentation-only controller for the Main Menu scene.
    /// Gates Continue on JsonSaveStorage.Exists() and transitions to IntroCutscene or LastHavenHub.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string _introSceneName = "IntroCutscene";
        [SerializeField] private string _hubSceneName = "LastHavenHub";
        [SerializeField] private Button _newJourneyButton;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _quitButton;

        private JsonSaveStorage _storage;

        public bool CanContinue => (_storage ??= new JsonSaveStorage()).Exists();

        public void Configure(
            Button newJourneyButton,
            Button continueButton,
            Button quitButton,
            string introSceneName = "IntroCutscene",
            string hubSceneName = "LastHavenHub",
            JsonSaveStorage storageOverride = null)
        {
            _newJourneyButton = newJourneyButton;
            _continueButton = continueButton;
            _quitButton = quitButton;
            _introSceneName = introSceneName;
            _hubSceneName = hubSceneName;
            if (storageOverride != null) _storage = storageOverride;
            RefreshContinueState();
        }

        private void Awake()
        {
            _storage ??= new JsonSaveStorage();
        }

        private void OnEnable()
        {
            Time.timeScale = 1f;
            if (_newJourneyButton != null) _newJourneyButton.onClick.AddListener(StartNewJourney);
            if (_continueButton != null) _continueButton.onClick.AddListener(ContinueJourney);
            if (_quitButton != null) _quitButton.onClick.AddListener(QuitGame);
            RefreshContinueState();
        }

        private void OnDisable()
        {
            if (_newJourneyButton != null) _newJourneyButton.onClick.RemoveListener(StartNewJourney);
            if (_continueButton != null) _continueButton.onClick.RemoveListener(ContinueJourney);
            if (_quitButton != null) _quitButton.onClick.RemoveListener(QuitGame);
        }

        public void RefreshContinueState()
        {
            if (_continueButton != null)
            {
                _continueButton.interactable = CanContinue;
            }
        }

        public void StartNewJourney()
        {
            _storage ??= new JsonSaveStorage();
            _storage.Delete();
            SceneManager.LoadScene(_introSceneName);
        }

        public void ContinueJourney()
        {
            if (!CanContinue) return;
            SceneManager.LoadScene(_hubSceneName);
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}
