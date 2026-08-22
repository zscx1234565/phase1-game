using System;
using System.Collections.Generic;
using UnityEngine;

public enum TowerTag
{
    None,
    SingleTarget,
    Area,
    Control,
    Mechanical,
    Fire,
    Hunter,
    Support,
    Forbidden,
    Ritual
}

public enum EvolutionRequirementType
{
    TowerLineageLevel,
    DifferentTowerLineages,
    TowerCountWithTag
}

[Serializable]
public class EvolutionRequirement
{
    [Header("Requirement Type")]
    public EvolutionRequirementType type = EvolutionRequirementType.TowerLineageLevel;

    [Header("Tower Lineage Requirement")]
    [Tooltip("需要哪一条塔系。高级塔会沿用 lineageRoot，因此高级形态仍可满足其基础塔系条件。")]
    public TowerData requiredTower;

    [Min(1)]
    public int requiredLevel = 2;

    [Header("Count Requirement")]
    [Min(1)]
    public int requiredCount = 1;

    public TowerTag requiredTag = TowerTag.None;

    public bool IsMet()
    {
        switch (type)
        {
            case EvolutionRequirementType.TowerLineageLevel:
                return requiredTower != null &&
                       TowerRegistry.HasTowerLineageAtLevel(
                           requiredTower.LineageRoot,
                           requiredLevel
                       );

            case EvolutionRequirementType.DifferentTowerLineages:
                return TowerRegistry.CountDistinctLineages() >= requiredCount;

            case EvolutionRequirementType.TowerCountWithTag:
                return TowerRegistry.CountTowersWithTag(requiredTag) >= requiredCount;

            default:
                return false;
        }
    }

    public string GetDescription()
    {
        switch (type)
        {
            case EvolutionRequirementType.TowerLineageLevel:
                if (requiredTower == null)
                    return "需要指定塔系（未配置）";

                return $"{requiredTower.LineageRoot.towerName} 达到 Lv.{requiredLevel}";

            case EvolutionRequirementType.DifferentTowerLineages:
                return $"拥有 {requiredCount} 种不同基础塔系";

            case EvolutionRequirementType.TowerCountWithTag:
                return $"拥有 {requiredCount} 座带有 [{requiredTag}] 标签的塔";

            default:
                return "未知条件";
        }
    }
}

[Serializable]
public class TowerEvolutionOption
{
    [Header("Evolution Target")]
    public TowerData targetTower;

    [TextArea(2, 4)]
    public string description;

    [Min(0)]
    public int evolutionCost = 80;

    [Min(0.01f)]
    public float weight = 1f;

    [Header("Unlock Requirements")]
    public List<EvolutionRequirement> requirements = new List<EvolutionRequirement>();

    public bool AreRequirementsMet()
    {
        if (requirements == null || requirements.Count == 0)
            return true;

        foreach (EvolutionRequirement requirement in requirements)
        {
            if (requirement == null)
                continue;

            if (!requirement.IsMet())
                return false;
        }

        return true;
    }
}

[CreateAssetMenu(
    fileName = "TowerData_New",
    menuName = "Guard Lighthouse/Tower Data"
)]
public class TowerData : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("唯一 ID，例如 engineer_bombard。正式内容中不要重复。")]
    public string towerId;

    public string towerName;

    [TextArea(2, 4)]
    public string description;

    public GameObject towerPrefab;

    [Tooltip("高级塔填写自己的基础塔资产；基础塔留空即可。")]
    public TowerData lineageRoot;

    [Header("Progression")]
    [Min(1)]
    public int startingLevel = 1;

    [Tooltip("普通金币升级最多升到这里。达到后若存在进化池，就进入成长瓶颈。")]
    [Min(1)]
    public int maxDirectUpgradeLevel = 2;

    [Header("Legacy Placement Compatibility")]
    [Tooltip("仅用于兼容旧的 TowerPlacementManager。当前正式方向仍使用固定 BuildSpot。")]
    [Min(0.05f)]
    public float placementRadius = 0.45f;

    [Header("Economy")]
    [Min(0)]
    public int cost = 50;

    [Min(0)]
    public int upgradeCost = 30;

    [Range(0f, 1f)]
    public float sellRefundRate = 0.7f;

    [Header("Direct Upgrade Stat Gain")]
    public int damageIncreasePerLevel = 1;
    public float attackIntervalDecreasePerLevel = 0.05f;
    public float minAttackInterval = 0.2f;

    [Header("Tags")]
    public List<TowerTag> tags = new List<TowerTag>();

    [Header("Evolution Pool")]
    [Tooltip("达到成长瓶颈后，从这里按权重随机抽取若干未来形态。")]
    public List<TowerEvolutionOption> evolutionPool = new List<TowerEvolutionOption>();

    public TowerData LineageRoot => lineageRoot != null ? lineageRoot : this;

    public bool HasTag(TowerTag tag)
    {
        return tags != null && tags.Contains(tag);
    }
}
