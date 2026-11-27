using UnityEditor;
using UnityEngine;

public static class VerifyPixelArtImport
{
    public static void Execute()
    {
        string path = "Assets/Art/Sprites/test_pixel_sprite.png";
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("[VerifyPixelArt] TextureImporter not found for " + path);
            EditorApplication.Exit(1);
            return;
        }

        bool pass = true;
        if (importer.filterMode != FilterMode.Point)
        {
            Debug.LogError($"[VerifyPixelArt] Expected Point filter, got {importer.filterMode}");
            pass = false;
        }
        if (importer.spritePixelsPerUnit != 16)
        {
            Debug.LogError($"[VerifyPixelArt] Expected 16 PPU, got {importer.spritePixelsPerUnit}");
            pass = false;
        }
        if (importer.textureCompression != TextureImporterCompression.Uncompressed)
        {
            Debug.LogError($"[VerifyPixelArt] Expected Uncompressed, got {importer.textureCompression}");
            pass = false;
        }
        if (importer.mipmapEnabled != false)
        {
            Debug.LogError("[VerifyPixelArt] Expected mipmapEnabled = false");
            pass = false;
        }

        if (!pass)
        {
            EditorApplication.Exit(1);
        }
        else
        {
            Debug.Log("[VerifyPixelArt] ALL SPRITE IMPORT CHECKS PASSED!");
            EditorApplication.Exit(0);
        }
    }
}
