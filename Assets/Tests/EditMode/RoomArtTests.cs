using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace EternalEchoes.Tests.EditMode
{
    public class RoomArtTests
    {
        // GameScene moved to the M10.2 dungeon arena: covered by DungeonArenaTests.
        [TestCase("Assets/Scenes/LastHavenHub.unity")]
        public void Scene_HasPaintedFloorAndWalls(string scenePath)
        {
            // Additive load puts two Global Light 2Ds side by side; URP logs an error that is not about this scene.
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            try
            {
                var maps = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Tilemap>()).ToArray();
                var floor = maps.FirstOrDefault(m => m.name == "Floor");
                var walls = maps.FirstOrDefault(m => m.name == "Walls");
                Assert.NotNull(floor, "Floor tilemap");
                Assert.NotNull(walls, "Walls tilemap");
                Assert.Greater(floor.GetUsedTilesCount(), 0);
                Assert.Greater(walls.GetUsedTilesCount(), 0);
                Assert.NotNull(walls.GetComponent<TilemapCollider2D>(), "walls block movement");

                var tileSprite = floor.GetSprite(Vector3Int.zero);
                StringAssert.EndsWith(".aseprite", AssetDatabase.GetAssetPath(tileSprite));

                // HD-2D presentation (DEC-005): global bloom + vignette, camera renders post-processing
                var volume = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Volume>()).FirstOrDefault(v => v.isGlobal);
                Assert.NotNull(volume, "global post-processing volume");
                Assert.IsTrue(volume.sharedProfile.Has<Bloom>() && volume.sharedProfile.Has<Vignette>());
                var cam = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Camera>()).First();
                Assert.IsTrue(cam.GetUniversalAdditionalCameraData().renderPostProcessing);
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
