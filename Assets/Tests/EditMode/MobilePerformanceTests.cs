using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Core;

namespace EternalEchoes.Tests.EditMode
{
    public class MobilePerformanceTests
    {
        [Test]
        public void MobilePerformanceConfigurator_Applies60FpsVSyncOffAndNeverSleep()
        {
            var go = new GameObject("PerfHost");
            var cfg = go.AddComponent<MobilePerformanceConfigurator>();

            cfg.ApplySettings();

            Assert.AreEqual(0, QualitySettings.vSyncCount);
            Assert.AreEqual(60, Application.targetFrameRate);
            Assert.AreEqual(SleepTimeout.NeverSleep, Screen.sleepTimeout);

            Object.DestroyImmediate(go);
        }
    }
}
