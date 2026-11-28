using System.IO;
using UnityEditor;
using UnityEditor.U2D.Aseprite;
using UnityEngine;

// Art.md spec for .aseprite under Assets/Art/Sprites: 16 PPU, point filter, uncompressed,
// Characters/ and Enemies/: transform sits a quarter-canvas above the feet (feet are 2px above the canvas
// bottom), matching the old centred placeholders so existing foot colliders and spawn points stay correct.
public class AsepriteImportDefaults : AssetPostprocessor
{
    private const string SpritesRoot = "Assets/Art/Sprites/";
    private const int FeetOffsetPixels = 2;

    // ponytail: applies on import only; after changing these defaults, Reimport existing .aseprite files.
    private void OnPreprocessAsset()
    {
        if (!(assetImporter is AsepriteImporter importer) || !assetPath.StartsWith(SpritesRoot)) return;

        importer.spritePixelsPerUnit = PixelArtPostprocessor.DefaultPixelsPerUnit;
        importer.filterMode = FilterMode.Point;

        var platform = importer.GetImporterPlatformSettings(BuildTarget.NoTarget);
        if (platform.textureCompression != TextureImporterCompression.Uncompressed)
        {
            platform.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SetImporterPlatformSettings(platform);
        }

        if (assetPath.StartsWith(SpritesRoot + "Characters/") || assetPath.StartsWith(SpritesRoot + "Enemies/"))
        {
            // canvasSize is only known after import, so read the height from the .aseprite header.
            int canvasHeight = ReadCanvasHeight(assetPath);
            importer.pivotSpace = PivotSpaces.Canvas;
            importer.pivotAlignment = SpriteAlignment.Custom;
            importer.customPivotPosition = new Vector2(0.5f, 0.25f + FeetOffsetPixels / (float)canvasHeight);
        }
        else
        {
            importer.pivotAlignment = SpriteAlignment.Center; // items, effects, UI
        }
    }

    // Aseprite header: DWORD size, WORD magic, WORD frames, WORD width, WORD height (little-endian).
    private static int ReadCanvasHeight(string path)
    {
        using var reader = new BinaryReader(File.OpenRead(path));
        reader.BaseStream.Position = 10;
        return reader.ReadUInt16();
    }
}
