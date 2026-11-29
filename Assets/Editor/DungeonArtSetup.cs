using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// Sequence 3: imports the Castle Ruins dungeon art (PNG sheets exported from ArtSource/Dungeon/*.aseprite),
// builds Tiles/clips, and assembles the separate test scene Assets/Scenes/DungeonArtTest.unity.
// Production scenes, prefabs and gameplay scripts are not touched.
public static class DungeonArtSetup
{
    private const string ArtDir = "Assets/Art/Sprites/Dungeon";
    private const string DataPath = ArtDir + "/dungeon_unity.json";
    private const string TileDir = "Assets/Art/Tilemaps/Dungeon";
    private const string AnimDir = "Assets/Art/Animations/Dungeon";
    private const string TestScene = "Assets/Scenes/DungeonArtTest.unity";
    private const string SourceScene = "Assets/Scenes/GameScene.unity";
    private const string YSortRenderer = "Assets/Settings/Renderer2D_YSort.asset";
    private const string ShotDir = "docs/art/sequence3/screenshots";
    public const int PPU = 16;
    // Castle Ruins look: cool dim ambient, warm/arcane pools carry the room (tuned on the Sequence 3 captures; confirm on device)
    public const float AmbientIntensity = 0.6f;
    public const float LightBoost = 1.8f;
    public static readonly string[] LayersBelowDefault = { "Void", "Ground", "GroundDecor", "Shadows", "WallsBack" };
    public static readonly string[] LayersAboveDefault = { "Foreground", "FX", "Atmosphere" };

    // ---------------------------------------------------------------- data (JsonUtility shapes)
    [Serializable] public class Entry { public string name, kind, layer, tileCollider, shadow, lightColor; public int x, y, w, h, order, colW, colH, frames; public float px, py, lightIntensity, lightRadius, lightY; public bool emissive; public int[] frameMs; }
    [Serializable] public class Sheet { public string name, dir; public int frames, frameWidth; public Entry[] entries; }   // dir: optional Unity folder (region sheets)
    [Serializable] public class Cell { public int x, y; public string t; }
    [Serializable] public class TileLayer { public string name; public Cell[] cells; }
    [Serializable] public class Prop { public string name; public float x, y; }
    [Serializable] public class Room { public string name; public int x0, y0, x1, y1; }
    [Serializable] public class Data { public Sheet[] sheets; public TileLayer[] tilemaps; public Prop[] props; public Room[] rooms; public float spawnX, spawnY; }

    public static Data Load() => JsonUtility.FromJson<Data>(File.ReadAllText(DataPath));
    private static bool IsTileSheet(Sheet s) => s.entries.Length > 0 && s.entries.All(e => e.kind == "tile");
    public static string SheetPath(Sheet s, bool glow = false) => $"{(string.IsNullOrEmpty(s.dir) ? ArtDir : s.dir)}/{s.name}{(glow ? "_Glow" : "")}.png";

    // ---------------------------------------------------------------- 1. sprites, tiles, clips
    [MenuItem("Eternal Echoes/Dungeon Art/1 Import Sprites And Tiles")]
    public static void ImportAll()
    {
        var data = Load();
        foreach (var sheet in data.sheets)
        {
            SliceTexture(SheetPath(sheet), sheet, glow: false);
            string glowPath = SheetPath(sheet, glow: true);
            if (File.Exists(glowPath)) SliceTexture(glowPath, sheet, glow: true);
        }
        AssetDatabase.Refresh();
        Directory.CreateDirectory(TileDir);
        Directory.CreateDirectory(AnimDir);
        foreach (var sheet in data.sheets)
        {
            var sprites = SpritesAt(SheetPath(sheet));
            var glows = SpritesAt(SheetPath(sheet, glow: true));
            foreach (var e in sheet.entries)
            {
                if (e.kind == "tile")
                {
                    MakeTile(e.name, sprites[e.name], e.tileCollider == "grid" ? Tile.ColliderType.Grid : Tile.ColliderType.None);
                    if (e.emissive) MakeTile(e.name + "__E", glows[e.name + "__E"], Tile.ColliderType.None);
                }
                else if (e.kind == "anim") MakeClip(e, sprites, glows);
            }
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[DungeonArtSetup] Import completed.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void SliceTexture(string path, Sheet sheet, bool glow)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = PPU;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = IsTileSheet(sheet) ? SpriteMeshType.FullRect : SpriteMeshType.Tight; // full rect: no seams between tiles
        settings.spriteGenerateFallbackPhysicsShape = false;
        importer.SetTextureSettings(settings);
        importer.GetSourceTextureWidthAndHeight(out int texW, out int texH);

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dp = factory.GetSpriteEditorDataProviderFromObject(importer);
        dp.InitSpriteEditorDataProvider();
        var existing = dp.GetSpriteRects().ToDictionary(r => r.name, r => r.spriteID);   // keep IDs stable across re-imports
        var rects = new List<SpriteRect>();
        void Add(string name, int x, int y, int w, int h, Vector2 pivot)
        {
            rects.Add(new SpriteRect
            {
                name = name,
                rect = new Rect(x, texH - y - h, w, h),
                alignment = SpriteAlignment.Custom,
                pivot = pivot,
                spriteID = existing.TryGetValue(name, out var id) ? id : GUID.Generate()
            });
        }
        foreach (var e in sheet.entries)
        {
            if (glow && !e.emissive) continue;
            Vector2 pivot = e.kind == "tile" ? new Vector2(0.5f, 0.5f) : new Vector2(e.px / e.w, e.py / e.h);
            string name = glow ? e.name + "__E" : e.name;
            if (e.kind == "anim")
                for (int f = 0; f < e.frames; f++) Add($"{name}_{f}", f * sheet.frameWidth + e.x, e.y, e.w, e.h, pivot);
            else Add(name, e.x, e.y, e.w, e.h, pivot);
        }
        dp.SetSpriteRects(rects.ToArray());
        dp.GetDataProvider<ISpriteNameFileIdDataProvider>()
          ?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        dp.Apply();
        importer.SaveAndReimport();
    }

    public static Dictionary<string, Sprite> SpritesAt(string path) =>
        AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToDictionary(s => s.name, s => s);

    private static void MakeTile(string name, Sprite sprite, Tile.ColliderType collider)
    {
        string path = $"{TileDir}/{name}.asset";
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null) { tile = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(tile, path); }
        tile.sprite = sprite;
        tile.colliderType = collider;
        EditorUtility.SetDirty(tile);
    }

    private static readonly HashSet<string> UnlitAnims = new HashSet<string> { "Anim_Torch", "Anim_Brazier", "Anim_Candles", "Anim_Candelabra", "Anim_EnergyOrb", "Anim_PortalSwirl" };
    private static readonly HashSet<string> OneShotClips = new HashSet<string> { "Portal_Activate", "Portal_Deactivate" };

    private static void MakeClip(Entry e, Dictionary<string, Sprite> sprites, Dictionary<string, Sprite> glows)
    {
        string clipPath = $"{AnimDir}/{e.name}.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, clipPath); }
        clip.frameRate = 60;
        var keys = new List<ObjectReferenceKeyframe>();
        float t = 0f;
        for (int f = 0; f < e.frames; f++)
        {
            keys.Add(new ObjectReferenceKeyframe { time = t, value = sprites[$"{e.name}_{f}"] });
            t += (e.frameMs != null && f < e.frameMs.Length ? e.frameMs[f] : 120) / 1000f;
        }
        bool oneShot = OneShotClips.Contains(e.name);
        // loops close on frame 0; one-shots hold their last frame
        keys.Add(new ObjectReferenceKeyframe { time = t, value = sprites[oneShot ? $"{e.name}_{e.frames - 1}" : $"{e.name}_0"] });
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys.ToArray());
        if (e.emissive && glows != null && glows.ContainsKey($"{e.name}__E_0"))
        {
            // the unlit "Glow" child animates in lock-step with the lit base sprite
            var gkeys = keys.Select((k, i) => new ObjectReferenceKeyframe
            {
                time = k.time,
                value = glows[$"{e.name}__E_{(i < e.frames ? i : (oneShot ? e.frames - 1 : 0))}"]
            }).ToArray();
            AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("Glow", typeof(SpriteRenderer), "m_Sprite"), gkeys);
        }
        var s = AnimationUtility.GetAnimationClipSettings(clip);
        s.loopTime = !oneShot;
        AnimationUtility.SetAnimationClipSettings(clip, s);
        if (e.name.StartsWith("Portal_")) { EditorUtility.SetDirty(clip); return; }   // the portal gets one state machine (DungeonAtmosphere)
        string ctrlPath = $"{AnimDir}/{e.name}.controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath) == null)
            AnimatorController.CreateAnimatorControllerAtPathWithClip(ctrlPath, clip);
        EditorUtility.SetDirty(clip);
    }

    // ---------------------------------------------------------------- 2. sorting layers + Y-sort renderer (additive)
    public static void EnsureSortingLayers()
    {
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tagManager.FindProperty("m_SortingLayers");
        bool Has(string n) { for (int i = 0; i < layers.arraySize; i++) if (layers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == n) return true; return false; }
        int IndexOf(string n) { for (int i = 0; i < layers.arraySize; i++) if (layers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == n) return i; return -1; }
        void Insert(string n, int at)
        {
            layers.InsertArrayElementAtIndex(at);
            var el = layers.GetArrayElementAtIndex(at);
            el.FindPropertyRelative("name").stringValue = n;
            el.FindPropertyRelative("uniqueID").intValue = (n.GetHashCode() & 0x7fffffff) | 0x10000;
            el.FindPropertyRelative("locked").boolValue = false;
        }
        foreach (var n in LayersBelowDefault) if (!Has(n)) Insert(n, IndexOf("Default"));
        int after = IndexOf("Default") + 1;
        foreach (var n in LayersAboveDefault) if (!Has(n)) Insert(n, after++);
        tagManager.ApplyModifiedProperties();
    }

    public static int EnsureYSortRenderer()
    {
        if (!File.Exists(YSortRenderer)) AssetDatabase.CopyAsset("Assets/Settings/Renderer2D.asset", YSortRenderer);
        var rendererAsset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(YSortRenderer);
        var so = new SerializedObject(rendererAsset);
        so.FindProperty("m_TransparencySortMode").intValue = (int)TransparencySortMode.CustomAxis;
        so.FindProperty("m_TransparencySortAxis").vector3Value = new Vector3(0f, 1f, 0f);
        so.ApplyModifiedProperties();
        var urp = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/Settings/UniversalRP.asset");
        var uso = new SerializedObject(urp);
        var list = uso.FindProperty("m_RendererDataList");
        for (int i = 0; i < list.arraySize; i++)
            if (list.GetArrayElementAtIndex(i).objectReferenceValue == rendererAsset) return i;
        list.InsertArrayElementAtIndex(list.arraySize);
        list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = rendererAsset;
        uso.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
        return list.arraySize - 1;
    }

    private static void ApplyToAllSortingLayers(Light2D light)
    {
        var so = new SerializedObject(light);
        var arr = so.FindProperty("m_ApplyToSortingLayers");
        var all = SortingLayer.layers;
        arr.arraySize = all.Length;
        for (int i = 0; i < all.Length; i++) arr.GetArrayElementAtIndex(i).intValue = all[i].id;
        so.ApplyModifiedProperties();
    }

    // ---------------------------------------------------------------- 3. test scene
    [MenuItem("Eternal Echoes/Dungeon Art/2 Build Test Scene")]
    public static void BuildTestScene()
    {
        EnsureSortingLayers();
        int rendererIndex = EnsureYSortRenderer();
        var data = Load();
        if (File.Exists(TestScene)) AssetDatabase.DeleteAsset(TestScene);
        AssetDatabase.CopyAsset(SourceScene, TestScene);
        var scene = EditorSceneManager.OpenScene(TestScene, OpenSceneMode.Single);
        foreach (var go in scene.GetRootGameObjects().Where(g => g.name == "Room")) UnityEngine.Object.DestroyImmediate(go);
        int lights = PaintLayout(data, data);
        foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            cam.GetUniversalAdditionalCameraData().SetRenderer(rendererIndex);
            cam.backgroundColor = VoidColor;
            EditorUtility.SetDirty(cam);
        }
        var player = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "Player");
        if (player != null)
        {
            player.transform.position = new Vector3(data.spawnX, -data.spawnY, 0f);
            var cam = UnityEngine.Object.FindFirstObjectByType<Camera>();
            if (cam != null) cam.transform.position = new Vector3(data.spawnX, -data.spawnY, cam.transform.position.z);
        }
        var enemies = scene.GetRootGameObjects().Where(g => g.name.StartsWith("SkeletonSentinel")).OrderBy(g => g.name).ToArray();
        for (int i = 0; i < enemies.Length; i++)
        {
            var room = data.rooms.First(r => r.name == (i % 2 == 0 ? "B" : "D"));   // one sentinel per combat room, never stacked
            enemies[i].transform.position = new Vector3((room.x0 + room.x1) / 2f + 0.5f, -(room.y1 - 2.5f), 0f);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[DungeonArtSetup] Test scene built: {data.props.Length} props, {lights} prop lights, renderer index {rendererIndex}.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    // ---------------------------------------------------------------- 3b. production: GameScene arena (M10.2)
    private const string ArenaPath = ArtDir + "/dungeon_arena.json";
    public static readonly Color VoidColor = new Color32(0x12, 0x0c, 0x1c, 0xff);

    [MenuItem("Eternal Echoes/Dungeon Art/4 Paint GameScene Arena")]
    public static void PaintGameSceneArena()
    {
        EnsureSortingLayers();
        MakeYSortDefault();
        ApplyPivotSorting();
        var data = Load();
        var arena = JsonUtility.FromJson<Data>(File.ReadAllText(ArenaPath));
        var scene = EditorSceneManager.OpenScene(SourceScene, OpenSceneMode.Single);
        foreach (var go in scene.GetRootGameObjects().Where(g => g.name == "Room" || g.name == "DungeonArt")) UnityEngine.Object.DestroyImmediate(go);
        int lights = PaintLayout(data, arena);
        foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            cam.GetUniversalAdditionalCameraData().SetRenderer(-1);   // URP default = Y-sort renderer
            cam.backgroundColor = VoidColor;
            EditorUtility.SetDirty(cam);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[DungeonArtSetup] GameScene arena painted: {arena.props.Length} props, {lights} prop lights.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    /// <summary>URP default renderer becomes the Y-sort copy, so every scene sorts Default-layer sprites by pivot Y.</summary>
    public static void MakeYSortDefault()
    {
        int index = EnsureYSortRenderer();
        var uso = new SerializedObject(AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/Settings/UniversalRP.asset"));
        uso.FindProperty("m_DefaultRendererIndex").intValue = index;
        uso.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }

    /// <summary>
    /// Characters, enemies and hub sprites sort by pivot (feet + 8px), matching the dungeon props.
    /// Prefab setup scripts do not set this; re-run this step after re-running them (guarded by DungeonArenaTests).
    /// </summary>
    public static void ApplyPivotSorting()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var root = PrefabUtility.LoadPrefabContents(path);
            var renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
            if (renderers.Any(r => r.spriteSortPoint != SpriteSortPoint.Pivot))
            {
                foreach (var r in renderers) r.spriteSortPoint = SpriteSortPoint.Pivot;
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            PrefabUtility.UnloadPrefabContents(root);
        }
        var hub = EditorSceneManager.OpenScene("Assets/Scenes/LastHavenHub.unity", OpenSceneMode.Single);
        foreach (var r in hub.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SpriteRenderer>(true))) r.spriteSortPoint = SpriteSortPoint.Pivot;
        EditorSceneManager.MarkSceneDirty(hub);
        EditorSceneManager.SaveScene(hub);
    }

    /// <summary>Paints a room layout (tilemaps + props) under a new "DungeonArt" root in the open scene. Returns the prop light count.</summary>
    public static int PaintLayout(Data data, Data layout)
    {
        var unlit = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        var sprites = new Dictionary<string, Sprite>();
        var entries = new Dictionary<string, Entry>();
        foreach (var sheet in data.sheets)
        {
            foreach (var kv in SpritesAt(SheetPath(sheet))) sprites[kv.Key] = kv.Value;
            foreach (var kv in SpritesAt(SheetPath(sheet, glow: true))) sprites[kv.Key] = kv.Value;
            foreach (var e in sheet.entries) entries[e.name] = e;
        }

        var root = new GameObject("DungeonArt", typeof(Grid)).transform;
        Tilemap NewMap(string name, string layer, int order, bool collide = false, bool glow = false)
        {
            var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
            go.transform.SetParent(root, false);
            var r = go.GetComponent<TilemapRenderer>();
            r.sortingLayerName = layer; r.sortingOrder = order;
            if (glow && unlit != null) r.sharedMaterial = unlit;
            if (collide)
            {
                var body = go.AddComponent<Rigidbody2D>(); body.bodyType = RigidbodyType2D.Static;
                var tc = go.AddComponent<TilemapCollider2D>(); tc.compositeOperation = Collider2D.CompositeOperation.Merge;
                go.AddComponent<CompositeCollider2D>().geometryType = CompositeCollider2D.GeometryType.Polygons;
            }
            return go.GetComponent<Tilemap>();
        }
        var maps = new Dictionary<string, Tilemap>
        {
            ["Void"] = NewMap("Void", "Void", 0),
            ["Ground"] = NewMap("Ground", "Ground", 0),
            ["GroundAO"] = NewMap("GroundAO", "GroundDecor", 0),
            ["GroundDecor"] = NewMap("GroundDecor", "GroundDecor", 1),
            ["WallsBack"] = NewMap("WallsBack", "WallsBack", 0, collide: true),
            ["WallsFront"] = NewMap("WallsFront", "Foreground", 0, collide: true),
        };
        var glowMaps = new Dictionary<string, Tilemap>
        {
            ["Ground"] = NewMap("GroundGlow", "Ground", 5, glow: true),
            ["GroundDecor"] = NewMap("DecorGlow", "GroundDecor", 5, glow: true),
            ["WallsBack"] = NewMap("WallsGlow", "WallsBack", 1, glow: true),
        };
        foreach (var layer in layout.tilemaps)
        {
            var map = maps[layer.name];
            var pos = new List<Vector3Int>(); var tiles = new List<TileBase>();
            var gpos = new List<Vector3Int>(); var gtiles = new List<TileBase>();
            foreach (var c in layer.cells)
            {
                var cell = new Vector3Int(c.x, -c.y - 1, 0);   // data rows grow downward
                pos.Add(cell); tiles.Add(AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/{c.t}.asset"));
                if (glowMaps.ContainsKey(layer.name) && entries.TryGetValue(c.t, out var te) && te.emissive)
                { gpos.Add(cell); gtiles.Add(AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/{c.t}__E.asset")); }
            }
            map.SetTiles(pos.ToArray(), tiles.ToArray());
            if (gpos.Count > 0) glowMaps[layer.name].SetTiles(gpos.ToArray(), gtiles.ToArray());
        }
        // TilemapCollider2D processes tile changes lazily; the composite serializes whatever geometry it has when the
        // scene is saved. Without this the saved walls carry empty geometry and block nothing at runtime.
        foreach (var map in maps.Values)
        {
            if (!map.TryGetComponent(out TilemapCollider2D tc)) continue;
            tc.ProcessTilemapChanges();
            map.GetComponent<CompositeCollider2D>().GenerateGeometry();
        }

        var propsRoot = new GameObject("Props").transform; propsRoot.SetParent(root, false);
        int lights = 0;
        foreach (var p in layout.props)
        {
            var e = entries[p.name];
            var go = new GameObject(p.name);
            go.transform.SetParent(propsRoot, false);
            go.transform.position = new Vector3(p.x, -p.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprites[e.kind == "anim" ? e.name + "_0" : e.name];
            sr.sortingLayerName = e.layer; sr.sortingOrder = e.order;
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            float bottom = -e.py / PPU;
            if (e.kind == "anim")
            {
                if (unlit != null && UnlitAnims.Contains(e.name)) sr.sharedMaterial = unlit;   // flames and magic emit their own light
                go.AddComponent<Animator>().runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>($"{AnimDir}/{e.name}.controller");
            }
            if (e.emissive && sprites.TryGetValue(e.kind == "anim" ? e.name + "__E_0" : e.name + "__E", out var glowSprite))
            {
                var g = new GameObject("Glow", typeof(SpriteRenderer)); g.transform.SetParent(go.transform, false);
                var gsr = g.GetComponent<SpriteRenderer>(); gsr.sprite = glowSprite;
                gsr.sortingLayerName = e.layer; gsr.sortingOrder = e.order + 1; gsr.spriteSortPoint = SpriteSortPoint.Pivot;
                if (unlit != null) gsr.sharedMaterial = unlit;
            }
            if (e.colW > 0 && e.colH > 0)
            {
                var box = go.AddComponent<BoxCollider2D>();
                box.size = new Vector2(e.colW / (float)PPU, e.colH / (float)PPU);
                box.offset = new Vector2(0f, bottom + e.colH / (2f * PPU));
            }
            if (!string.IsNullOrEmpty(e.shadow) && sprites.TryGetValue(e.shadow, out var shadowSprite))
            {
                var s = new GameObject("Shadow", typeof(SpriteRenderer)); s.transform.SetParent(go.transform, false);
                s.transform.localPosition = new Vector3(0f, bottom + 2f / PPU, 0f);
                var ssr = s.GetComponent<SpriteRenderer>(); ssr.sprite = shadowSprite;
                ssr.sortingLayerName = "Shadows"; ssr.color = new Color(1f, 1f, 1f, 0.55f);
            }
            if (e.lightRadius > 0f && ColorUtility.TryParseHtmlString(e.lightColor, out var lc))
            {
                var l = new GameObject("Light", typeof(Light2D)); l.transform.SetParent(go.transform, false);
                l.transform.localPosition = new Vector3(0f, (e.lightY - e.py) / PPU, 0f);
                var light = l.GetComponent<Light2D>();
                light.lightType = Light2D.LightType.Point;
                light.color = lc; light.intensity = e.lightIntensity * LightBoost;
                light.pointLightOuterRadius = e.lightRadius; light.pointLightInnerRadius = e.lightRadius * 0.2f;
                light.falloffIntensity = 0.7f;
                light.shadowsEnabled = false;   // only torches/braziers cast shadows (DungeonAtmosphere enables them)
                ApplyToAllSortingLayers(light);
                lights++;
            }
        }

        foreach (var light in UnityEngine.Object.FindObjectsByType<Light2D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            ApplyToAllSortingLayers(light);
            if (light.lightType == Light2D.LightType.Global) { light.intensity = AmbientIntensity; light.color = new Color(0.80f, 0.78f, 0.93f); } // #cdc6ec ambient (biome proposal)
            EditorUtility.SetDirty(light);
        }
        return lights;
    }

    // ---------------------------------------------------------------- 4. screenshots
    // Edit-mode batch renders skip Light2D point lights, so the capture runs inside play mode.
    private const string CaptureKey = "DungeonArtSetup.CapturePending";

    [MenuItem("Eternal Echoes/Dungeon Art/3 Capture Screenshots (Play Mode)")]
    public static void CapturePlayMode()
    {
        // batch: -captureScene Assets/Scenes/GameScene.unity captures that scene instead of the test map
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-captureScene");
        EditorSceneManager.OpenScene(i >= 0 && i + 1 < args.Length ? args[i + 1] : TestScene, OpenSceneMode.Single);
        SessionState.SetBool(CaptureKey, true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void HookPlayModeCapture()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(CaptureKey, false)) return;
            int frames = 0;
            EditorApplication.CallbackFunction tick = null;
            tick = () =>
            {
                if (++frames < 30) return;   // let lights, animators and post-processing settle
                EditorApplication.update -= tick;
                SessionState.SetBool(CaptureKey, false);
                foreach (var follow in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).Where(m => m.GetType().Name == "PixelPerfectCameraFollow"))
                    follow.enabled = false;
                Capture(exitWhenDone: false);
                EditorApplication.ExitPlaymode();
                if (Application.isBatchMode) EditorApplication.Exit(0);
            };
            EditorApplication.update += tick;
        };
    }

    [MenuItem("Eternal Echoes/Dungeon Art/3b Capture Screenshots (Edit Mode, no point lights)")]
    public static void CaptureEditMode() => Capture(exitWhenDone: true);

    public static void Capture(bool exitWhenDone)
    {
        var data = Load();
        if (!Application.isPlaying && UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != TestScene)
            EditorSceneManager.OpenScene(TestScene, OpenSceneMode.Single);
        var cam = UnityEngine.Object.FindFirstObjectByType<Camera>();
        var ppc = cam.GetComponent<UnityEngine.Rendering.Universal.PixelPerfectCamera>();
        if (ppc != null) ppc.enabled = false;
        Directory.CreateDirectory(ShotDir);
        string active = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
        if (active != TestScene)
        {
            // production scenes: the whole room plus a gameplay-sized view around the player
            string tag = Path.GetFileNameWithoutExtension(active);
            var player = GameObject.Find("Player");
            Vector2 p = player != null ? (Vector2)player.transform.position : Vector2.zero;
            if (active == SourceScene)
            {
                var a = JsonUtility.FromJson<Data>(File.ReadAllText(ArenaPath)).rooms[0];
                int wT = a.x1 - a.x0 + 3, hT = a.y1 - a.y0 + 7;
                Shoot(cam, new Vector2((a.x0 - 1 + a.x1 + 2) / 2f, -((a.y0 - 5) + (a.y1 + 2)) / 2f), wT * PPU, hT * PPU, 3, $"{ShotDir}/{tag}_Full.png");
            }
            else Shoot(cam, p, 30 * PPU, 18 * PPU, 3, $"{ShotDir}/{tag}_Full.png");
            Shoot(cam, p + new Vector2(2f, 0.5f), 320, 180, 4, $"{ShotDir}/{tag}_Gameplay.png");
            if (ppc != null) ppc.enabled = true;
            Debug.Log("[DungeonArtSetup] Screenshots written to " + ShotDir);
            if (exitWhenDone && Application.isBatchMode) EditorApplication.Exit(0);
            return;
        }
        foreach (var r in data.rooms)
        {
            int wTiles = r.x1 - r.x0 + 3, hTiles = r.y1 - r.y0 + 7;
            Shoot(cam, new Vector2((r.x0 - 1 + r.x1 + 2) / 2f, -((r.y0 - 5) + (r.y1 + 2)) / 2f), wTiles * PPU, hTiles * PPU, 3, $"{ShotDir}/Room_{r.name}.png");
        }
        Shoot(cam, new Vector2(data.spawnX + 4f, -data.spawnY + 1f), 320, 180, 4, $"{ShotDir}/Gameplay_RoomA.png");
        var b = data.rooms.First(x => x.name == "B");
        Shoot(cam, new Vector2((b.x0 + b.x1) / 2f + 1f, -(b.y1 - 4f)), 320, 180, 4, $"{ShotDir}/Gameplay_RoomB.png");
        if (ppc != null) ppc.enabled = true;
        Debug.Log("[DungeonArtSetup] Screenshots written to " + ShotDir);
        if (exitWhenDone && Application.isBatchMode) EditorApplication.Exit(0);
    }

    public static void Shoot(Camera cam, Vector2 center, int w, int h, int scale, string path)
    {
        cam.transform.position = new Vector3(center.x, center.y, cam.transform.position.z);
        cam.orthographic = true;
        cam.orthographicSize = h / (2f * PPU);
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { filterMode = FilterMode.Point };
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
        cam.targetTexture = null; RenderTexture.active = null;
        var big = new Texture2D(w * scale, h * scale, TextureFormat.RGBA32, false);
        var src = tex.GetPixels32(); var dst = new Color32[w * scale * h * scale];
        for (int y = 0; y < h * scale; y++)
            for (int x = 0; x < w * scale; x++) dst[y * w * scale + x] = src[(y / scale) * w + x / scale];
        big.SetPixels32(dst); big.Apply();
        File.WriteAllBytes(path, big.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex); UnityEngine.Object.DestroyImmediate(big); rt.Release();
    }
}
