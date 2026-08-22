using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TowerBase : MonoBehaviour
{
    [Header("Tower Data")]
    public TowerData towerData;

    [Header("Runtime Progression")]
    [SerializeField]
    private int level = 1;

    [Tooltip("达到成长瓶颈后，最多展示几个随机未来形态。")]
    [Range(1, 4)]
    public int evolutionChoiceCount = 3;

    private int totalInvestedCost;
    private TowerAttack towerAttack;
    private BuildSpot ownerBuildSpot;
    private bool isRegistered;

    private readonly List<TowerEvolutionOption> rolledEvolutionOptions =
        new List<TowerEvolutionOption>();

    public int Level => level;
    public TowerData Data => towerData;
    public BuildSpot OwnerBuildSpot => ownerBuildSpot;

    public bool CanDirectUpgrade =>
        towerData != null && level < towerData.maxDirectUpgradeLevel;

    public bool IsAtEvolutionBottleneck =>
        towerData != null &&
        !CanDirectUpgrade &&
        towerData.evolutionPool != null &&
        towerData.evolutionPool.Count > 0;

    private void Awake()
    {
        towerAttack = GetComponent<TowerAttack>();
    }

    // 兼容旧 TowerPlacementManager。当前正式玩法仍以固定 BuildSpot 为准。
    public void Initialize(TowerData data)
    {
        Initialize(data, null);
    }

    public void Initialize(TowerData data, BuildSpot buildSpot)
    {
        int initialInvestment = data != null ? data.cost : 0;
        int initialLevel = data != null ? data.startingLevel : 1;

        Initialize(data, buildSpot, initialInvestment, initialLevel);
    }

    public void Initialize(
        TowerData data,
        BuildSpot buildSpot,
        int inheritedInvestment,
        int startingLevel
    )
    {
        if (data == null)
        {
            Debug.LogError($"{name} Initialize 失败：TowerData 为空！");
            return;
        }

        if (isRegistered)
        {
            TowerRegistry.Unregister(this);
            isRegistered = false;
        }

        towerData = data;
        ownerBuildSpot = buildSpot;
        level = Mathf.Max(1, startingLevel);
        totalInvestedCost = Mathf.Max(0, inheritedInvestment);
        rolledEvolutionOptions.Clear();

        towerAttack = GetComponent<TowerAttack>();

        if (towerAttack == null)
        {
            Debug.LogError($"{name} 缺少 TowerAttack，无法初始化 TowerBase！");
        }

        TowerRegistry.Register(this);
        isRegistered = true;

        if (IsAtEvolutionBottleneck)
        {
            EnsureEvolutionOptionsRolled();
        }
    }

    private void OnDestroy()
    {
        if (isRegistered)
        {
            TowerRegistry.Unregister(this);
            isRegistered = false;
        }

        if (ownerBuildSpot != null)
        {
            ownerBuildSpot.HandleTowerDestroyed(this);
        }
    }

    private void OnMouseDown()
    {
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (TowerActionUI.Instance == null)
        {
            Debug.LogError("场景中没有 TowerActionUI！");
            return;
        }

        TowerActionUI.Instance.OpenMenu(ownerBuildSpot, this);
    }

    public int GetUpgradeCost()
    {
        return towerData != null ? towerData.upgradeCost : 0;
    }

    public int GetSellRefund()
    {
        if (towerData == null)
            return 0;

        return Mathf.RoundToInt(totalInvestedCost * towerData.sellRefundRate);
    }

    public bool UpgradeTower()
    {
        if (towerData == null)
        {
            Debug.LogError("UpgradeTower 失败：towerData 为空！");
            return false;
        }

        if (!CanDirectUpgrade)
        {
            Debug.Log($"{towerData.towerName} 已达到当前形态的成长瓶颈。");
            EnsureEvolutionOptionsRolled();
            return false;
        }

        if (towerAttack == null)
        {
            Debug.LogError("UpgradeTower 失败：TowerAttack 不存在！");
            return false;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("UpgradeTower 失败：GameManager 不存在！");
            return false;
        }

        int cost = GetUpgradeCost();

        if (!GameManager.Instance.SpendGold(cost))
        {
            Debug.Log($"金币不足，无法升级 {towerData.towerName}");
            return false;
        }

        level++;
        totalInvestedCost += cost;

        int newDamage = towerAttack.damage + towerData.damageIncreasePerLevel;

        float newInterval =
            towerAttack.attackInterval - towerData.attackIntervalDecreasePerLevel;

        newInterval = Mathf.Max(newInterval, towerData.minAttackInterval);

        towerAttack.SetStats(newDamage, newInterval);

        Debug.Log(
            $"{towerData.towerName} 升级成功，当前 Lv.{level}。" +
            $" 伤害={newDamage}，攻击间隔={newInterval:F2}"
        );

        if (IsAtEvolutionBottleneck)
        {
            EnsureEvolutionOptionsRolled();
            Debug.Log($"{towerData.towerName} 已达到成长瓶颈，新的进化路线已出现。 ");
        }

        TowerRegistry.NotifyTowerProgressChanged();
        return true;
    }

    public IReadOnlyList<TowerEvolutionOption> GetEvolutionOptions()
    {
        EnsureEvolutionOptionsRolled();
        return rolledEvolutionOptions;
    }

    public bool TryEvolve(TowerEvolutionOption option)
    {
        if (option == null || option.targetTower == null)
        {
            Debug.LogError("进化失败：目标进化数据为空。");
            return false;
        }

        EnsureEvolutionOptionsRolled();

        if (!rolledEvolutionOptions.Contains(option))
        {
            Debug.LogError("进化失败：该路线不属于这座塔本局抽到的未来形态。");
            return false;
        }

        if (!option.AreRequirementsMet())
        {
            Debug.Log("进化条件尚未满足。 ");
            return false;
        }

        if (ownerBuildSpot == null)
        {
            Debug.LogError("进化失败：这座塔没有所属 BuildSpot。");
            return false;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("进化失败：GameManager 不存在。");
            return false;
        }

        if (!GameManager.Instance.SpendGold(option.evolutionCost))
        {
            Debug.Log($"金币不足，进化需要 {option.evolutionCost} 金币。");
            return false;
        }

        int inheritedInvestment = totalInvestedCost + option.evolutionCost;

        TowerBase evolvedTower;
        bool success = ownerBuildSpot.ReplaceTower(
            this,
            option.targetTower,
            inheritedInvestment,
            out evolvedTower
        );

        if (!success)
        {
            GameManager.Instance.AddGold(option.evolutionCost);
            return false;
        }

        Debug.Log(
            $"{towerData.towerName} 已进化为 {option.targetTower.towerName}！"
        );

        return true;
    }

    public void SellTower()
    {
        if (towerData == null)
        {
            Debug.LogError("SellTower 失败：towerData 为空！");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("SellTower 失败：GameManager 不存在！");
            return;
        }

        int refund = GetSellRefund();
        GameManager.Instance.AddGold(refund);

        if (ownerBuildSpot != null)
        {
            ownerBuildSpot.ClearBuiltTower();
        }

        Debug.Log($"{towerData.towerName} 已卖出，返还金币 {refund}");
        Destroy(gameObject);
    }

    private void EnsureEvolutionOptionsRolled()
    {
        if (!IsAtEvolutionBottleneck)
            return;

        if (rolledEvolutionOptions.Count > 0)
            return;

        List<TowerEvolutionOption> pool = new List<TowerEvolutionOption>();
        HashSet<TowerData> seenTargets = new HashSet<TowerData>();

        foreach (TowerEvolutionOption option in towerData.evolutionPool)
        {
            if (option == null || option.targetTower == null)
                continue;

            if (seenTargets.Add(option.targetTower))
            {
                pool.Add(option);
            }
        }

        int drawCount = Mathf.Min(evolutionChoiceCount, pool.Count);

        for (int i = 0; i < drawCount; i++)
        {
            TowerEvolutionOption picked = DrawWeightedOption(pool);

            if (picked == null)
                break;

            rolledEvolutionOptions.Add(picked);
            pool.Remove(picked);
        }
    }

    private TowerEvolutionOption DrawWeightedOption(List<TowerEvolutionOption> pool)
    {
        if (pool == null || pool.Count == 0)
            return null;

        double totalWeight = 0d;

        foreach (TowerEvolutionOption option in pool)
        {
            totalWeight += Mathf.Max(0.01f, option.weight);
        }

        double randomValue;

        if (RunContext.Instance != null)
        {
            randomValue =
                RunContext.Instance.NextDouble(RunRandomChannel.Evolution) * totalWeight;
        }
        else
        {
            randomValue = UnityEngine.Random.value * totalWeight;
        }

        double cursor = 0d;

        foreach (TowerEvolutionOption option in pool)
        {
            cursor += Mathf.Max(0.01f, option.weight);

            if (randomValue <= cursor)
            {
                return option;
            }
        }

        return pool[pool.Count - 1];
    }
}
