using UnityEditor;
using UnityEngine;

public class PixelArtPostprocessor : AssetPostprocessor
{
    public const int DefaultPixelsPerUnit = 16;

    private void OnPreprocessTexture()
    {
        // Only apply to assets inside the Assets/ project hierarchy, excluding Editor/ folders
        if (!assetPath.StartsWith("Assets/")) return;
        if (assetPath.Contains("/Editor/")) return;

        TextureImporter textureImporter = (TextureImporter)assetImporter;
        textureImporter.textureType = TextureImporterType.Sprite;
        textureImporter.spritePixelsPerUnit = DefaultPixelsPerUnit;
        textureImporter.filterMode = FilterMode.Point;
        textureImporter.textureCompression = TextureImporterCompression.Uncompressed;
        textureImporter.mipmapEnabled = false;
        textureImporter.alphaIsTransparency = true;
    }
}
