using System.Collections.Generic;
using UnityEngine;
using EternalEchoes.Enemies;

namespace EternalEchoes.Dungeon
{
    /// <summary>
    /// Object pool for enemy prefabs, resetting EnemyLifecycle on reuse.
    /// </summary>
    public class EnemyPool : MonoBehaviour
    {
        private readonly Dictionary<GameObject, List<GameObject>> _pools = new Dictionary<GameObject, List<GameObject>>();

        public int TotalAllocatedCount
        {
            get
            {
                int count = 0;
                foreach (var list in _pools.Values) count += list.Count;
                return count;
            }
        }

        public void Prewarm(GameObject prefab, int count)
        {
            if (prefab == null || count <= 0) return;
            var list = GetOrCreateList(prefab);
            for (int i = list.Count; i < count; i++)
            {
                var instance = CreateInstance(prefab);
                instance.SetActive(false);
                list.Add(instance);
            }
        }

        public GameObject Spawn(GameObject prefab, Vector3 position)
        {
            if (prefab == null) return null;

            var list = GetOrCreateList(prefab);
            GameObject instance = null;

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && !list[i].activeSelf)
                {
                    instance = list[i];
                    break;
                }
            }

            if (instance == null)
            {
                instance = CreateInstance(prefab);
                list.Add(instance);
            }

            instance.transform.position = position;
            instance.SetActive(true);

            var lifecycle = instance.GetComponent<EnemyLifecycle>();
            if (lifecycle != null) lifecycle.ResetEnemy();

            return instance;
        }

        public void ReturnAll()
        {
            foreach (var list in _pools.Values)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i] != null) list[i].SetActive(false);
                }
            }
        }

        private List<GameObject> GetOrCreateList(GameObject prefab)
        {
            if (!_pools.TryGetValue(prefab, out var list))
            {
                list = new List<GameObject>();
                _pools[prefab] = list;
            }
            return list;
        }

        private GameObject CreateInstance(GameObject prefab)
        {
            var go = Instantiate(prefab, transform);
            go.name = prefab.name;
            return go;
        }
    }
}
