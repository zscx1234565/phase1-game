using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class EvolutionChoiceUI
{
    public Button button;
    public TMP_Text buttonText;
}

public class TowerActionUI : MonoBehaviour
{
    public static TowerActionUI Instance;

    [Header("Panel")]
    public GameObject towerActionPanel;

    [Header("Tower Info")]
    public TMP_Text towerNameText;
    public TMP_Text statusText;

    [Header("Basic Actions")]
    public Button upgradeButton;
    public Button sellButton;
    public Button cancelButton;

    public TMP_Text upgradeButtonText;
    public TMP_Text sellButtonText;

    [Header("Evolution")]
    public GameObject evolutionPanel;

    [Tooltip("建议配置 3 个按钮，对应本局随机抽到的 3 个未来形态。")]
    public List<EvolutionChoiceUI> evolutionChoices =
        new List<EvolutionChoiceUI>();

    private BuildSpot currentSpot;
    private TowerBase currentTower;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (towerActionPanel != null)
        {
            towerActionPanel.SetActive(false);
        }

        if (upgradeButton != null)
            upgradeButton.onClick.AddListener(OnClickUpgrade);

        if (sellButton != null)
            sellButton.onClick.AddListener(OnClickSell);

        if (cancelButton != null)
            cancelButton.onClick.AddListener(CloseMenu);

        for (int i = 0; i < evolutionChoices.Count; i++)
        {
            int capturedIndex = i;
            EvolutionChoiceUI choice = evolutionChoices[i];

            if (choice != null && choice.button != null)
            {
                choice.button.onClick.AddListener(
                    () => OnClickEvolution(capturedIndex)
                );
            }
        }

        TowerRegistry.OnChanged += HandleTowerRegistryChanged;
    }

    private void OnDestroy()
    {
        TowerRegistry.OnChanged -= HandleTowerRegistryChanged;

        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void OpenMenu(BuildSpot spot, TowerBase tower)
    {
        currentSpot = spot;
        currentTower = tower;

        if (BuildMenuUI.Instance != null)
        {
            BuildMenuUI.Instance.CloseMenu();
        }

        if (towerActionPanel != null)
        {
            towerActionPanel.SetActive(true);
        }

        RefreshUI();
    }

    public void OpenMenu(TowerBase tower)
    {
        OpenMenu(tower != null ? tower.OwnerBuildSpot : null, tower);
    }

    public void CloseMenu()
    {
        currentSpot = null;
        currentTower = null;

        if (towerActionPanel != null)
        {
            towerActionPanel.SetActive(false);
        }
    }

    private void RefreshUI()
    {
        if (currentTower == null || currentTower.Data == null)
        {
            CloseMenu();
            return;
        }

        TowerData data = currentTower.Data;

        if (towerNameText != null)
        {
            towerNameText.text = $"{data.towerName}  Lv.{currentTower.Level}";
        }

        if (sellButtonText != null)
        {
            sellButtonText.text = $"出售 (+{currentTower.GetSellRefund()})";
        }

        bool canUpgrade = currentTower.CanDirectUpgrade;

        if (upgradeButton != null)
        {
            upgradeButton.gameObject.SetActive(canUpgrade);
        }

        if (canUpgrade && upgradeButtonText != null)
        {
            upgradeButtonText.text =
                $"升级至 Lv.{currentTower.Level + 1} ({currentTower.GetUpgradeCost()} 金币)";
        }

        if (currentTower.IsAtEvolutionBottleneck)
        {
            if (statusText != null)
            {
                statusText.text =
                    "成长瓶颈：选择一个未来形态，并建设防御体系来满足它的解锁条件。";
            }

            ShowEvolutionChoices();
        }
        else
        {
            if (evolutionPanel != null)
            {
                evolutionPanel.SetActive(false);
            }

            if (statusText != null)
            {
                if (canUpgrade)
                {
                    statusText.text = "当前仍可进行基础成长。";
                }
                else
                {
                    statusText.text = "已达到当前原型的最高成长阶段。";
                }
            }
        }
    }

    private void ShowEvolutionChoices()
    {
        if (evolutionPanel != null)
        {
            evolutionPanel.SetActive(true);
        }

        IReadOnlyList<TowerEvolutionOption> options =
            currentTower.GetEvolutionOptions();

        for (int i = 0; i < evolutionChoices.Count; i++)
        {
            EvolutionChoiceUI ui = evolutionChoices[i];

            if (ui == null || ui.button == null)
                continue;

            bool hasOption = i < options.Count && options[i] != null;
            ui.button.gameObject.SetActive(hasOption);

            if (!hasOption)
                continue;

            TowerEvolutionOption option = options[i];
            bool unlocked = option.AreRequirementsMet();

            ui.button.interactable = unlocked;

            if (ui.buttonText != null)
            {
                ui.buttonText.text = BuildEvolutionText(option, unlocked);
            }
        }
    }

    private string BuildEvolutionText(
        TowerEvolutionOption option,
        bool unlocked
    )
    {
        StringBuilder builder = new StringBuilder();

        string targetName = option.targetTower != null
            ? option.targetTower.towerName
            : "未配置目标";

        builder.AppendLine(targetName);

        if (!string.IsNullOrWhiteSpace(option.description))
        {
            builder.AppendLine(option.description);
        }

        builder.AppendLine($"进化：{option.evolutionCost} 金币");

        if (option.requirements == null || option.requirements.Count == 0)
        {
            builder.Append("✓ 无额外条件");
        }
        else
        {
            foreach (EvolutionRequirement requirement in option.requirements)
            {
                if (requirement == null)
                    continue;

                builder.Append(requirement.IsMet() ? "✓ " : "✗ ");
                builder.AppendLine(requirement.GetDescription());
            }
        }

        if (unlocked)
        {
            builder.Append("\n【已解锁】");
        }

        return builder.ToString().TrimEnd();
    }

    private void OnClickUpgrade()
    {
        if (currentTower == null)
            return;

        currentTower.UpgradeTower();
        RefreshUI();
    }

    private void OnClickSell()
    {
        if (currentTower == null)
            return;

        currentTower.SellTower();
        CloseMenu();
    }

    private void OnClickEvolution(int index)
    {
        if (currentTower == null)
            return;

        IReadOnlyList<TowerEvolutionOption> options =
            currentTower.GetEvolutionOptions();

        if (index < 0 || index >= options.Count)
            return;

        bool success = currentTower.TryEvolve(options[index]);

        if (success)
        {
            CloseMenu();
        }
        else
        {
            RefreshUI();
        }
    }

    private void HandleTowerRegistryChanged()
    {
        if (currentTower != null &&
            towerActionPanel != null &&
            towerActionPanel.activeSelf)
        {
            RefreshUI();
        }
    }
}
