using UnityEngine;

namespace EternalEchoes.Roguelite
{
    public enum UpgradeStatType
    {
        AttackDamage,
        MoveSpeed,
        MaxHealth,
        StaminaRegen
    }

    /// <summary>
    /// Temporary run-only upgrade definition.
    /// Numerical defaults are [PLACEHOLDER] values pending playtesting.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Roguelite/Run Upgrade")]
    public class RunUpgradeSO : ScriptableObject
    {
        [SerializeField] private string _upgradeId;
        [SerializeField] private string _title;
        [TextArea(2, 3)]
        [SerializeField] private string _description;
        [SerializeField] private UpgradeStatType _statType;
        [SerializeField] private float _bonusAmount;

        public string UpgradeId => _upgradeId;
        public string Title => _title;
        public string Description => _description;
        public UpgradeStatType StatType => _statType;
        public float BonusAmount => _bonusAmount;

        public void Configure(string upgradeId, string title, string description, UpgradeStatType statType, float bonusAmount)
        {
            _upgradeId = upgradeId;
            _title = title;
            _description = description;
            _statType = statType;
            _bonusAmount = bonusAmount;
        }
    }
}
