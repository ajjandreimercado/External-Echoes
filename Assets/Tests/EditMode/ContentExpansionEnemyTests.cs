using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;
using EternalEchoes.Dungeon;
using EternalEchoes.Enemies;

namespace EternalEchoes.Tests.EditMode
{
    public class ContentExpansionEnemyTests
    {
        [Test]
        public void ShadowStalkerAndVoidAcolyte_SpawnAndFireRangedProjectile()
        {
            var stalkerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/ShadowStalker.prefab");
            var acolytePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/VoidAcolyte.prefab");
            var sanctumLayout = AssetDatabase.LoadAssetAtPath<DungeonLayoutConfigSO>("Assets/ScriptableObjects/Dungeon/SunkenSanctumLayout.asset");

            Assert.NotNull(stalkerPrefab);
            Assert.NotNull(acolytePrefab);
            Assert.NotNull(sanctumLayout);
            Assert.AreEqual(6, sanctumLayout.TotalRooms);

            var playerSet = ScriptableObject.CreateInstance<TransformRuntimeSet>();
            var playerGo = new GameObject("Player");
            playerGo.transform.position = new Vector3(4f, 0f, 0f);
            playerGo.AddComponent<HealthComponent>().ResetHealth();
            playerSet.Add(playerGo.transform);

            var projPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/EnemyProjectile.prefab").GetComponent<EnemyProjectile>();
            var acolyteStats = AssetDatabase.LoadAssetAtPath<EnemyStatsSO>("Assets/ScriptableObjects/Enemies/VoidAcolyteStats.asset");

            var acolyteGo = Object.Instantiate(acolytePrefab, Vector3.zero, Quaternion.identity);
            var rangedAi = acolyteGo.GetComponent<RangedEnemyAI>();
            rangedAi.Configure(acolyteStats, playerSet, projPrefab);

            rangedAi.StepAI(0.016f); // Idle -> Engage
            Assert.AreEqual(RangedEnemyState.Engage, rangedAi.CurrentState);

            rangedAi.StepAI(0.016f); // Engage -> WindupShot
            Assert.AreEqual(RangedEnemyState.WindupShot, rangedAi.CurrentState);

            rangedAi.StepAI(0.5f); // Fires projectile
            Assert.NotNull(rangedAi.LastFiredProjectile);
            Assert.IsTrue(rangedAi.LastFiredProjectile.IsActive);

            // Step past lifetime -> deactivates
            rangedAi.LastFiredProjectile.StepProjectile(3.0f);
            Assert.IsFalse(rangedAi.LastFiredProjectile.IsActive);

            Object.DestroyImmediate(rangedAi.LastFiredProjectile.gameObject);
            Object.DestroyImmediate(acolyteGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(playerSet);
        }
    }
}
