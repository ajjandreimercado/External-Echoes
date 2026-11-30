using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using EternalEchoes.SaveSystem;
using EternalEchoes.Story;

namespace EternalEchoes.UI
{
    /// <summary>
    /// Plays the opening story DialogueSequenceSO via DialogueRunner and transitions into LastHavenHub.
    /// </summary>
    public class IntroCutsceneController : MonoBehaviour
    {
        [SerializeField] private DialogueRunner _runner;
        [SerializeField] private DialogueSequenceSO _introSequence;
        [SerializeField] private Button _skipButton;
        [SerializeField] private string _nextSceneName = "LastHavenHub";

        private bool _completed;

        public void Configure(DialogueRunner runner, DialogueSequenceSO introSequence, Button skipButton, string nextSceneName = "LastHavenHub")
        {
            _runner = runner;
            _introSequence = introSequence;
            _skipButton = skipButton;
            _nextSceneName = nextSceneName;
        }

        private void OnEnable()
        {
            if (_runner != null) _runner.OnDialogueEnded += HandleCutsceneFinished;
            if (_skipButton != null) _skipButton.onClick.AddListener(SkipCutscene);
        }

        private void OnDisable()
        {
            if (_runner != null) _runner.OnDialogueEnded -= HandleCutsceneFinished;
            if (_skipButton != null) _skipButton.onClick.RemoveListener(SkipCutscene);
        }

        private void Start()
        {
            Time.timeScale = 1f;
            if (_runner != null && _introSequence != null)
            {
                _runner.StartDialogue(_introSequence);
            }
            else
            {
                HandleCutsceneFinished();
            }
        }

        public void SkipCutscene()
        {
            if (_runner != null && _runner.IsActive) _runner.EndDialogue();
            else HandleCutsceneFinished();
        }

        private void HandleCutsceneFinished()
        {
            if (_completed) return;
            _completed = true;

            // Create initial local save so Main Menu unlocks Continue after starting a journey.
            var storage = new JsonSaveStorage();
            if (!storage.Exists())
            {
                storage.Save(new PersistentSaveData());
            }

            if (!string.IsNullOrEmpty(_nextSceneName))
            {
                SceneManager.LoadScene(_nextSceneName);
            }
        }
    }
}
