using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.U2D.Aseprite;
using UnityEngine;

namespace EternalEchoes.Tests.EditMode
{
    public class ArtPipelineTests
    {
        // Fixture fills its whole 32x32 canvas (1px border) so the sprite rect equals the canvas.
        private const string FixturePath = "Assets/Art/Sprites/Characters/_PipelineFixture.aseprite";

        [Test]
        public void CharacterAseprite_ImportsAtSpec()
        {
            var sprites = AssetDatabase.LoadAllAssetsAtPath(FixturePath).OfType<Sprite>().ToArray();
            Assert.AreEqual(2, sprites.Length, "One sprite per frame.");

            foreach (var sprite in sprites)
            {
                Assert.AreEqual(16f, sprite.pixelsPerUnit, sprite.name);
                Assert.AreEqual(FilterMode.Point, sprite.texture.filterMode, sprite.name);
                Assert.AreEqual(new Vector2(16f, 10f), sprite.pivot, $"{sprite.name}: origin 8px above the feet (feet 2px up)");
            }

            var importer = (AsepriteImporter)AssetImporter.GetAtPath(FixturePath);
            Assert.AreEqual(TextureImporterCompression.Uncompressed,
                importer.GetImporterPlatformSettings(BuildTarget.Android).textureCompression);

            var clips = AssetDatabase.LoadAllAssetsAtPath(FixturePath).OfType<AnimationClip>();
            Assert.IsTrue(clips.Any(c => c.name.Contains("Idle")), "Aseprite tag Idle -> AnimationClip.");
        }

        [Test]
        public void ItemsAseprite_ImportAtSpec()
        {
            var expectedItems = new (string name, int frames)[]
            {
                ("Weapon_IronSword", 1),
                ("Weapon_EchoBlade", 4),
                ("Weapon_Greatsword", 1),
                ("Weapon_ShadowDaggers", 1),
                ("Weapon_VoidStaff", 4),
                ("Weapon_SoulScythe", 4),
                ("Armor_KnightHelm", 1),
                ("Armor_KiteShield", 1),
                ("Relic_EchoAmulet", 4),
                ("Item_CrimsonFlask", 1),
            };

            foreach (var (name, expectedFrames) in expectedItems)
            {
                string path = $"Assets/Art/Sprites/Items/{name}.aseprite";
                var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
                Assert.AreEqual(expectedFrames, sprites.Length, $"{name}: expected {expectedFrames} frame(s).");

                foreach (var sprite in sprites)
                {
                    Assert.AreEqual(16f, sprite.pixelsPerUnit, $"{name}/{sprite.name}");
                    Assert.AreEqual(FilterMode.Point, sprite.texture.filterMode, $"{name}/{sprite.name}");
                }

                var importer = (AsepriteImporter)AssetImporter.GetAtPath(path);
                Assert.IsNotNull(importer, $"{name}: AsepriteImporter missing.");
                Assert.AreEqual(SpriteAlignment.Center, importer.pivotAlignment, $"{name}: center pivot.");
                Assert.AreEqual(TextureImporterCompression.Uncompressed,
                    importer.GetImporterPlatformSettings(BuildTarget.Android).textureCompression, name);

                if (expectedFrames > 1)
                {
                    var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>();
                    Assert.IsTrue(clips.Any(c => c.name.Contains("Idle")), $"{name}: Idle AnimationClip missing.");
                }
            }
        }

        [Test]
        public void UILibraryAseprite_ImportAtSpec()
        {
            var expectedUi = new (string name, int frames)[]
            {
                ("Icon_Heart", 1),
                ("Icon_Stamina", 1),
                ("Icon_EchoShard", 1),
                ("Icon_Memory", 1),
                ("Icon_Quest", 1),
                ("Icon_Skull", 1),
                ("Panel_GothicFrame", 1),
                ("Slot_Inventory", 1),
                ("Slot_InventorySelected", 4),
                ("Icon_Settings", 1),
            };

            foreach (var (name, expectedFrames) in expectedUi)
            {
                string path = $"Assets/Art/Sprites/UI/{name}.aseprite";
                var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
                Assert.AreEqual(expectedFrames, sprites.Length, $"{name}: expected {expectedFrames} frame(s).");

                foreach (var sprite in sprites)
                {
                    Assert.AreEqual(16f, sprite.pixelsPerUnit, $"{name}/{sprite.name}");
                    Assert.AreEqual(FilterMode.Point, sprite.texture.filterMode, $"{name}/{sprite.name}");
                }

                var importer = (AsepriteImporter)AssetImporter.GetAtPath(path);
                Assert.IsNotNull(importer, $"{name}: AsepriteImporter missing.");
                Assert.AreEqual(SpriteAlignment.Center, importer.pivotAlignment, $"{name}: center pivot.");
                Assert.AreEqual(TextureImporterCompression.Uncompressed,
                    importer.GetImporterPlatformSettings(BuildTarget.Android).textureCompression, name);

                if (expectedFrames > 1)
                {
                    var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>();
                    Assert.IsTrue(clips.Any(c => c.name.Contains("Idle")), $"{name}: Idle AnimationClip missing.");
                }
            }
        }
    }
}
