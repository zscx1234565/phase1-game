using UnityEngine;

public class BlessingSystem : MonoBehaviour
{
    public static BlessingSystem Instance;

    [Header("Damage Multipliers")]
    public float basicTowerDamageMultiplier = 1f;
    public float cannonTowerDamageMultiplier = 1f;

    [Header("Global Tower Multipliers")]
    public float globalAttackSpeedMultiplier = 1f;
    public float globalRangeMultiplier = 1f;

    [Header("Reward Multipliers")]
    public float nextWaveGoldMultiplier = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Debug.Log("BlessingSystem 初始化成功");
    }

    public void ApplyBlessing(BlessingData data)
    {
        if (data == null)
        {
            Debug.LogWarning("ApplyBlessing 收到了空 BlessingData。");
            return;
        }

        switch (data.blessingType)
        {
            case BlessingType.BasicTowerDamage:
                basicTowerDamageMultiplier += data.value;
                Debug.Log("基础塔伤害倍率：" + basicTowerDamageMultiplier);
                break;

            case BlessingType.CannonTowerDamage:
                cannonTowerDamageMultiplier += data.value;
                Debug.Log("炮塔伤害倍率：" + cannonTowerDamageMultiplier);
                break;

            case BlessingType.GlobalAttackSpeed:
                globalAttackSpeedMultiplier += data.value;
                Debug.Log("全局攻速倍率：" + globalAttackSpeedMultiplier);
                break;

            case BlessingType.GlobalRange:
                globalRangeMultiplier += data.value;
                Debug.Log("全局攻击范围倍率：" + globalRangeMultiplier);
                break;

            case BlessingType.InstantGold:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddGold(Mathf.RoundToInt(data.value));
                }
                break;

            case BlessingType.NextWaveGold:
                nextWaveGoldMultiplier += data.value;
                Debug.Log("下一波金币倍率：" + nextWaveGoldMultiplier);
                break;

            case BlessingType.Heal:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.playerLives += Mathf.RoundToInt(data.value);
                    Debug.Log("恢复生命：" + data.value);
                }
                break;

            case BlessingType.GainSanity:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.GainSanity(Mathf.RoundToInt(data.value));
                }
                break;
        }

        ApplyCost(data);
    }

    private void ApplyCost(BlessingData data)
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("场景中没有 GameManager，无法应用赐福代价。");
            return;
        }

        if (data.sanityCost > 0)
        {
            GameManager.Instance.LoseSanity(data.sanityCost);
        }

        if (data.hpCost > 0)
        {
            GameManager.Instance.LoseLife(data.hpCost);
        }
    }
}