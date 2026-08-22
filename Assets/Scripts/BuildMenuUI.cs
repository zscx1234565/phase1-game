using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class BuildButtonSlot
{
    public Button button;
    public TMP_Text buttonText;
}

public class BuildMenuUI : MonoBehaviour
{
    public static BuildMenuUI Instance;

    [Header("Panel")]
    public GameObject buildMenuPanel;

    [Header("Optional Header")]
    public TMP_Text titleText;

    [Header("Tower Buttons")]
    [Tooltip("建议先放 3 个按钮，对应当前职业的 3 种初始塔。")]
    public List<BuildButtonSlot> towerButtons = new List<BuildButtonSlot>();

    public Button cancelButton;

    private BuildSpot currentSpot;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (buildMenuPanel != null)
        {
            buildMenuPanel.SetActive(false);
        }

        for (int i = 0; i < towerButtons.Count; i++)
        {
            int capturedIndex = i;
            BuildButtonSlot slot = towerButtons[i];

            if (slot != null && slot.button != null)
            {
                slot.button.onClick.AddListener(
                    () => BuildTowerAtIndex(capturedIndex)
                );
            }
        }

        if (cancelButton != null)
        {
            cancelButton.onClick.AddListener(CloseMenu);
        }
    }

    // 兼容旧 UI 事件。固定塔位模式下必须先点击一个空 BuildSpot。
    public void OpenMenu()
    {
        Debug.Log("当前使用固定 BuildSpot 建造：请直接点击地图上的空建造点。");
    }

    public void OpenMenu(BuildSpot spot)
    {
        if (spot == null || spot.IsBuilt)
            return;

        currentSpot = spot;

        if (TowerActionUI.Instance != null)
        {
            TowerActionUI.Instance.CloseMenu();
        }

        if (buildMenuPanel != null)
        {
            buildMenuPanel.SetActive(true);
        }

        RefreshButtons();
    }

    public void CloseMenu()
    {
        currentSpot = null;

        if (buildMenuPanel != null)
        {
            buildMenuPanel.SetActive(false);
        }
    }

    private void BuildTowerAtIndex(int index)
    {
        if (currentSpot == null)
        {
            Debug.Log("请先点击一个空 BuildSpot。 ");
            return;
        }

        ProfessionData profession = GetActiveProfession();

        if (profession == null)
        {
            Debug.LogError("当前没有可用职业，请检查 RunContext.startingProfession。");
            return;
        }

        if (index < 0 || index >= profession.startingTowers.Count)
            return;

        TowerData towerData = profession.startingTowers[index];

        if (towerData == null)
        {
            Debug.LogError($"职业 {profession.professionName} 的第 {index + 1} 个初始塔为空。 ");
            return;
        }

        if (currentSpot.BuildTower(towerData))
        {
            CloseMenu();
        }
    }

    private void RefreshButtons()
    {
        ProfessionData profession = GetActiveProfession();

        if (titleText != null)
        {
            titleText.text = profession != null
                ? $"{profession.professionName} · 建造"
                : "未选择职业";
        }

        for (int i = 0; i < towerButtons.Count; i++)
        {
            BuildButtonSlot slot = towerButtons[i];

            if (slot == null || slot.button == null)
                continue;

            bool hasTower =
                profession != null &&
                profession.startingTowers != null &&
                i < profession.startingTowers.Count &&
                profession.startingTowers[i] != null;

            slot.button.gameObject.SetActive(hasTower);

            if (!hasTower)
                continue;

            TowerData data = profession.startingTowers[i];

            if (slot.buttonText != null)
            {
                slot.buttonText.text =
                    $"{data.towerName}\n{data.cost} 金币";
            }
        }
    }

    private ProfessionData GetActiveProfession()
    {
        return RunContext.Instance != null
            ? RunContext.Instance.ActiveProfession
            : null;
    }
}
