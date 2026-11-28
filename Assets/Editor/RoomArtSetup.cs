using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// M9.4: paints a walled room (floor + 2-high back wall + ledge border) with props and warm 2D lights
// into GameScene (castle) and LastHavenHub (haven). HD-2D mood comes from a dim global light (DEC-005).
public static class RoomArtSetup
{
    private const string EnvDir = "Assets/Art/Sprites/Environment";
    private const string TileDir = "Assets/Art/Tilemaps";
    private const string AnimDir = "Assets/Art/Animations/Environment";
    private const string RoomName = "Room";
    private const string VolumeName = "HD2D Volume";
    private const string ProfilePath = "Assets/Settings/HD2DVolumeProfile.asset";
    private static readonly Color Torchlight = new Color(1f, 0.68f, 0.35f);

    private struct TileSet
    {
        public TileBase[] Floor, Face;
        public TileBase Cap;
    }

    [MenuItem("Eternal Echoes/Setup/Paint Rooms")]
    public static void Execute()
    {
        LoadTiles("SanctumTiles"); // ponytail: no runtime area theming yet (TASK-003); tiles ready for it

        PaintScene("Assets/Scenes/GameScene.unity", "CastleTiles", 26, 16, 0.45f, (room, half, top) =>
        {
            for (int x = -9; x <= 9; x += 6) AddProp(room, "Torch", new Vector2(x + 0.5f, top - 1.4f), -5, light: true);
            foreach (int x in new[] { -6, 6 }) AddProp(room, "Banner", new Vector2(x + 0.5f, top - 1.5f), -6);
            foreach (var p in new[] { new Vector2(-half.x + 2f, -half.y + 2f), new Vector2(half.x - 2f, -half.y + 2f), new Vector2(-half.x + 2f, 2f) })
                AddProp(room, "Crate", p, 0);
        });

        PaintScene("Assets/Scenes/LastHavenHub.unity", "HavenTiles", 28, 16, 0.55f, (room, half, top) =>
        {
            foreach (var p in new[] { new Vector2(-8f, 2.5f), new Vector2(8f, 2.5f), new Vector2(-8f, -4f), new Vector2(8f, -4f) })
                AddProp(room, "Lantern", p, 0, light: true);
            foreach (var p in new[] { new Vector2(-half.x + 2f, -half.y + 2f), new Vector2(half.x - 2f, 3f) })
                AddProp(room, "Crate", p, 0);
        });

        AssetDatabase.SaveAssets();
        Debug.Log("[RoomArtSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static TileSet LoadTiles(string set)
    {
        string path = $"{EnvDir}/{set}.aseprite";
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        if (!Directory.Exists($"{TileDir}/{set}")) Directory.CreateDirectory($"{TileDir}/{set}");
        var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().ToArray();
        TileBase[] Tiles(string tag)
        {
            var clip = clips.First(c => c.name == tag);
            var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).First(b => b.propertyName == "m_Sprite");
            return AnimationUtility.GetObjectReferenceCurve(clip, binding)
                .Select(k => (Sprite)k.value).Distinct()
                .Select((sprite, i) => (TileBase)MakeTile($"{TileDir}/{set}/{set}_{tag}{i}.asset", sprite)).ToArray();
        }
        return new TileSet { Floor = Tiles("Floor"), Face = Tiles("WallFace"), Cap = Tiles("WallCap")[0] };
    }

    private static Tile MakeTile(string path, Sprite sprite)
    {
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, path);
        }
        tile.sprite = sprite;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    private static void PaintScene(string scenePath, string tileSet, int width, int height, float ambient,
        System.Action<Transform, Vector2, int> props)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        foreach (var old in scene.GetRootGameObjects().Where(g => g.name == RoomName)) Object.DestroyImmediate(old);
        var tiles = LoadTiles(tileSet); // after OpenScene: a Single-mode open unloads tiles loaded earlier

        var room = new GameObject(RoomName, typeof(Grid)).transform;
        var floor = NewTilemap(room, "Floor", -20);
        var walls = NewTilemap(room, "Walls", -10);
        walls.gameObject.AddComponent<TilemapCollider2D>();

        int xMin = -width / 2, xMax = xMin + width - 1, yMin = -height / 2, yMax = yMin + height - 1;
        var rnd = new System.Random(scenePath.Length);
        for (int y = yMin; y <= yMax; y++)
        for (int x = xMin; x <= xMax; x++)
        {
            var cell = new Vector3Int(x, y, 0);
            bool border = x == xMin || x == xMax || y == yMin || y == yMax;
            if (border) walls.SetTile(cell, tiles.Cap);
            else if (y >= yMax - 2) walls.SetTile(cell, tiles.Face[yMax - 1 - y]); // two-high back wall
            else floor.SetTile(cell, tiles.Floor[rnd.NextDouble() < 0.05 ? 3 : rnd.Next(3)]);
        }

        props(room, new Vector2(width / 2f, height / 2f), yMax);

        var global = Object.FindObjectsByType<Light2D>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .FirstOrDefault(l => l.lightType == Light2D.LightType.Global);
        if (global != null)
        {
            global.intensity = ambient;
            global.color = new Color(0.78f, 0.72f, 1f); // cool night, so torchlight reads warm
            EditorUtility.SetDirty(global);
        }

        AddPostProcessing(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // Soft bloom on torches/magic + a violet vignette. Kept cheap for mobile: half-res, no high-quality filtering.
    private static void AddPostProcessing(UnityEngine.SceneManagement.Scene scene)
    {
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, ProfilePath);
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(0.85f);
            bloom.intensity.Override(0.7f);
            bloom.scatter.Override(0.6f);
            bloom.highQualityFiltering.Override(false);
            bloom.downscale.Override(BloomDownscaleMode.Half);
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.32f);
            vignette.smoothness.Override(0.45f);
            vignette.color.Override(new Color(0.07f, 0.05f, 0.11f));
            foreach (var c in profile.components) AssetDatabase.AddObjectToAsset(c, profile);
            EditorUtility.SetDirty(profile);
        }

        foreach (var old in scene.GetRootGameObjects().Where(g => g.name == VolumeName)) Object.DestroyImmediate(old);
        var volume = new GameObject(VolumeName, typeof(Volume)).GetComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = profile;

        foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            EditorUtility.SetDirty(cam);
        }
    }

    private static Tilemap NewTilemap(Transform parent, string name, int order)
    {
        var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
        go.transform.SetParent(parent, false);
        go.GetComponent<TilemapRenderer>().sortingOrder = order;
        return go.GetComponent<Tilemap>();
    }

    private static void AddProp(Transform room, string prop, Vector2 position, int order, bool light = false)
    {
        string path = $"{EnvDir}/{prop}.aseprite";
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var go = new GameObject(prop, typeof(SpriteRenderer));
        go.transform.SetParent(room, false);
        go.transform.localPosition = position;
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(s => s.name).First();
        sr.sortingOrder = order;

        if (AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Count() > 1)
            AsepriteAnimation.Animate(go, path, prop, AnimDir); // animated props (torch flicker)

        if (!light) return;
        var l = new GameObject("Light", typeof(Light2D)).GetComponent<Light2D>();
        l.transform.SetParent(go.transform, false);
        l.lightType = Light2D.LightType.Point;
        l.color = Torchlight;
        l.intensity = 1.1f;
        l.pointLightOuterRadius = 4.5f;
        l.pointLightInnerRadius = 0.5f;
    }
}
