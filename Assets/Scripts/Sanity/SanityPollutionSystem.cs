using UnityEngine;

public enum SanityPollutionStage
{
    Stable,
    Whispering,
    Corrupted,
    Broken
}

public class SanityPollutionSystem : MonoBehaviour
{
    public static SanityPollutionSystem Instance;

    [Header("Sanity Thresholds")]
    public int whisperingThreshold = 70;
    public int corruptedThreshold = 40;
    public int brokenThreshold = 20;

    [Header("Mutant Enemy Settings")]
    public int mutantCountWhenCorrupted = 1;
    public int mutantCountWhenBroken = 3;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Debug.Log("SanityPollutionSystem 初始化成功");
    }

    public SanityPollutionStage GetCurrentStage()
    {
        if (GameManager.Instance == null)
        {
            return SanityPollutionStage.Stable;
        }

        int sanity = GameManager.Instance.GetSanity();

        if (sanity < brokenThreshold)
        {
            return SanityPollutionStage.Broken;
        }

        if (sanity < corruptedThreshold)
        {
            return SanityPollutionStage.Corrupted;
        }

        if (sanity < whisperingThreshold)
        {
            return SanityPollutionStage.Whispering;
        }

        return SanityPollutionStage.Stable;
    }

    public int GetMutantEnemyCountForNextWave()
    {
        SanityPollutionStage stage = GetCurrentStage();

        switch (stage)
        {
            case SanityPollutionStage.Broken:
                return mutantCountWhenBroken;

            case SanityPollutionStage.Corrupted:
                return mutantCountWhenCorrupted;

            default:
                return 0;
        }
    }

    public string GetCurrentStageName()
    {
        SanityPollutionStage stage = GetCurrentStage();

        switch (stage)
        {
            case SanityPollutionStage.Stable:
                return "清醒";

            case SanityPollutionStage.Whispering:
                return "低语污染";

            case SanityPollutionStage.Corrupted:
                return "侵蚀污染";

            case SanityPollutionStage.Broken:
                return "崩坏污染";

            default:
                return "未知";
        }
    }
}