using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace EternalEchoes.Tests.EditMode
{
    public class RoomArtTests
    {
        [TestCase("Assets/Scenes/GameScene.unity")]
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
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
