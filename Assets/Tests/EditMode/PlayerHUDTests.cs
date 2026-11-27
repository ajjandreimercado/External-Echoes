using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;
using EternalEchoes.Core;
using EternalEchoes.UI;

namespace EternalEchoes.Tests.EditMode
{
    public class PlayerHUDTests
    {
        [Test]
        public void ResourceBarUI_UpdatesFillAmountFromFloatVariables()
        {
            var cur = ScriptableObject.CreateInstance<FloatVariable>();
            var max = ScriptableObject.CreateInstance<FloatVariable>();
            max.SetValue(100f);
            cur.SetValue(40f);

            var go = new GameObject("TestBar");
            var img = go.AddComponent<Image>();
            img.type = Image.Type.Filled;
            var bar = go.AddComponent<ResourceBarUI>();
            bar.Configure(cur, max);

            Assert.AreEqual(0.4f, img.fillAmount, 0.001f);

            cur.SetValue(75f);
            bar.Refresh();
            Assert.AreEqual(0.75f, img.fillAmount, 0.001f);

            max.SetValue(0f);
            bar.Refresh();
            Assert.AreEqual(0f, img.fillAmount, 0.001f);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(cur);
            Object.DestroyImmediate(max);
        }

        [Test]
        public void PlayerHUDCanvasPrefab_ContainsStickButtonsAndResourceBars()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/PlayerHUDCanvas.prefab");
            Assert.NotNull(prefab, "PlayerHUDCanvas.prefab should exist.");

            var stick = prefab.GetComponentInChildren<OnScreenStick>(true);
            Assert.NotNull(stick);
            Assert.AreEqual("<Gamepad>/leftStick", stick.controlPath);

            var buttons = prefab.GetComponentsInChildren<OnScreenButton>(true);
            var paths = buttons.Select(b => b.controlPath).ToArray();
            Assert.Contains("<Gamepad>/buttonWest", paths);
            Assert.Contains("<Gamepad>/buttonSouth", paths);
            Assert.Contains("<Gamepad>/buttonNorth", paths);
            Assert.Contains("<Gamepad>/start", paths);

            var bars = prefab.GetComponentsInChildren<ResourceBarUI>(true);
            Assert.AreEqual(2, bars.Length);
        }
    }
}
