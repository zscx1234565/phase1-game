using System.Collections.Generic;
using UnityEngine;

public class BlessingPanelUI : MonoBehaviour
{
    public static BlessingPanelUI Instance;

    [Header("Panel")]
    public GameObject panel;

    [Header("Cards")]
    public BlessingCardUI card1;
    public BlessingCardUI card2;
    public BlessingCardUI card3;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Debug.Log("BlessingPanelUI 初始化成功");

        if (panel != null)
        {
            panel.SetActive(false);
        }
        else
        {
            Debug.LogError("BlessingPanelUI 没有绑定 panel！");
        }
    }

    public void Show(List<BlessingData> blessings)
    {
        Debug.Log("BlessingPanelUI.Show 被调用");

        if (panel == null)
        {
            Debug.LogError("BlessingPanelUI 的 panel 是空的！");
            return;
        }

        panel.SetActive(true);

        ClearAllCards();

        if (blessings == null || blessings.Count == 0)
        {
            Debug.LogWarning("没有可显示的 Blessing。");
            return;
        }

        Debug.Log("显示赐福数量：" + blessings.Count);

        if (blessings.Count > 0 && card1 != null)
        {
            card1.Setup(blessings[0]);
        }

        if (blessings.Count > 1 && card2 != null)
        {
            card2.Setup(blessings[1]);
        }

        if (blessings.Count > 2 && card3 != null)
        {
            card3.Setup(blessings[2]);
        }
    }

    public void Hide()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    private void ClearAllCards()
    {
        if (card1 != null) card1.Clear();
        if (card2 != null) card2.Clear();
        if (card3 != null) card3.Clear();
    }
}