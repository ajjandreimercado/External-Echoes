using System.Collections.Generic;
using System.Linq;
using EternalEchoes.Dungeon;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace EternalEchoes.Tests.EditMode
{
    // M10.2: GameScene uses the Castle Ruins arena painted by DungeonArtSetup ("Paint GameScene Arena").
    public class DungeonArenaTests
    {
        private const string ScenePath = "Assets/Scenes/GameScene.unity";
        private const int MaxPointLights = 12;

        private static Transform OpenArena()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Assert.IsFalse(scene.GetRootGameObjects().Any(g => g.name == "Room"), "old room removed");
            var root = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "DungeonArt");
            Assert.NotNull(root, "DungeonArt root");
            return root.transform;
        }

        private static Tilemap Map(Transform root, string name)
        {
            var map = root.GetComponentsInChildren<Tilemap>().FirstOrDefault(m => m.name == name);
            Assert.NotNull(map, name);
            return map;
        }

        [Test]
        public void GameScene_HasArenaTilemapsCollisionAndPostProcessing()
        {
            var root = OpenArena();
            var ground = Map(root, "Ground");
            var walls = Map(root, "WallsBack");
            var front = Map(root, "WallsFront");
            Assert.Greater(ground.GetUsedTilesCount(), 0);
            foreach (var wallMap in new[] { walls, front })
            {
                Assert.NotNull(wallMap.GetComponent<TilemapCollider2D>(), $"{wallMap.name} blocks movement");
                Assert.NotNull(wallMap.GetComponent<CompositeCollider2D>(), $"{wallMap.name} merged collider");
            }
            StringAssert.StartsWith("Assets/Art/Sprites/Dungeon/", AssetDatabase.GetAssetPath(ground.GetSprite(new Vector3Int(0, -1, 0))));

            // regression (Sequence 4 play-test): the saved composite must carry real geometry, or walls block nothing
            foreach (var wallMap in new[] { walls, front })
                Assert.Greater(wallMap.GetComponent<CompositeCollider2D>().pathCount, 0, $"{wallMap.name} composite has saved geometry");
            Physics2D.SyncTransforms();
            Assert.IsTrue(Physics2D.OverlapPoint(new Vector2(-4.5f, 8f)) != null, "back wall face is solid");
            Assert.IsTrue(Physics2D.OverlapPoint(new Vector2(0.5f, -7.5f)) != null, "south wall is solid");
            Assert.IsTrue(Physics2D.OverlapPoint(new Vector2(-12.5f, 0f)) != null, "west wall is solid");

            foreach (var map in root.GetComponentsInChildren<Tilemap>())
                foreach (var cell in map.cellBounds.allPositionsWithin)
                    if (map.HasTile(cell)) Assert.NotNull(map.GetSprite(cell), $"{map.name} {cell} has a tile without a sprite");

            var volume = Object.FindObjectsByType<Volume>(FindObjectsSortMode.None).FirstOrDefault(v => v.isGlobal);
            Assert.NotNull(volume, "global post-processing volume");
            Assert.IsTrue(volume.sharedProfile.Has<Bloom>() && volume.sharedProfile.Has<Vignette>());
            Assert.IsTrue(Object.FindFirstObjectByType<Camera>().GetUniversalAdditionalCameraData().renderPostProcessing);
        }

        [Test]
        public void PlayerAndEveryEncounterSpawn_StandOnOpenFloor()
        {
            var root = OpenArena();
            var ground = Map(root, "Ground");
            var blocking = new[] { Map(root, "WallsBack"), Map(root, "WallsFront") };
            var props = root.GetComponentsInChildren<BoxCollider2D>().Where(b => !b.isTrigger).ToArray();

            var points = new List<(string, Vector2)>();
            var player = GameObject.Find("Player");
            Assert.NotNull(player);
            points.Add(("player", player.transform.position));
            foreach (var guid in AssetDatabase.FindAssets("t:EncounterConfigSO"))
            {
                var encounter = AssetDatabase.LoadAssetAtPath<EncounterConfigSO>(AssetDatabase.GUIDToAssetPath(guid));
                foreach (var spawn in encounter.Spawns) points.Add(($"{encounter.name} {spawn.Offset}", spawn.Offset)); // spawned at origin + offset
            }

            foreach (var (label, p) in points)
            {
                var feet = p + new Vector2(0f, -0.25f);   // foot collider centre
                var cell = ground.WorldToCell(feet);
                Assert.IsTrue(ground.HasTile(cell), $"{label}: no floor under {feet}");
                Assert.IsFalse(blocking.Any(m => m.HasTile(cell)), $"{label}: inside a wall at {feet}");
                foreach (var box in props)
                {
                    Vector2 c = (Vector2)box.transform.position + box.offset;
                    var half = box.size / 2f + new Vector2(0.4f, 0.3f);   // body clearance
                    bool inside = Mathf.Abs(feet.x - c.x) < half.x && Mathf.Abs(feet.y - c.y) < half.y;
                    Assert.IsFalse(inside, $"{label}: overlaps prop {box.name}");
                }
            }
        }

        [Test]
        public void Arena_StaysWithinPointLightBudget()
        {
            OpenArena();
            const int GlobalLightType = 4;   // Light2D lives in the URP 2D assembly this test asmdef does not reference
            int points = Object.FindObjectsByType<Behaviour>(FindObjectsSortMode.None)
                .Where(b => b.GetType().Name == "Light2D")
                .Count(l => new SerializedObject(l).FindProperty("m_LightType").intValue != GlobalLightType);
            Assert.LessOrEqual(points, MaxPointLights, "mobile light budget");
            Assert.Greater(points, 0, "arena has torch/brazier light");
        }

        [Test]
        public void CharactersSortByPivot_UnderTheYSortDefaultRenderer()
        {
            foreach (var path in new[] { "Assets/Prefabs/Player/Player.prefab", "Assets/Prefabs/Enemies/SkeletonSentinel.prefab",
                                         "Assets/Prefabs/Enemies/ShadowStalker.prefab", "Assets/Prefabs/Enemies/VoidAcolyte.prefab",
                                         "Assets/Prefabs/Enemies/RuinedWarden.prefab", "Assets/Prefabs/Enemies/AbyssalSovereign.prefab" })
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.NotNull(prefab, path);
                foreach (var r in prefab.GetComponentsInChildren<SpriteRenderer>(true))
                    Assert.AreEqual(SpriteSortPoint.Pivot, r.spriteSortPoint, $"{path}: re-run DungeonArtSetup.ApplyPivotSorting after prefab setup scripts");
            }
            var urp = new SerializedObject(AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/Settings/UniversalRP.asset"));
            int index = urp.FindProperty("m_DefaultRendererIndex").intValue;
            var rendererData = urp.FindProperty("m_RendererDataList").GetArrayElementAtIndex(index).objectReferenceValue;
            Assert.AreEqual((int)TransparencySortMode.CustomAxis, new SerializedObject(rendererData).FindProperty("m_TransparencySortMode").intValue, "default renderer Y-sorts");
        }
    }
}
