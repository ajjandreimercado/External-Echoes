using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace EternalEchoes.Tests.EditMode
{
    public class PlaceholderFreeTests
    {
        // M9 done-when: no *Placeholder.png exists or is referenced by a setup script.
        [Test]
        public void NoPlaceholderArtRemains()
        {
            var textures = AssetDatabase.FindAssets("Placeholder t:Texture2D", new[] { "Assets" })
                .Select(AssetDatabase.GUIDToAssetPath).ToArray();
            CollectionAssert.IsEmpty(textures, "placeholder textures");

            var scripts = Directory.GetFiles("Assets/Editor", "*.cs", SearchOption.AllDirectories)
                .Where(f => File.ReadAllText(f).Contains("Placeholder.png")).ToArray();
            CollectionAssert.IsEmpty(scripts, "setup scripts referencing placeholders");
        }
    }
}
