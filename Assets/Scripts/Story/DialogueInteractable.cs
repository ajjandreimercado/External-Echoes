using UnityEngine;

namespace EternalEchoes.Story
{
    /// <summary>
    /// Starts a DialogueSequenceSO on a DialogueRunner when triggered or interacted with.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class DialogueInteractable : MonoBehaviour
    {
        [SerializeField] private DialogueSequenceSO _sequence;
        [SerializeField] private DialogueRunner _runner;

        private void Awake()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        public void Configure(DialogueSequenceSO sequence, DialogueRunner runner)
        {
            _sequence = sequence;
            _runner = runner;
        }

        public bool Interact(DialogueRunner overrideRunner = null)
        {
            DialogueRunner targetRunner = overrideRunner != null ? overrideRunner : _runner;
            if (targetRunner == null || _sequence == null) return false;
            targetRunner.StartDialogue(_sequence);
            return targetRunner.IsActive;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && other.CompareTag("Player"))
            {
                Interact();
            }
        }
    }
}
