using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Core
{
    /// <summary>
    /// Singleton-free ScriptableObject collection tracking active scene entities.
    /// </summary>
    public abstract class RuntimeSet<T> : ScriptableObject
    {
        private readonly List<T> _items = new List<T>();

        public IReadOnlyList<T> Items => _items;

        public void Add(T item)
        {
            if (item != null && !_items.Contains(item))
            {
                _items.Add(item);
            }
        }

        public void Remove(T item)
        {
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public void Clear() => _items.Clear();
    }
}
