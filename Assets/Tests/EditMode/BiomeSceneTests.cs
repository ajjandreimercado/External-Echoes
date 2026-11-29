using System.Collections.Generic;
using System.Linq;
using EternalEchoes.Dungeon;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace EternalEchoes.Tests.EditMode
{
    // Sequence 5 region biomes (Assets/Scenes/Biomes), built by WorldBiomeSetup from modular tiles + props.
    public class BiomeSceneTests
    {
        private const string Kingdom = "Assets/Scenes/Biomes/Kingdom_Ruins.unity", Crypt = "Assets/Scenes/Biomes/Hollow_Crypt.unity", Forest = "Assets/Scenes/Biomes/Weeping_Forest.unity", Sanctum = "Assets/Scenes/Biomes/Sunken_Cathedral.unity", Throne = "Assets/Scenes/Biomes/Shattered_Throne.unity";
        private const int MaxPointLights = 20, ParticleBudget = 100;
        private static readonly string[] Scenes = { Kingdom, Crypt, Forest, Sanctum, Throne };

        private static readonly Dictionary<string, (string label, Vector2 p)[]> SolidPoints = new Dictionary<string, (string, Vector2)[]>
        {
            [Kingdom] = new[] { ("castle wall", new Vector2(-7.5f, 23.5f)), ("castle gate", new Vector2(0.5f, 23f)), ("west canopy", new Vector2(-28.5f, 0f)),
                                ("east canopy", new Vector2(28.5f, 0f)), ("south canopy", new Vector2(0.5f, -16.5f)) },
            [Crypt] = new[] { ("ossuary hall wall", new Vector2(-6.0f, 6.5f)), ("sealed chapel gate", new Vector2(0.5f, 21.5f)), ("central burial wall", new Vector2(-22.5f, -0.5f)),
                              ("hall south wall", new Vector2(-5.5f, -6.5f)), ("collapsed catacomb corner", new Vector2(26.5f, 5.5f)) },
            [Forest] = new[] { ("bog water", new Vector2(16.5f, -5.5f)), ("bridge north rail", new Vector2(15.5f, 1.5f)), ("bridge south rail", new Vector2(15.5f, -1.5f)),
                               ("west canopy", new Vector2(-28.5f, 0f)), ("north canopy", new Vector2(0.5f, 22.5f)), ("south canopy", new Vector2(0.5f, -16.5f)) },
            [Sanctum] = new[] { ("west aisle water", new Vector2(-12.5f, -6.5f)), ("east aisle water", new Vector2(12.5f, 8.5f)), ("rose-window wall", new Vector2(0.5f, 21.5f)),
                                ("nave south wall", new Vector2(-7.5f, -8.5f)) },
            [Throne] = new[] { ("torn wall behind the throne", new Vector2(0.5f, 17.5f)), ("abyss", new Vector2(25.5f, 6.5f)), ("fallen knights wall", new Vector2(-19.5f, 11.5f)),
                               ("antechamber south wall", new Vector2(0.5f, -16.5f)) },
        };
        private static readonly Dictionary<string, string[]> Atmosphere = new Dictionary<string, string[]>
        {
            [Kingdom] = new[] { "Fireflies", "Leaves", "Miasma" },
            [Crypt] = new[] { "Dust", "Fog", "Souls" },
            [Forest] = new[] { "Fireflies", "Petals", "Miasma" },
            [Sanctum] = new[] { "Dust", "Fog", "Incense" },
            [Throne] = new[] { "Dust", "Fog", "Souls", "VoidSparks" },
        };
        private static readonly Dictionary<string, string> ShadowLightParent = new Dictionary<string, string> { [Kingdom] = null, [Crypt] = "Anim_SoulBrazier", [Forest] = null, [Sanctum] = null, [Throne] = "Anim_SoulBrazier" };

        private static Transform Open(string path)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var root = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "DungeonArt");
            Assert.NotNull(root, "environment root");
            return root.transform;
        }

        private static Tilemap Map(Transform root, string name)
        {
            var map = root.GetComponentsInChildren<Tilemap>().FirstOrDefault(m => m.name == name);
            Assert.NotNull(map, name);
            return map;
        }

        [TestCaseSource(nameof(Scenes))]
        public void Biome_IsModularTilemapsAndProps_WithSolidBounds(string path)
        {
            var root = Open(path);
            var ground = Map(root, "Ground");
            // modular = a palette of tiles reused across the map (a flat painted image would be one unique tile per cell)
            int distinct = ground.GetUsedTilesCount(), cells = 0;
            foreach (var cell in ground.cellBounds.allPositionsWithin) if (ground.HasTile(cell)) cells++;
            Assert.GreaterOrEqual(distinct, 20, "ground draws on a tile palette");
            Assert.GreaterOrEqual(cells / (float)distinct, 10f, $"ground reuses its tiles ({cells} cells / {distinct} tiles)");
            Assert.Greater(Map(root, "GroundDecor").GetUsedTilesCount(), 0);
            Assert.Greater(root.Find("Props").childCount, 50, "structures and dressing are separate props");
            foreach (var wallMap in new[] { Map(root, "WallsBack"), Map(root, "WallsFront") })
                Assert.Greater(wallMap.GetComponent<CompositeCollider2D>().pathCount, 0, $"{wallMap.name} composite has saved geometry");
            Physics2D.SyncTransforms();
            foreach (var (label, p) in SolidPoints[path]) Assert.IsTrue(Physics2D.OverlapPoint(p) != null, $"{label} is solid");
            foreach (var map in root.GetComponentsInChildren<Tilemap>())
                foreach (var cell in map.cellBounds.allPositionsWithin)
                    if (map.HasTile(cell)) Assert.NotNull(map.GetSprite(cell), $"{map.name} {cell} has a tile without a sprite");
        }

        [TestCaseSource(nameof(Scenes))]
        public void Biome_PlayerAndEveryEncounterSpawn_StandOnOpenFloor(string path)
        {
            var root = Open(path);
            var ground = Map(root, "Ground");
            var blocking = new[] { Map(root, "WallsBack"), Map(root, "WallsFront") };
            var props = root.GetComponentsInChildren<BoxCollider2D>().Where(b => !b.isTrigger).ToArray();
            var points = new List<(string, Vector2)> { ("player", GameObject.Find("Player").transform.position) };
            foreach (var guid in AssetDatabase.FindAssets("t:EncounterConfigSO"))
            {
                var encounter = AssetDatabase.LoadAssetAtPath<EncounterConfigSO>(AssetDatabase.GUIDToAssetPath(guid));
                foreach (var spawn in encounter.Spawns) points.Add(($"{encounter.name} {spawn.Offset}", spawn.Offset));
            }
            foreach (var (label, p) in points)
            {
                var feet = p + new Vector2(0f, -0.25f);
                var cell = ground.WorldToCell(feet);
                Assert.IsTrue(ground.HasTile(cell), $"{label}: no ground under {feet}");
                Assert.IsFalse(blocking.Any(m => m.HasTile(cell)), $"{label}: inside a wall at {feet}");
                foreach (var box in props)
                {
                    Vector2 c = (Vector2)box.transform.position + box.offset;
                    var half = box.size / 2f + new Vector2(0.4f, 0.3f);
                    Assert.IsFalse(Mathf.Abs(feet.x - c.x) < half.x && Mathf.Abs(feet.y - c.y) < half.y, $"{label}: overlaps prop {box.name}");
                }
            }
        }

        [TestCaseSource(nameof(Scenes))]
        public void Biome_StaysWithinMobileBudgets_AndEffectLayers(string path)
        {
            Open(path);
            var lights = Object.FindObjectsByType<Light2D>(FindObjectsSortMode.None).Where(l => l.lightType != Light2D.LightType.Global).ToArray();
            Assert.LessOrEqual(lights.Length, MaxPointLights, "mobile light budget");
            string caster = ShadowLightParent[path];
            Assert.IsTrue(lights.Where(l => l.shadowsEnabled).All(l => caster != null && l.transform.parent != null && l.transform.parent.name == caster),
                caster == null ? "no shadow-casting lights" : $"only {caster} lights cast shadows");
            var systems = Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None);
            Assert.IsTrue(Atmosphere[path].All(n => systems.Any(s => s.name == n)), "biome atmosphere present");
            Assert.LessOrEqual(systems.Sum(s => s.main.maxParticles), ParticleBudget, "particle budget");
            foreach (var s in systems)
                Assert.That(s.GetComponent<ParticleSystemRenderer>().sortingLayerName, Is.EqualTo("FX").Or.EqualTo("Atmosphere"), s.name);
        }

        [TestCaseSource(nameof(Scenes))]
        public void Biome_IsNotInBuildSettings_UntilApproved(string path)
        {
            Assert.IsFalse(EditorBuildSettings.scenes.Any(s => s.path == path), "biome scenes join the build only after approval");
        }
    }
}
