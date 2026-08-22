using System.Collections.Generic;
using UnityEngine;

public class BlessingManager : MonoBehaviour
{
    public static BlessingManager Instance;

    [Header("All Blessings")]
    public List<BlessingData> allBlessings = new List<BlessingData>();

    private List<BlessingData> currentChoices = new List<BlessingData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Debug.Log("BlessingManager 初始化成功");
    }

    public void Show3Choices()
    {
        Debug.Log("BlessingManager.Show3Choices 被调用");

        if (allBlessings == null || allBlessings.Count == 0)
        {
            Debug.LogWarning("BlessingManager 的 All Blessings 是空的，请拖入 BlessingData。");

            if (RunManager.Instance != null)
            {
                RunManager.Instance.OnBlessingFinished();
            }

            return;
        }

        currentChoices = GetRandomBlessings(3);

        Debug.Log("本次抽到赐福数量：" + currentChoices.Count);

        if (BlessingPanelUI.Instance != null)
        {
            BlessingPanelUI.Instance.Show(currentChoices);
        }
        else
        {
            Debug.LogError("场景中没有 BlessingPanelUI.Instance。请确认 BlessingPanelUI 对象是启用状态。");
        }
    }

    private List<BlessingData> GetRandomBlessings(int count)
    {
        List<BlessingData> pool = new List<BlessingData>(allBlessings);
        List<BlessingData> result = new List<BlessingData>();

        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            int index = Random.Range(0, pool.Count);

            result.Add(pool[index]);

            pool.RemoveAt(index);
        }

        return result;
    }

    public void ApplyBlessing(BlessingData data)
    {
        if (data == null)
        {
            Debug.LogWarning("ApplyBlessing 收到了空数据。");
            return;
        }

        if (BlessingSystem.Instance == null)
        {
            Debug.LogError("场景中没有 BlessingSystem。");
            return;
        }

        BlessingSystem.Instance.ApplyBlessing(data);

        Debug.Log("获得赐福：" + data.blessingName);

        if (RunManager.Instance != null)
        {
            RunManager.Instance.OnBlessingFinished();
        }
    }
}