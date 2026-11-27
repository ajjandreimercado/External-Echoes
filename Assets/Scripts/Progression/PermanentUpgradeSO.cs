using UnityEngine;

namespace EternalEchoes.Progression
{
    public enum PermanentStatType
    {
        MaxHealth,
        AttackDamage
    }

    /// <summary>
    /// Permanent meta-upgrade definition purchasable in The Last Haven.
    /// Numerical defaults are [PLACEHOLDER] values pending playtesting.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Progression/Permanent Upgrade")]
    public class PermanentUpgradeSO : ScriptableObject
    {
        [SerializeField] private string _upgradeId;
        [SerializeField] private string _title;
        [SerializeField] private PermanentStatType _statType;
        [Min(1)]
        [SerializeField] private int _maxLevel = 5;
        [Min(1)]
        [SerializeField] private int _baseCost = 20;
        [Min(0)]
        [SerializeField] private int _costStep = 15;
        [SerializeField] private float _bonusPerLevel = 10f;

        public string UpgradeId => _upgradeId;
        public string Title => _title;
        public PermanentStatType StatType => _statType;
        public int MaxLevel => _maxLevel;
        public float BonusPerLevel => _bonusPerLevel;

        public int GetCostForNextLevel(int currentLevel)
        {
            if (currentLevel >= _maxLevel) return int.MaxValue;
            return _baseCost + currentLevel * _costStep;
        }

        public void Configure(
            string upgradeId,
            string title,
            PermanentStatType statType,
            int maxLevel,
            int baseCost,
            int costStep,
            float bonusPerLevel)
        {
            _upgradeId = upgradeId;
            _title = title;
            _statType = statType;
            _maxLevel = maxLevel;
            _baseCost = baseCost;
            _costStep = costStep;
            _bonusPerLevel = bonusPerLevel;
        }
    }
}
