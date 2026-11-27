using System;
using UnityEngine;

namespace EternalEchoes.Core
{
    /// <summary>
    /// ScriptableObject holding a shared float value with change notifications.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Variables/Float Variable")]
    public class FloatVariable : ScriptableObject
    {
        [SerializeField] private float _defaultValue;
        [SerializeField] private float _value;
        [SerializeField] private bool _resetOnEnable = true;

        public float Value
        {
            get => _value;
            set
            {
                if (Mathf.Approximately(_value, value)) return;
                _value = value;
                OnValueChanged?.Invoke(_value);
            }
        }

        public float DefaultValue => _defaultValue;

        public event Action<float> OnValueChanged;

        private void OnEnable()
        {
            if (_resetOnEnable)
            {
                _value = _defaultValue;
            }
        }

        public void SetValue(float value) => Value = value;

        public void ApplyChange(float amount) => Value += amount;

        public void ResetToDefault() => Value = _defaultValue;
    }
}
