using UnityEngine;

namespace EternalEchoes.Progression
{
    /// <summary>
    /// Unlockable weapon/equipment definition.
    /// Numerical defaults are [PLACEHOLDER] values pending playtesting.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Progression/Equipment Item")]
    public class EquipmentItemSO : ScriptableObject
    {
        [SerializeField] private string _itemId;
        [SerializeField] private string _title;
        [Min(0)]
        [SerializeField] private int _unlockCost = 50;
        [SerializeField] private float _damageBonus = 12f;
        [SerializeField] private bool _unlockedByDefault;

        public string ItemId => _itemId;
        public string Title => _title;
        public int UnlockCost => _unlockCost;
        public float DamageBonus => _damageBonus;
        public bool UnlockedByDefault => _unlockedByDefault;

        public void Configure(string itemId, string title, int unlockCost, float damageBonus, bool unlockedByDefault)
        {
            _itemId = itemId;
            _title = title;
            _unlockCost = unlockCost;
            _damageBonus = damageBonus;
            _unlockedByDefault = unlockedByDefault;
        }
    }
}
