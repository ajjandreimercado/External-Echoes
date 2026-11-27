using UnityEngine;

namespace EternalEchoes.Core
{
    /// <summary>
    /// Configures mobile-friendly target frame rate, VSync, and screen sleep timeout.
    /// </summary>
    public class MobilePerformanceConfigurator : MonoBehaviour
    {
        [Min(30)]
        [SerializeField] private int _targetFrameRate = 60;
        [SerializeField] private bool _keepScreenAwake = true;

        private void Awake()
        {
            ApplySettings();
        }

        public void ApplySettings()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = _targetFrameRate;
            Screen.sleepTimeout = _keepScreenAwake ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;
        }
    }
}
