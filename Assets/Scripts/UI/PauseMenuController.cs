using UnityEngine;
using EternalEchoes.Core;

namespace EternalEchoes.UI
{
    /// <summary>
    /// Toggles pause overlay visibility, Time.timeScale, and InputReader action maps.
    /// </summary>
    public class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private GameObject _pausePanel;

        public bool IsPaused { get; private set; }

        private void OnEnable()
        {
            if (_inputReader != null)
            {
                _inputReader.PauseEvent += HandlePause;
                _inputReader.ResumeEvent += HandleResume;
            }
        }

        private void OnDisable()
        {
            if (_inputReader != null)
            {
                _inputReader.PauseEvent -= HandlePause;
                _inputReader.ResumeEvent -= HandleResume;
            }

            if (IsPaused) SetPaused(false);
        }

        public void Configure(InputReader inputReader, GameObject pausePanel)
        {
            if (isActiveAndEnabled && _inputReader != null)
            {
                _inputReader.PauseEvent -= HandlePause;
                _inputReader.ResumeEvent -= HandleResume;
            }

            _inputReader = inputReader;
            _pausePanel = pausePanel;

            if (isActiveAndEnabled && _inputReader != null)
            {
                _inputReader.PauseEvent += HandlePause;
                _inputReader.ResumeEvent += HandleResume;
            }
        }

        public void TogglePause() => SetPaused(!IsPaused);

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;

            if (_pausePanel != null) _pausePanel.SetActive(paused);

            if (_inputReader != null)
            {
                if (paused) _inputReader.EnableUIInput();
                else _inputReader.EnablePlayerInput();
            }
        }

        private void HandlePause() => SetPaused(true);
        private void HandleResume() => SetPaused(false);
    }
}
