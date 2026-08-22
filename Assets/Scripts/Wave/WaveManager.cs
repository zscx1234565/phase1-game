using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("References")]
    public EnemySpawner enemySpawner;

    [Header("Wave Data")]
    public bool useWaveDataList = true;
    public List<WaveData> waveDataList = new List<WaveData>();

    [Header("Fallback Wave Settings")]
    public int currentWave = 0;
    public int baseEnemyCount = 5;
    public int enemyIncreasePerWave = 3;

    [Header("Sanity Pollution")]
    public bool useSanityPollution = true;

    [Header("Boss Warning")]
    public string bossWarningMessage = "某种巨大之物正在靠近";

    private bool waveInProgress = false;

    public bool WaveInProgress => waveInProgress;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (!waveInProgress) return;

        bool spawnerFinished = enemySpawner != null && !enemySpawner.IsSpawning;
        bool noEnemyLeft = GameObject.FindGameObjectsWithTag("Enemy").Length == 0;

        if (spawnerFinished && noEnemyLeft)
        {
            waveInProgress = false;

            Debug.Log("第 " + currentWave + " 波结束");

            if (RunManager.Instance != null)
            {
                RunManager.Instance.OnWaveFinished();
            }
        }
    }

    public void StartNextWave()
    {
        if (RunManager.Instance != null && !RunManager.Instance.IsCombat())
        {
            Debug.Log("当前不是战斗阶段，WaveManager 不会开始刷怪。");
            return;
        }

        if (waveInProgress)
        {
            Debug.Log("当前波次还没结束，不能开始下一波。");
            return;
        }

        if (enemySpawner == null)
        {
            Debug.LogError("WaveManager 没有设置 enemySpawner！");
            return;
        }

        currentWave++;

        WaveData waveData = GetWaveDataForWave(currentWave);

        int normalEnemyCount = GetNormalEnemyCountForWave(currentWave);
        int mutantEnemyCount = GetMutantEnemyCountForWave(currentWave);
        int bossEnemyCount = GetBossEnemyCountForWave(currentWave);

        float spawnInterval = GetSpawnIntervalForWave(waveData);
        float enemyHealthMultiplier = GetEnemyHealthMultiplierForWave(waveData);
        float enemySpeedMultiplier = GetEnemySpeedMultiplierForWave(waveData);
        float goldRewardMultiplier = GetGoldRewardMultiplierForWave(waveData);

        Debug.Log("开始第 " + currentWave + " 波：" + GetWaveNameForWave(currentWave));
        Debug.Log("普通怪数量：" + normalEnemyCount);
        Debug.Log("畸变怪数量：" + mutantEnemyCount);
        Debug.Log("Boss 数量：" + bossEnemyCount);
        Debug.Log("本波特性：" + GetTraitTextForWave(waveData));

        if (SanityPollutionSystem.Instance != null)
        {
            Debug.Log("当前理智污染阶段：" + SanityPollutionSystem.Instance.GetCurrentStageName());
        }

        if (bossEnemyCount > 0)
        {
            ShowBossWarning();
        }

        waveInProgress = true;

        enemySpawner.StartSpawnWave(
            normalEnemyCount,
            mutantEnemyCount,
            bossEnemyCount,
            spawnInterval,
            enemyHealthMultiplier,
            enemySpeedMultiplier,
            goldRewardMultiplier
        );
    }

    private void ShowBossWarning()
    {
        if (BossWarningUI.Instance != null)
        {
            BossWarningUI.Instance.ShowWarning(bossWarningMessage);
        }
        else
        {
            Debug.LogWarning("本波有 Boss，但场景中没有 BossWarningUI。");
        }
    }

    private WaveData GetWaveDataForWave(int wave)
    {
        if (!useWaveDataList)
            return null;

        if (waveDataList == null)
            return null;

        int index = wave - 1;

        if (index < 0 || index >= waveDataList.Count)
            return null;

        return waveDataList[index];
    }

    private int GetNormalEnemyCountForWave(int wave)
    {
        WaveData data = GetWaveDataForWave(wave);

        if (data != null)
        {
            return data.normalEnemyCount;
        }

        return baseEnemyCount + (wave - 1) * enemyIncreasePerWave;
    }

    private int GetBaseMutantEnemyCountForWave(int wave)
    {
        WaveData data = GetWaveDataForWave(wave);

        if (data != null)
        {
            return data.baseMutantEnemyCount;
        }

        return 0;
    }

    private int GetSanityMutantEnemyCountForWave(WaveData data)
    {
        if (!useSanityPollution)
            return 0;

        if (data != null && !data.addSanityMutants)
            return 0;

        if (SanityPollutionSystem.Instance == null)
            return 0;

        return SanityPollutionSystem.Instance.GetMutantEnemyCountForNextWave();
    }

    private int GetMutantEnemyCountForWave(int wave)
    {
        WaveData data = GetWaveDataForWave(wave);

        int baseMutants = GetBaseMutantEnemyCountForWave(wave);
        int sanityMutants = GetSanityMutantEnemyCountForWave(data);

        return baseMutants + sanityMutants;
    }

    private int GetBossEnemyCountForWave(int wave)
    {
        WaveData data = GetWaveDataForWave(wave);

        if (data != null)
        {
            return data.bossEnemyCount;
        }

        return 0;
    }

    private float GetSpawnIntervalForWave(WaveData data)
    {
        if (data != null && data.spawnInterval > 0f)
        {
            return data.spawnInterval;
        }

        if (enemySpawner != null)
        {
            return enemySpawner.spawnInterval;
        }

        return 1f;
    }

    private float GetEnemySpeedMultiplierForWave(WaveData data)
    {
        if (data != null && data.enemySpeedMultiplier > 0f)
        {
            return data.enemySpeedMultiplier;
        }

        return 1f;
    }

    private float GetEnemyHealthMultiplierForWave(WaveData data)
    {
        if (data != null && data.enemyHealthMultiplier > 0f)
        {
            return data.enemyHealthMultiplier;
        }

        return 1f;
    }

    private float GetGoldRewardMultiplierForWave(WaveData data)
    {
        if (data != null && data.goldRewardMultiplier >= 0f)
        {
            return data.goldRewardMultiplier;
        }

        return 1f;
    }

    public string GetWaveNameForWave(int wave)
    {
        WaveData data = GetWaveDataForWave(wave);

        if (data != null && !string.IsNullOrEmpty(data.waveName))
        {
            return data.waveName;
        }

        return "无名敌潮";
    }

    public string GetTraitTextForWave(WaveData data)
    {
        if (data == null)
        {
            return "标准敌潮";
        }

        List<string> traits = new List<string>();

        if (!string.IsNullOrEmpty(data.description))
        {
            traits.Add(data.description);
        }

        if (Mathf.Abs(data.enemySpeedMultiplier - 1f) > 0.001f)
        {
            traits.Add("敌人速度 " + FormatMultiplier(data.enemySpeedMultiplier));
        }

        if (Mathf.Abs(data.enemyHealthMultiplier - 1f) > 0.001f)
        {
            traits.Add("敌人生命 " + FormatMultiplier(data.enemyHealthMultiplier));
        }

        if (Mathf.Abs(data.goldRewardMultiplier - 1f) > 0.001f)
        {
            traits.Add("金币奖励 " + FormatMultiplier(data.goldRewardMultiplier));
        }

        if (data.bossEnemyCount > 0)
        {
            traits.Add("Boss 来袭");
        }

        if (traits.Count == 0)
        {
            return "无特殊特性";
        }

        return string.Join(" / ", traits);
    }

    private string FormatMultiplier(float multiplier)
    {
        int percent = Mathf.RoundToInt((multiplier - 1f) * 100f);

        if (percent > 0)
        {
            return "+" + percent + "%";
        }

        return percent + "%";
    }

    public string GetNextWavePreviewText()
    {
        int nextWave = currentWave + 1;

        WaveData data = GetWaveDataForWave(nextWave);

        int normalCount = GetNormalEnemyCountForWave(nextWave);
        int mutantCount = GetMutantEnemyCountForWave(nextWave);
        int bossCount = GetBossEnemyCountForWave(nextWave);

        string preview =
            "下波预告" +
            "\n第 " + nextWave + " 波：" + GetWaveNameForWave(nextWave) +
            "\n普通怪：" + normalCount +
            "\n畸变怪：" + mutantCount;

        if (bossCount > 0)
        {
            preview += "\nBoss：" + bossCount;
        }

        preview += "\n特性：" + GetTraitTextForWave(data);

        return preview;
    }

    public int GetCurrentWave()
    {
        return currentWave;
    }

    public int GetNextWaveEnemyCount()
    {
        return GetNormalEnemyCountForWave(currentWave + 1);
    }

    public int GetNextWaveMutantEnemyCount()
    {
        return GetMutantEnemyCountForWave(currentWave + 1);
    }

    public int GetNextWaveBossEnemyCount()
    {
        return GetBossEnemyCountForWave(currentWave + 1);
    }
}