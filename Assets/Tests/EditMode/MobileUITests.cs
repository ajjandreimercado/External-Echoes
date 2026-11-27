using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.UI;

namespace EternalEchoes.Tests.EditMode
{
    public class MobileUITests
    {
        [Test]
        public void SafeAreaFitter_ComputesNormalizedAnchorsForNotchedScreen()
        {
            var go = new GameObject("SafeArea");
            var rect = go.AddComponent<RectTransform>();
            var fitter = go.AddComponent<SafeAreaFitter>();

            fitter.ApplySafeArea(new Rect(120f, 40f, 2160f, 1000f), new Vector2Int(2400, 1080));

            Assert.AreEqual(0.05f, rect.anchorMin.x, 0.001f);
            Assert.AreEqual(40f / 1080f, rect.anchorMin.y, 0.001f);
            Assert.AreEqual(0.95f, rect.anchorMax.x, 0.001f);
            Assert.AreEqual(1040f / 1080f, rect.anchorMax.y, 0.001f);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void PauseMenuController_TogglesPanelAndTimeScale_AndRestoresOnResume()
        {
            var go = new GameObject("PauseHost");
            var panel = new GameObject("PausePanel");
            panel.SetActive(false);

            var ctrl = go.AddComponent<PauseMenuController>();
            ctrl.Configure(null, panel);

            try
            {
                ctrl.TogglePause();
                Assert.IsTrue(ctrl.IsPaused);
                Assert.AreEqual(0f, Time.timeScale, 0.001f);
                Assert.IsTrue(panel.activeSelf);

                ctrl.TogglePause();
                Assert.IsFalse(ctrl.IsPaused);
                Assert.AreEqual(1f, Time.timeScale, 0.001f);
                Assert.IsFalse(panel.activeSelf);
            }
            finally
            {
                Time.timeScale = 1f;
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(panel);
            }
        }

        [Test]
        public void PlayerHUDCanvasPrefab_HasSafeAreaAndPauseController()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/PlayerHUDCanvas.prefab");
            Assert.NotNull(prefab);
            Assert.NotNull(prefab.GetComponent<SafeAreaFitter>());
            Assert.NotNull(prefab.GetComponent<PauseMenuController>());
        }
    }
}
