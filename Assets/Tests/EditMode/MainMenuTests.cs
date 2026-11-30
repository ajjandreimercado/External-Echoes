using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using EternalEchoes.SaveSystem;
using EternalEchoes.UI;

namespace EternalEchoes.Tests.EditMode
{
    public class MainMenuTests
    {
        [Test]
        public void MainMenuScene_ExistsAndIsBuildIndexZero()
        {
            const string scenePath = "Assets/Scenes/MainMenu.unity";
            Assert.IsTrue(File.Exists(scenePath), "MainMenu.unity should exist.");
            Assert.Greater(EditorBuildSettings.scenes.Length, 0);
            Assert.AreEqual(scenePath, EditorBuildSettings.scenes[0].path);
            Assert.IsTrue(EditorBuildSettings.scenes[0].enabled);
        }

        [Test]
        public void MainMenuSprites_ImportAtPixelArtSpec()
        {
            foreach (string path in new[]
            {
                "Assets/Art/Sprites/UI/TitleCrest.aseprite",
                "Assets/Art/Sprites/UI/MenuButtonFrame.aseprite"
            })
            {
                var sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
                Assert.NotNull(sprite, $"Missing sprite at {path}");
                Assert.AreEqual(16f, sprite.pixelsPerUnit, 0.001f);
                Assert.AreEqual(FilterMode.Point, sprite.texture.filterMode);
            }
        }

        [Test]
        public void MainMenuController_GatesContinueButtonOnSavePresence()
        {
            string tempSave = Path.Combine(Path.GetTempPath(), $"ee_menu_test_{System.Guid.NewGuid():N}.json");
            var storage = new JsonSaveStorage(tempSave);

            var go = new GameObject("MenuCtrl");
            var newBtn = new GameObject("New").AddComponent<Button>();
            var contBtn = new GameObject("Cont").AddComponent<Button>();
            var quitBtn = new GameObject("Quit").AddComponent<Button>();
            var ctrl = go.AddComponent<MainMenuController>();

            try
            {
                ctrl.Configure(newBtn, contBtn, quitBtn, storageOverride: storage);
                Assert.IsFalse(ctrl.CanContinue);
                Assert.IsFalse(contBtn.interactable);

                storage.Save(new PersistentSaveData());
                ctrl.RefreshContinueState();
                Assert.IsTrue(ctrl.CanContinue);
                Assert.IsTrue(contBtn.interactable);
            }
            finally
            {
                storage.Delete();
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(newBtn.gameObject);
                Object.DestroyImmediate(contBtn.gameObject);
                Object.DestroyImmediate(quitBtn.gameObject);
            }
        }
    }
}
