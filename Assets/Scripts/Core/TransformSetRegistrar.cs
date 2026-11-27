using UnityEngine;

namespace EternalEchoes.Core
{
    /// <summary>
    /// Registers this GameObject's Transform in a TransformRuntimeSet while enabled.
    /// </summary>
    public class TransformSetRegistrar : MonoBehaviour
    {
        [SerializeField] private TransformRuntimeSet _runtimeSet;

        public void Configure(TransformRuntimeSet runtimeSet)
        {
            if (isActiveAndEnabled && _runtimeSet != null) _runtimeSet.Remove(transform);
            _runtimeSet = runtimeSet;
            if (isActiveAndEnabled && _runtimeSet != null) _runtimeSet.Add(transform);
        }

        private void OnEnable()
        {
            if (_runtimeSet != null) _runtimeSet.Add(transform);
        }

        private void OnDisable()
        {
            if (_runtimeSet != null) _runtimeSet.Remove(transform);
        }
    }
}
