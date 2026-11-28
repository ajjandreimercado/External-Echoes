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
    }
}
