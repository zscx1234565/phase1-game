using System;
using System.Collections.Generic;
using UnityEngine;

namespace GuardLighthouse.Phase1
{
    public enum TowerStage
    {
        Basic = 0,
        Advanced = 1
    }

    public enum TowerTag
    {
        SingleTarget,
        Area,
        Control,
        Mechanical
    }

    public enum EvolutionRequirementKind
    {
        TowerAtLevel,
        DistinctTowerLineages,
        TowerTagCount
    }

    [Serializable]
    public sealed class EvolutionRequirement
    {
        [SerializeField] private EvolutionRequirementKind kind;
        [SerializeField] private TowerData requiredTower;
        [SerializeField, Min(1)] private int requiredLevel = 1;
        [SerializeField, Min(1)] private int requiredCount = 1;
        [SerializeField] private TowerTag requiredTag = TowerTag.Mechanical;
        [SerializeField] private string description;

        public EvolutionRequirementKind Kind { get { return kind; } }
        public TowerData RequiredTower { get { return requiredTower; } }
        public int RequiredLevel { get { return requiredLevel; } }
        public int RequiredCount { get { return requiredCount; } }
        public TowerTag RequiredTag { get { return requiredTag; } }
        public string Description { get { return description; } }

        public static EvolutionRequirement TowerLevel(TowerData tower, int level, string text)
        {
            return new EvolutionRequirement
            {
                kind = EvolutionRequirementKind.TowerAtLevel,
                requiredTower = tower,
                requiredLevel = Mathf.Max(1, level),
                requiredCount = 1,
                description = text
            };
        }

        public static EvolutionRequirement DistinctLineages(int count, string text)
        {
            return new EvolutionRequirement
            {
                kind = EvolutionRequirementKind.DistinctTowerLineages,
                requiredCount = Mathf.Max(1, count),
                requiredLevel = 1,
                description = text
            };
        }

        public static EvolutionRequirement TagCount(TowerTag tag, int count, string text)
        {
            return new EvolutionRequirement
            {
                kind = EvolutionRequirementKind.TowerTagCount,
                requiredTag = tag,
                requiredCount = Mathf.Max(1, count),
                requiredLevel = 1,
                description = text
            };
        }

        public bool IsMet(TowerRegistry registry)
        {
            if (registry == null)
            {
                return false;
            }

            switch (kind)
            {
                case EvolutionRequirementKind.TowerAtLevel:
                    return requiredTower != null && registry.HasTowerAtLevel(requiredTower, requiredLevel);
                case EvolutionRequirementKind.DistinctTowerLineages:
                    return registry.CountDistinctLineages() >= requiredCount;
                case EvolutionRequirementKind.TowerTagCount:
                    return registry.CountWithTag(requiredTag) >= requiredCount;
                default:
                    return false;
            }
        }

        public string GetStatusText(TowerRegistry registry)
        {
            return (IsMet(registry) ? "[已满足] " : "[未解锁] ") +
                   (string.IsNullOrWhiteSpace(description) ? GetFallbackDescription() : description);
        }

        private string GetFallbackDescription()
        {
            switch (kind)
            {
                case EvolutionRequirementKind.TowerAtLevel:
                    return requiredTower == null
                        ? "缺少必需的塔配置"
                        : requiredTower.DisplayName + " 达到 Lv." + requiredLevel;
                case EvolutionRequirementKind.DistinctTowerLineages:
                    return "拥有 " + requiredCount + " 个不同塔系";
                case EvolutionRequirementKind.TowerTagCount:
                    return "拥有 " + requiredCount + " 座标签为 " + requiredTag + " 的塔";
                default:
                    return "未知条件";
            }
        }
    }

    [CreateAssetMenu(fileName = "Tower_New", menuName = "守望灯塔/Phase 1/Tower Data")]
    public sealed class TowerData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string towerId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private TowerStage stage = TowerStage.Basic;
        [SerializeField] private TowerData lineageRoot;
        [SerializeField] private GameObject towerPrefab;

        [Header("Progression")]
        [SerializeField, Min(1)] private int startingLevel = 1;
        [SerializeField, Min(1)] private int maxDirectUpgradeLevel = 2;
        [SerializeField] private TowerTag[] tags = new TowerTag[0];

        [Header("Economy")]
        [SerializeField, Min(0)] private int buildCost = 50;
        [SerializeField, Min(0)] private int upgradeCost = 30;
        [SerializeField, Min(0)] private int evolutionCost = 100;
        [SerializeField, Range(0f, 1f)] private float sellRefundRate = 0.7f;

        [Header("Attack values passed to the existing TowerAttack")]
        [SerializeField, Min(0)] private int baseDamage = 1;
        [SerializeField, Min(0.01f)] private float baseAttackInterval = 1f;
        [SerializeField] private int damageIncreasePerLevel = 1;
        [SerializeField, Min(0f)] private float attackIntervalDecreasePerLevel = 0.05f;
        [SerializeField, Min(0.01f)] private float minimumAttackInterval = 0.2f;

        [Header("Evolution")]
        [SerializeField] private TowerData[] evolutionPool = new TowerData[0];
        [SerializeField] private EvolutionRequirement[] evolutionRequirements = new EvolutionRequirement[0];

        public string TowerId { get { return towerId; } }
        public string DisplayName { get { return displayName; } }
        public string Description { get { return description; } }
        public TowerStage Stage { get { return stage; } }
        public TowerData LineageRoot { get { return lineageRoot == null ? this : lineageRoot; } }
        public GameObject TowerPrefab { get { return towerPrefab; } }
        public int StartingLevel { get { return startingLevel; } }
        public int MaxDirectUpgradeLevel { get { return maxDirectUpgradeLevel; } }
        public IReadOnlyList<TowerTag> Tags { get { return tags; } }
        public int BuildCost { get { return buildCost; } }
        public int UpgradeCost { get { return upgradeCost; } }
        public int EvolutionCost { get { return evolutionCost; } }
        public float SellRefundRate { get { return sellRefundRate; } }
        public int BaseDamage { get { return baseDamage; } }
        public float BaseAttackInterval { get { return baseAttackInterval; } }
        public int DamageIncreasePerLevel { get { return damageIncreasePerLevel; } }
        public float AttackIntervalDecreasePerLevel { get { return attackIntervalDecreasePerLevel; } }
        public float MinimumAttackInterval { get { return minimumAttackInterval; } }
        public IReadOnlyList<TowerData> EvolutionPool { get { return evolutionPool; } }
        public IReadOnlyList<EvolutionRequirement> EvolutionRequirements { get { return evolutionRequirements; } }

        public bool HasTag(TowerTag tag)
        {
            return Array.IndexOf(tags, tag) >= 0;
        }

        public bool AreEvolutionRequirementsMet(TowerRegistry registry)
        {
            for (int i = 0; i < evolutionRequirements.Length; i++)
            {
                EvolutionRequirement requirement = evolutionRequirements[i];
                if (requirement == null || !requirement.IsMet(registry))
                {
                    return false;
                }
            }

            return true;
        }

        public string GetRequirementStatus(TowerRegistry registry)
        {
            if (evolutionRequirements == null || evolutionRequirements.Length == 0)
            {
                return "[已满足] 无额外条件";
            }

            List<string> lines = new List<string>();
            for (int i = 0; i < evolutionRequirements.Length; i++)
            {
                EvolutionRequirement requirement = evolutionRequirements[i];
                lines.Add(requirement == null ? "[错误] 缺少条件配置" : requirement.GetStatusText(registry));
            }

            return string.Join("\n", lines.ToArray());
        }

        public void Configure(
            string id,
            string name,
            string details,
            TowerStage towerStage,
            TowerData root,
            GameObject prefab,
            int initialLevel,
            int maximumDirectLevel,
            TowerTag[] towerTags,
            int cost,
            int directUpgradeCost,
            int evolveCost,
            float refundRate,
            int damage,
            float interval,
            int damagePerLevel,
            float intervalReductionPerLevel,
            float minInterval)
        {
            towerId = id;
            displayName = name;
            description = details;
            stage = towerStage;
            lineageRoot = root;
            towerPrefab = prefab;
            startingLevel = Mathf.Max(1, initialLevel);
            maxDirectUpgradeLevel = Mathf.Max(startingLevel, maximumDirectLevel);
            tags = towerTags ?? new TowerTag[0];
            buildCost = Mathf.Max(0, cost);
            upgradeCost = Mathf.Max(0, directUpgradeCost);
            evolutionCost = Mathf.Max(0, evolveCost);
            sellRefundRate = Mathf.Clamp01(refundRate);
            baseDamage = Mathf.Max(0, damage);
            baseAttackInterval = Mathf.Max(0.01f, interval);
            damageIncreasePerLevel = damagePerLevel;
            attackIntervalDecreasePerLevel = Mathf.Max(0f, intervalReductionPerLevel);
            minimumAttackInterval = Mathf.Max(0.01f, minInterval);
        }

        public void SetEvolutionPool(TowerData[] pool)
        {
            evolutionPool = pool ?? new TowerData[0];
        }

        public void SetEvolutionRequirements(EvolutionRequirement[] requirements)
        {
            evolutionRequirements = requirements ?? new EvolutionRequirement[0];
        }
    }
}
