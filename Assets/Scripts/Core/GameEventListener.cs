using UnityEngine;
using UnityEngine.Events;

namespace EternalEchoes.Core
{
    /// <summary>
    /// Subscribes to a GameEvent ScriptableObject and invokes a UnityEvent response when raised.
    /// </summary>
    public class GameEventListener : MonoBehaviour
    {
        [SerializeField] private GameEvent _gameEvent;
        [SerializeField] private UnityEvent _response;

        public GameEvent Event
        {
            get => _gameEvent;
            set
            {
                if (_gameEvent == value) return;
                if (isActiveAndEnabled && _gameEvent != null)
                {
                    _gameEvent.UnregisterListener(this);
                }
                _gameEvent = value;
                if (isActiveAndEnabled && _gameEvent != null)
                {
                    _gameEvent.RegisterListener(this);
                }
            }
        }

        public UnityEvent Response => _response ??= new UnityEvent();

        private void OnEnable()
        {
            if (_gameEvent != null)
            {
                _gameEvent.RegisterListener(this);
            }
        }

        private void OnDisable()
        {
            if (_gameEvent != null)
            {
                _gameEvent.UnregisterListener(this);
            }
        }

        public void OnEventRaised()
        {
            _response?.Invoke();
        }
    }
}
