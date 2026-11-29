using System.Collections.Generic;
using System.Linq;
using EternalEchoes.Visual;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Sequence 4: atmosphere, lighting, ambient animation, particles, sorting groups and the ancient portal.
// Visual only: gameplay objects, colliders and scripts are left as they are (the hub portal keeps its trigger).
public static class DungeonAtmosphere
{
    private const string ArtDir = "Assets/Art/Sprites/Dungeon";
    private const string KingdomDir = "Assets/Art/Sprites/Kingdom";
    private const string CryptDir = "Assets/Art/Sprites/Crypt";
    private const string ForestDir = "Assets/Art/Sprites/Forest";
    private const string SanctumDir = "Assets/Art/Sprites/Sanctum";
    private const string ThroneDir = "Assets/Art/Sprites/Throne";
    private const string AnimDir = "Assets/Art/Animations/Dungeon";
    private const string PortalController = AnimDir + "/Portal_Ancient.controller";
    private const int PPU = 16;

    // budgets (documented in docs/art/sequence4): kept small for mobile
    public const int DustMax = 36, FogMax = 4, EmberMax = 8, SparkMax = 6, RuneMax = 8, PortalMax = 16;
    public const int FireflyMax = 40, LeafMax = 14, MiasmaMax = 8;   // exterior biomes (docs/art/sequence5)
    public const int SoulMax = 5;                                        // per soul brazier (Hollow Crypt)
    public const int IncenseMax = 5;                                     // violet smoke over the sunken altar

    private static Material _unlit;
    private static Material Unlit => _unlit != null ? _unlit : (_unlit = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat"));

    private static Dictionary<string, Sprite> _sprites;
    private static Dictionary<string, Sprite> Sprites()
    {
        if (_sprites != null) return _sprites;
        _sprites = new Dictionary<string, Sprite>();
        foreach (var path in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtDir, KingdomDir, CryptDir, ForestDir, SanctumDir, ThroneDir }).Select(AssetDatabase.GUIDToAssetPath))
            foreach (var kv in DungeonArtSetup.SpritesAt(path)) _sprites[kv.Key] = kv.Value;
        return _sprites;
    }

    [MenuItem("Eternal Echoes/Dungeon Art/5 Apply Atmosphere (GameScene, Test Scene, Hub Portal)")]
    public static void ApplyAll()
    {
        _sprites = null;
        BuildPortalController();
        foreach (var path in new[] { "Assets/Scenes/GameScene.unity", "Assets/Scenes/DungeonArtTest.unity" })
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            Apply(scene);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        UpgradeHubPortal();
        AssetDatabase.SaveAssets();
        Debug.Log("[DungeonAtmosphere] Atmosphere applied.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    // ---------------------------------------------------------------- per-scene pass
    public static void Apply(Scene scene)
    {
        var root = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "DungeonArt");
        if (root == null) return;
        var props = root.transform.Find("Props");
        var sprites = Sprites();
        bool biome = scene.path.Contains("/Biomes/");
        bool forest = biome && scene.name.StartsWith("Weeping");
        bool exterior = biome && (scene.name.StartsWith("Kingdom") || forest);

        foreach (Transform p in props.Cast<Transform>().ToArray())
        {
            string n = p.name;
            var light = p.Find("Light") != null ? p.Find("Light").GetComponent<Light2D>() : null;
            if (n == "Anim_Torch" || n == "Anim_Brazier" || n == "Column_Brazier")
            {
                Flicker(light, 0.14f, 6f);
                if (light != null) { light.shadowsEnabled = true; light.shadowIntensity = 0.55f; light.shadowSoftness = 0.35f; }
                if (n != "Anim_Torch") Particles("Embers", p, new Vector2(0f, LightY(p, light)), EmberSprites(sprites), Embers());
            }
            else if (n == "Anim_Candles" || n == "Anim_Candelabra" || n == "Desk" || n == "Skull_Sconce") Flicker(light, 0.08f, 8f);
            else if (n == "Crystal_Violet" || n == "Crystal_Cyan")
            {
                bool violet = n == "Crystal_Violet";
                Animate(p.gameObject, violet ? "Anim_CrystalViolet" : "Anim_CrystalCyan", sprites, lit: true);
                Pulse(light, 2.8f, 0.75f, 1.2f);
                Particles("Sparks", p, new Vector2(0f, 0.6f), new[] { sprites[violet ? "Spark_Violet" : "Spark_Cyan"] }, Sparks(violet ? new Color(0.6f, 0.37f, 0.84f) : new Color(0.32f, 0.78f, 0.88f)));
            }
            else if (n == "Crystal_Shards") Pulse(light, 2.2f, 0.7f, 1.2f);
            else if (n == "Altar" || n.StartsWith("Cursed_") || n == "Magic_Seal")
            {
                Pulse(light, 3.4f, 0.7f, 1.15f);
                Particles("Runes", p, new Vector2(0f, 0.5f), RuneSprites(sprites), Runes(0.6f, 3));
            }
            else if (n == "Banner_Crimson" || n == "Banner_Torn") Animate(p.gameObject, n == "Banner_Crimson" ? "Anim_BannerCrimson" : "Anim_BannerTorn", sprites, lit: true);
            else if (n.StartsWith("Pillar_") || n.StartsWith("Statue_") || n == "Bone_Pillar" || n == "Angel_Statue" || n.StartsWith("Cathedral_Pillar") || n == "Saint_Statue" || n.StartsWith("Marble_Column")) FootprintShadowCaster(p.gameObject);
            else if (n == "Shattered_Throne")
            {
                Pulse(light, 4.4f, 0.65f, 1.25f);
                Particles("VoidSparks", p, new Vector2(0f, 2.6f), new[] { sprites["Void_Spark"] }, Sparks(new Color(0.77f, 0.56f, 0.94f)));
            }
            else if (n == "Anim_FloatingShard") Pulse(light, 3.0f, 0.6f, 1.2f);
            else if (n == "Sunken_Altar")
            {
                Pulse(light, 3.8f, 0.7f, 1.2f);
                Particles("Incense", p, new Vector2(0f, 1.2f), new[] { sprites["Fog_Puff0"] }, Incense());
            }
            else if (n == "Font") Pulse(light, 3.0f, 0.75f, 1.15f);
            else if (n == "Anim_SoulBrazier")
            {
                Flicker(light, 0.12f, 5f);
                if (light != null) { light.shadowsEnabled = true; light.shadowIntensity = 0.55f; light.shadowSoftness = 0.35f; }
                Particles("Souls", p, new Vector2(0f, LightY(p, light)), new[] { sprites["Soul_Mote"] }, Souls());
            }
            else if (n == "Anim_SkullCandles") Flicker(light, 0.08f, 8f);
            else if (n == "Reliquary") Pulse(light, 3.2f, 0.7f, 1.2f);
            else if (n == "Lamp_Post" || n == "Lantern_Post") Flicker(light, 0.10f, 5f);
            else if (n == "Shrine_Wayside") Flicker(light, 0.08f, 8f);
            else if (n == "Tree_Twisted" || n == "Mushrooms_Glow" || n == "Anim_Wisp" || n == "Anim_VioletWisp" || n == "Glowcaps") Pulse(light, 3.6f, 0.65f, 1.15f);
            else if (n == "Standing_Stone" || n == "Weeping_Shrine" || n == "Tree_Hollow") Pulse(light, 4.2f, 0.6f, 1.2f);
            else if (n == "Portal_Arch")
            {
                var pos = p.position;
                foreach (Transform swirl in props.Cast<Transform>().Where(t => t.name == "Anim_PortalSwirl" && Vector2.Distance(t.position, pos) < 1f).ToArray())
                    Object.DestroyImmediate(swirl.gameObject);
                var portal = new GameObject("Portal_Ancient");
                portal.transform.SetParent(props, false);
                portal.transform.position = pos;
                var box = portal.AddComponent<BoxCollider2D>();               // same solid footprint as the old arch
                box.size = new Vector2(46f / PPU, 8f / PPU); box.offset = new Vector2(0f, -0.5f + 4f / PPU);
                BuildPortalVisual(portal, sprites);
                Object.DestroyImmediate(p.gameObject);
            }
        }
        GroupLitAndGlow(props);
        if (!biome) AddHanging(scene, props, sprites);

        var old = root.transform.Find("Atmosphere");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var atmo = new GameObject("Atmosphere").transform;
        atmo.SetParent(root.transform, false);
        var ground = root.GetComponentsInChildren<Tilemap>().First(m => m.name == "Ground");
        var bounds = WorldBounds(ground);
        if (exterior)
        {
            Particles("Fireflies", atmo, bounds.center, new[] { sprites["Firefly"], sprites["Firefly_Cyan"] }, Fireflies(bounds.size));
            Particles(forest ? "Petals" : "Leaves", atmo, bounds.center, new[] { sprites[forest ? "Petal" : "Leaf"] }, Leaves(bounds.size));
            var miasma = Miasma(bounds.size);
            if (forest) miasma.color = new Color(0.62f, 0.56f, 0.82f);   // lavender mist instead of green miasma
            Particles("Miasma", atmo, bounds.center, new[] { sprites["Fog_Puff0"] }, miasma);
        }
        else
        {
            Particles("Dust", atmo, bounds.center, new[] { sprites["Mote_Dust"] }, Dust(bounds.size));
            Particles("Fog", atmo, new Vector2(bounds.center.x, bounds.min.y + bounds.size.y * 0.3f), new[] { sprites["Fog_Puff0"] }, Fog(bounds.size));
        }

        var decorGlow = root.GetComponentsInChildren<Tilemap>().FirstOrDefault(m => m.name == "DecorGlow");
        if (biome && decorGlow != null && decorGlow.GetUsedTilesCount() > 0) GetOrAdd<GlowPulse>(decorGlow.gameObject).Configure(null, null, decorGlow, 3.6f, 0.5f, 1f);   // sigils, ghost bells
        var glow = root.GetComponentsInChildren<Tilemap>().FirstOrDefault(m => m.name == "GroundGlow");
        if (glow != null && glow.GetUsedTilesCount() > 0)
        {
            var pulse = GetOrAdd<GlowPulse>(glow.gameObject);
            pulse.Configure(null, null, glow, 3.2f, 0.55f, 1f);
            foreach (var center in MagicCircleCenters(ground))
                Particles("CircleRunes", atmo, center, RuneSprites(sprites), Runes(1.4f, RuneMax));
        }
        foreach (var gl in Object.FindObjectsByType<Light2D>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(l => l.lightType == Light2D.LightType.Global))
        {
            var pulse = GetOrAdd<GlowPulse>(gl);
            pulse.Configure(gl, null, null, 11f, 0.95f, 1.05f);   // slow ambient breathing, +-5%
        }
    }

    // Unity's fake-null objects defeat C# '??' on GetComponent, so get-or-add goes through TryGetComponent.
    private static T GetOrAdd<T>(Component c) where T : Component => c.TryGetComponent(out T t) ? t : c.gameObject.AddComponent<T>();
    private static T GetOrAdd<T>(GameObject g) where T : Component => g.TryGetComponent(out T t) ? t : g.AddComponent<T>();

    // ---------------------------------------------------------------- helpers: light, animation, shadows, sorting
    private static void Flicker(Light2D light, float amp, float speed)
    {
        if (light == null) return;
        var f = GetOrAdd<LightFlicker>(light);
        f.Configure(amp, speed);
    }

    private static void Pulse(Light2D light, float period, float min, float max)
    {
        if (light == null) return;
        var g = GetOrAdd<GlowPulse>(light);
        g.Configure(light, null, null, period, min, max);
    }

    private static float LightY(Transform p, Light2D light) => light != null ? light.transform.localPosition.y : 0.5f;

    private static void Animate(GameObject go, string clip, Dictionary<string, Sprite> sprites, bool lit)
    {
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = sprites[clip + "_0"];
        if (!lit) sr.sharedMaterial = Unlit;
        var glow = go.transform.Find("Glow");
        if (glow != null && sprites.TryGetValue(clip + "__E_0", out var g)) glow.GetComponent<SpriteRenderer>().sprite = g;
        var animator = GetOrAdd<Animator>(go);
        animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>($"{AnimDir}/{clip}.controller");
        go.name = clip;
    }

    /// <summary>Top-down shadows come from the ground footprint only (the collider box), never the full sprite.</summary>
    private static void FootprintShadowCaster(GameObject go)
    {
        var box = go.GetComponent<BoxCollider2D>();
        if (box == null || go.GetComponent<ShadowCaster2D>() != null) return;
        var caster = go.AddComponent<ShadowCaster2D>();
        var so = new SerializedObject(caster);
        Vector2 c = box.offset, h = box.size / 2f;
        var path = so.FindProperty("m_ShapePath");
        var pts = new[] { new Vector3(c.x - h.x, c.y - h.y), new Vector3(c.x + h.x, c.y - h.y), new Vector3(c.x + h.x, c.y + h.y), new Vector3(c.x - h.x, c.y + h.y) };
        path.arraySize = pts.Length;
        for (int i = 0; i < pts.Length; i++) path.GetArrayElementAtIndex(i).vector3Value = pts[i];
        so.FindProperty("m_ShapePathHash").intValue = 0;
        so.FindProperty("m_ShadowCastingSource").intValue = 1;   // ShapeEditor
        so.FindProperty("m_SelfShadows").boolValue = false;
        so.FindProperty("m_CastsShadows").boolValue = true;
        var layers = so.FindProperty("m_ApplyToSortingLayers");   // shadows fall on the floor, not on characters or walls
        var ids = new[] { "Ground", "GroundDecor" }.Select(SortingLayer.NameToID).ToArray();
        layers.arraySize = ids.Length;
        for (int i = 0; i < ids.Length; i++) layers.GetArrayElementAtIndex(i).intValue = ids[i];
        so.ApplyModifiedProperties();
    }

    /// <summary>
    /// Props drawn as a lit base plus an unlit glow child sort as one unit (SortingGroup), so a character can
    /// never land between the two. Their ground shadow moves out of the group to stay on the Shadows layer.
    /// </summary>
    private static void GroupLitAndGlow(Transform props)
    {
        foreach (Transform p in props.Cast<Transform>().ToArray())
        {
            if (p.Find("Glow") == null || p.GetComponent<SortingGroup>() != null || p.name == "Portal_Ancient") continue;
            var sr = p.GetComponent<SpriteRenderer>();
            var group = p.gameObject.AddComponent<SortingGroup>();
            group.sortingLayerName = sr.sortingLayerName; group.sortingOrder = sr.sortingOrder;
            var shadow = p.Find("Shadow");
            if (shadow != null) { shadow.SetParent(props, true); shadow.name = p.name + "_Shadow"; }
        }
    }

    private static void AddHanging(Scene scene, Transform props, Dictionary<string, Sprite> sprites)
    {
        if (props.Cast<Transform>().Any(t => t.name.StartsWith("Anim_CageHanging") || t.name.StartsWith("Anim_ChainHanging"))) return;
        // world positions in front of plain wall faces (pivot = top of the chain)
        var spots = scene.path.EndsWith("GameScene.unity")
            ? new[] { ("Anim_CageHanging", new Vector2(-2.5f, 10.6f)), ("Anim_ChainHanging", new Vector2(2.5f, 10.6f)), ("Anim_ChainHanging", new Vector2(9.5f, 10.6f)) }
            : new[] { ("Anim_CageHanging", new Vector2(84.5f, 2.6f)), ("Anim_ChainHanging", new Vector2(18.5f, -2.4f)), ("Anim_CageHanging", new Vector2(57.5f, 2.6f)) };
        foreach (var (name, pos) in spots)
        {
            var go = new GameObject(name, typeof(SpriteRenderer));
            go.transform.SetParent(props, false);
            go.transform.position = pos;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sortingLayerName = "WallsBack"; sr.sortingOrder = 6; sr.spriteSortPoint = SpriteSortPoint.Pivot;
            Animate(go, name, sprites, lit: true);
        }
    }

    // ---------------------------------------------------------------- particles
    private struct Fx
    {
        public int max; public float rate, lifeMin, lifeMax, speedMin, speedMax, size, sizeMax, alpha; public Vector2 velocity; public Vector3 box;
        public string layer; public int order; public Color color; public float noise; public bool circle; public float radius;
    }

    private static Fx Dust(Vector3 size) => new Fx { max = DustMax, rate = 3f, lifeMin = 9f, lifeMax = 14f, speedMin = 0.02f, speedMax = 0.08f, size = 1f / PPU, alpha = 0.55f,
        velocity = new Vector2(0.04f, 0.015f), box = new Vector3(size.x, size.y, 0.1f), layer = "Atmosphere", order = 1, color = new Color(0.8f, 0.78f, 0.93f), noise = 0.08f, sizeMax = 2f / PPU };
    private static Fx Fog(Vector3 size) => new Fx { max = FogMax, rate = 0.22f, lifeMin = 18f, lifeMax = 24f, speedMin = 0.04f, speedMax = 0.09f, size = 40f / PPU, alpha = 0.07f,
        velocity = new Vector2(0.08f, 0f), box = new Vector3(size.x, size.y * 0.5f, 0.1f), layer = "Atmosphere", order = 0, color = new Color(0.56f, 0.53f, 0.74f), noise = 0.02f };
    private static Fx Fireflies(Vector3 size) => new Fx { max = FireflyMax, rate = 5f, lifeMin = 4f, lifeMax = 7f, speedMin = 0.03f, speedMax = 0.12f, size = 1f / PPU, alpha = 1f,
        velocity = new Vector2(0f, 0.05f), box = new Vector3(size.x, size.y, 0.1f), layer = "FX", order = 1, color = Color.white, noise = 0.35f };
    private static Fx Leaves(Vector3 size) => new Fx { max = LeafMax, rate = 1.2f, lifeMin = 8f, lifeMax = 12f, speedMin = 0.05f, speedMax = 0.15f, size = 2f / PPU, alpha = 0.9f,
        velocity = new Vector2(0.28f, -0.22f), box = new Vector3(size.x, size.y, 0.1f), layer = "Atmosphere", order = 2, color = Color.white, noise = 0.3f };
    private static Fx Miasma(Vector3 size) => new Fx { max = MiasmaMax, rate = 0.4f, lifeMin = 18f, lifeMax = 26f, speedMin = 0.03f, speedMax = 0.08f, size = 40f / PPU, alpha = 0.08f,
        velocity = new Vector2(0.07f, 0.01f), box = new Vector3(size.x, size.y, 0.1f), layer = "Atmosphere", order = 0, color = new Color(0.52f, 0.66f, 0.58f), noise = 0.02f };
    private static Fx Souls() => new Fx { max = SoulMax, rate = 1.6f, lifeMin = 1.6f, lifeMax = 2.8f, speedMin = 0.15f, speedMax = 0.35f, size = 1f / PPU, alpha = 1f,
        velocity = new Vector2(0f, 0.3f), box = new Vector3(0.4f, 0.1f, 0.1f), layer = "FX", order = 0, color = Color.white, noise = 0.3f };
    private static Fx Incense() => new Fx { max = IncenseMax, rate = 0.6f, lifeMin = 6f, lifeMax = 9f, speedMin = 0.03f, speedMax = 0.08f, size = 24f / PPU, alpha = 0.14f,
        velocity = new Vector2(0.02f, 0.14f), box = new Vector3(2.0f, 0.4f, 0.1f), layer = "Atmosphere", order = 1, color = new Color(0.6f, 0.37f, 0.84f), noise = 0.05f };
    private static Fx Embers() => new Fx { max = EmberMax, rate = 3f, lifeMin = 0.9f, lifeMax = 1.8f, speedMin = 0.35f, speedMax = 0.8f, size = 3f / PPU, alpha = 1f,
        velocity = new Vector2(0f, 0.25f), box = new Vector3(0.35f, 0.1f, 0.1f), layer = "FX", order = 0, color = Color.white, noise = 0.25f };
    private static Fx Sparks(Color c) => new Fx { max = SparkMax, rate = 1.5f, lifeMin = 1.6f, lifeMax = 2.6f, speedMin = 0.1f, speedMax = 0.3f, size = 3f / PPU, alpha = 0.9f,
        velocity = new Vector2(0f, 0.2f), box = new Vector3(1.0f, 0.6f, 0.1f), layer = "FX", order = 0, color = c, noise = 0.15f };
    private static Fx Runes(float radius, int max) => new Fx { max = max, rate = max / 3f, lifeMin = 2f, lifeMax = 3.4f, speedMin = 0.15f, speedMax = 0.35f, size = 3f / PPU, alpha = 0.9f,
        velocity = new Vector2(0f, 0.3f), circle = true, radius = radius, layer = "FX", order = 0, color = new Color(0.6f, 0.37f, 0.84f), noise = 0.1f };
    private static Fx PortalMotes() => new Fx { max = PortalMax, rate = 1f, lifeMin = 1.4f, lifeMax = 2.4f, speedMin = 0.1f, speedMax = 0.35f, size = 3f / PPU, alpha = 0.95f,
        velocity = new Vector2(0f, 0.35f), box = new Vector3(1.6f, 2.4f, 0.1f), layer = "FX", order = 0, color = new Color(0.77f, 0.56f, 0.94f), noise = 0.2f };

    private static Sprite[] EmberSprites(Dictionary<string, Sprite> s) => new[] { s["Ember_Big"] };   // one sprite size per system keeps pixels 1:1
    private static Sprite[] RuneSprites(Dictionary<string, Sprite> s) => new[] { s["Rune_Frag0"], s["Rune_Frag1"], s["Rune_Frag2"], s["Spark_Violet"] };

    private static ParticleSystem Particles(string name, Transform parent, Vector2 localPos, Sprite[] sprites, Fx fx)
    {
        var existing = parent.Find(name);
        if (existing != null) Object.DestroyImmediate(existing.gameObject);
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = true; main.prewarm = true; main.playOnAwake = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = fx.max;
        main.startLifetime = new ParticleSystem.MinMaxCurve(fx.lifeMin, fx.lifeMax);
        main.startSpeed = new ParticleSystem.MinMaxCurve(fx.speedMin, fx.speedMax);
        main.startSize = fx.sizeMax > fx.size ? new ParticleSystem.MinMaxCurve(fx.size, fx.sizeMax) : new ParticleSystem.MinMaxCurve(fx.size);   // world units: pixels / PPU
        main.startColor = new Color(fx.color.r, fx.color.g, fx.color.b, 1f);
        main.gravityModifier = 0f;
        var emission = ps.emission; emission.rateOverTime = fx.rate;
        var shape = ps.shape;
        if (fx.circle) { shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = fx.radius; shape.radiusThickness = 0.2f; }
        else { shape.shapeType = ParticleSystemShapeType.Box; shape.scale = fx.box; }
        shape.rotation = Vector3.zero;
        var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(fx.velocity.x * 0.5f, fx.velocity.x * 1.5f);
        vel.y = new ParticleSystem.MinMaxCurve(fx.velocity.y * 0.5f, fx.velocity.y * 1.5f);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        var col = ps.colorOverLifetime; col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                     new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(fx.alpha, 0.2f), new GradientAlphaKey(fx.alpha, 0.75f), new GradientAlphaKey(0f, 1f) });
        col.color = grad;
        if (fx.noise > 0f) { var noise = ps.noise; noise.enabled = true; noise.strength = fx.noise; noise.frequency = 0.35f; noise.quality = ParticleSystemNoiseQuality.Low; }
        var tsa = ps.textureSheetAnimation; tsa.enabled = true; tsa.mode = ParticleSystemAnimationMode.Sprites;
        while (tsa.spriteCount > 0) tsa.RemoveSprite(0);
        foreach (var s in sprites) tsa.AddSprite(s);
        tsa.frameOverTime = new ParticleSystem.MinMaxCurve(0f);
        tsa.startFrame = new ParticleSystem.MinMaxCurve(0f, sprites.Length - 0.001f);
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.sharedMaterial = Unlit;
        r.sortingLayerName = fx.layer; r.sortingOrder = fx.order;
        r.maxParticleSize = 5f;
        r.minParticleSize = 0f;
        ps.Play();
        return ps;
    }

    private static Bounds WorldBounds(Tilemap map)
    {
        map.CompressBounds();
        var b = map.cellBounds;
        var min = map.CellToWorld(b.min); var max = map.CellToWorld(b.max);
        var bounds = new Bounds(); bounds.SetMinMax(min, max);
        return bounds;
    }

    private static IEnumerable<Vector2> MagicCircleCenters(Tilemap ground)
    {
        var cells = new List<Vector3Int>();
        foreach (var c in ground.cellBounds.allPositionsWithin)
        {
            var t = ground.GetTile(c);
            if (t != null && t.name.StartsWith("Floor_MagicCircle_")) cells.Add(c);
        }
        // one 4x4 block per circle: group by the block whose tile is _00 (top-left)
        foreach (var c in cells.Where(c => ground.GetTile(c).name == "Floor_MagicCircle_00"))
            yield return (Vector2)ground.CellToWorld(c) + new Vector2(2f, -1f);
    }

    // ---------------------------------------------------------------- portal
    public static void BuildPortalController()
    {
        AssetDatabase.DeleteAsset(PortalController);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(PortalController);
        ctrl.AddParameter(PortalVisualController.ActiveParam, AnimatorControllerParameterType.Bool);
        var sm = ctrl.layers[0].stateMachine;
        AnimationClip Clip(string n) => AssetDatabase.LoadAssetAtPath<AnimationClip>($"{AnimDir}/{n}.anim");
        var dormant = sm.AddState("Dormant"); dormant.motion = Clip("Portal_Dormant");
        var activate = sm.AddState("Activate"); activate.motion = Clip("Portal_Activate");
        var active = sm.AddState("Active"); active.motion = Clip("Portal_Active");
        var deactivate = sm.AddState("Deactivate"); deactivate.motion = Clip("Portal_Deactivate");
        sm.defaultState = dormant;
        void When(AnimatorState from, AnimatorState to, bool value)
        {
            var t = from.AddTransition(to); t.hasExitTime = false; t.duration = 0f;
            t.AddCondition(value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, PortalVisualController.ActiveParam);
        }
        void After(AnimatorState from, AnimatorState to)
        {
            var t = from.AddTransition(to); t.hasExitTime = true; t.exitTime = 1f; t.duration = 0f;
        }
        When(dormant, activate, true);
        After(activate, active);
        When(active, deactivate, false);
        After(deactivate, dormant);
        When(activate, deactivate, false);   // player stepped back mid-activation
        When(deactivate, activate, true);
        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();
    }

    public static void BuildPortalVisual(GameObject portal, Dictionary<string, Sprite> sprites)
    {
        var sr = GetOrAdd<SpriteRenderer>(portal);
        sr.sprite = sprites["Portal_Dormant_0"];
        sr.sortingLayerName = "Default"; sr.sortingOrder = 0; sr.spriteSortPoint = SpriteSortPoint.Pivot;
        sr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat");
        foreach (var child in new[] { "Glow", "FloorGlow", "PortalLight", "PortalMotes" })
        {
            var c = portal.transform.Find(child);
            if (c != null) Object.DestroyImmediate(c.gameObject);
        }
        var glow = new GameObject("Glow", typeof(SpriteRenderer)); glow.transform.SetParent(portal.transform, false);
        var gsr = glow.GetComponent<SpriteRenderer>(); gsr.sprite = sprites["Portal_Dormant__E_0"];
        gsr.sortingLayerName = "Default"; gsr.sortingOrder = 1; gsr.spriteSortPoint = SpriteSortPoint.Pivot; gsr.sharedMaterial = Unlit;
        var floor = new GameObject("FloorGlow", typeof(SpriteRenderer)); floor.transform.SetParent(portal.transform, false);
        floor.transform.localPosition = new Vector3(0f, -0.35f, 0f);
        var fsr = floor.GetComponent<SpriteRenderer>(); fsr.sprite = sprites["Portal_FloorGlow"];
        fsr.sortingLayerName = "GroundDecor"; fsr.sortingOrder = 5; fsr.sharedMaterial = Unlit; fsr.color = new Color(1f, 1f, 1f, 0.25f);
        var lightGo = new GameObject("PortalLight", typeof(Light2D)); lightGo.transform.SetParent(portal.transform, false);
        lightGo.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        var light = lightGo.GetComponent<Light2D>();
        light.lightType = Light2D.LightType.Point; light.color = new Color(0.6f, 0.37f, 0.84f);
        light.pointLightOuterRadius = 5.5f; light.pointLightInnerRadius = 1f; light.falloffIntensity = 0.7f; light.intensity = 0.45f; light.shadowsEnabled = false;
        var so = new SerializedObject(light); var arr = so.FindProperty("m_ApplyToSortingLayers");
        arr.arraySize = SortingLayer.layers.Length;
        for (int i = 0; i < SortingLayer.layers.Length; i++) arr.GetArrayElementAtIndex(i).intValue = SortingLayer.layers[i].id;
        so.ApplyModifiedProperties();
        var motes = Particles("PortalMotes", portal.transform, new Vector2(0f, 1.9f), new[] { sprites["Spark_Violet"], sprites["Mote_Soft"] }, PortalMotes());
        var animator = GetOrAdd<Animator>(portal);
        animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(PortalController);
        var ctrl = GetOrAdd<PortalVisualController>(portal);
        ctrl.Configure(animator, light, fsr, motes);
    }

    /// <summary>Hub: same GameObject, name, position and trigger collider; only the visuals change.</summary>
    public static void UpgradeHubPortal()
    {
        var hub = EditorSceneManager.OpenScene("Assets/Scenes/LastHavenHub.unity", OpenSceneMode.Single);
        var portal = hub.GetRootGameObjects().First(g => g.name == "ExpeditionPortal");
        BuildPortalVisual(portal, Sprites());
        EditorSceneManager.MarkSceneDirty(hub);
        EditorSceneManager.SaveScene(hub);
    }
}
