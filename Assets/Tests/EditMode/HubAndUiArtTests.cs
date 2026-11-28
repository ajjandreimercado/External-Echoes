using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace EternalEchoes.Tests.EditMode
{
    public class HubAndUiArtTests
    {
        private static string ArtPath(Object sprite) => AssetDatabase.GetAssetPath(sprite);

        [Test]
        public void Hud_UsesPixelArtAndKeepsTouchSizes()
        {
            var hud = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/PlayerHUDCanvas.prefab");
            Assert.NotNull(hud);
            RectTransform Rect(string name) => hud.GetComponentsInChildren<RectTransform>(true).First(r => r.name == name);
            Image Img(string name) => Rect(name).GetComponent<Image>();

            foreach (var (name, art, size) in new[]
                     {
                         ("AttackButton", "ButtonAttack", 112f), ("DodgeButton", "ButtonDodge", 88f),
                         ("SkillButton", "ButtonSkill", 88f), ("PauseButton", "ButtonPause", 64f),
                         ("VirtualJoystick", "JoystickBase", 160f), ("StickKnob", "JoystickKnob", 72f)
                     })
            {
                Assert.AreEqual($"Assets/Art/Sprites/UI/{art}.aseprite", ArtPath(Img(name).sprite), name);
                Assert.AreEqual(size, Rect(name).sizeDelta.x, 0.01f, $"{name} touch size");
            }

            Assert.AreEqual("Assets/Art/Sprites/UI/HudPortrait.aseprite", ArtPath(Img("Portrait").sprite));
            Assert.AreEqual("Assets/Art/Sprites/UI/HudHealthFill.aseprite", ArtPath(Rect("HealthBar").Find("Fill").GetComponent<Image>().sprite));
        }

        [Test]
        public void HubCharacters_AndMemoryOrb_UseAsepriteArt()
        {
            var orb = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Dungeon/MemoryEchoPickup.prefab");
            Assert.AreEqual("Assets/Art/Sprites/Items/MemoryOrb.aseprite", ArtPath(orb.GetComponent<SpriteRenderer>().sprite));

            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // second Global Light 2D while additive
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/LastHavenHub.unity", OpenSceneMode.Additive);
            try
            {
                Sprite SpriteOf(string go) => scene.GetRootGameObjects().First(g => g.name == go).GetComponent<SpriteRenderer>().sprite;
                Assert.AreEqual("Assets/Art/Sprites/Characters/ElderVeylan.aseprite", ArtPath(SpriteOf("ElderVeylan")));
                Assert.AreEqual("Assets/Art/Sprites/Dungeon/Portal_Ancient.png", ArtPath(SpriteOf("ExpeditionPortal")));   // Sequence 4 ancient portal
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
