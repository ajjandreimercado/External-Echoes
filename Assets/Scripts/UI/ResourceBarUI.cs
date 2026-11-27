using UnityEngine;
using UnityEngine.UI;
using EternalEchoes.Core;

namespace EternalEchoes.UI
{
    /// <summary>
    /// Presentation-only HUD bar driven by FloatVariable ScriptableObjects.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class ResourceBarUI : MonoBehaviour
    {
        [SerializeField] private FloatVariable _currentValue;
        [SerializeField] private FloatVariable _maxValue;

        private Image _fillImage;

        private void Awake()
        {
            _fillImage = GetComponent<Image>();
        }

        private void OnEnable()
        {
            if (_currentValue != null) _currentValue.OnValueChanged += HandleValueChanged;
            if (_maxValue != null) _maxValue.OnValueChanged += HandleValueChanged;
            Refresh();
        }

        private void OnDisable()
        {
            if (_currentValue != null) _currentValue.OnValueChanged -= HandleValueChanged;
            if (_maxValue != null) _maxValue.OnValueChanged -= HandleValueChanged;
        }

        public void Configure(FloatVariable currentValue, FloatVariable maxValue)
        {
            if (isActiveAndEnabled)
            {
                if (_currentValue != null) _currentValue.OnValueChanged -= HandleValueChanged;
                if (_maxValue != null) _maxValue.OnValueChanged -= HandleValueChanged;
            }

            _currentValue = currentValue;
            _maxValue = maxValue;

            if (isActiveAndEnabled)
            {
                if (_currentValue != null) _currentValue.OnValueChanged += HandleValueChanged;
                if (_maxValue != null) _maxValue.OnValueChanged += HandleValueChanged;
            }

            Refresh();
        }

        private void HandleValueChanged(float _) => Refresh();

        public void Refresh()
        {
            if (_fillImage == null) _fillImage = GetComponent<Image>();
            if (_fillImage == null || _currentValue == null || _maxValue == null) return;

            _fillImage.fillAmount = _maxValue.Value > 0f
                ? Mathf.Clamp01(_currentValue.Value / _maxValue.Value)
                : 0f;
        }
    }
}
