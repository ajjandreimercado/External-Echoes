using UnityEngine;

namespace EternalEchoes.Core
{
    [CreateAssetMenu(menuName = "Eternal Echoes/Runtime Sets/Transform Set")]
    public class TransformRuntimeSet : RuntimeSet<Transform>
    {
        public Transform GetFirstOrNull() => Items.Count > 0 ? Items[0] : null;
    }
}
