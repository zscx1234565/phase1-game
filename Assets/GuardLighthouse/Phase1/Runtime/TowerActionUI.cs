using UnityEngine;
using UnityEngine.UI;

namespace GuardLighthouse.Phase1
{
    public sealed class TowerActionUI : MonoBehaviour
    {
        public static TowerActionUI Instance { get; private set; }

        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text titleText;
        [SerializeField] private Text statusText;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private Text upgradeButtonText;
        [SerializeField] private Button sellButton;
        [SerializeField] private Text sellButtonText;
        [SerializeField] private RectTransform evolutionButtonRoot;
        [SerializeField] private Button closeButton;

        private TowerBase selectedTower;
        private int lastKnownGold = -1;

        public bool IsConfigured
        {
            get
            {
                return panelRoot != null && titleText != null && statusText != null &&
                       upgradeButton != null && upgradeButtonText != null &&
                       sellButton != null && sellButtonText != null &&
                       evolutionButtonRoot != null && closeButton != null;
            }
        }

        private void Awake()
        {
            Instance = this;
            if (upgradeButton != null)
            {
                upgradeButton.onClick.AddListener(UpgradeSelected);
            }
            if (sellButton != null)
            {
                sellButton.onClick.AddListener(SellSelected);
            }
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(CloseMenu);
            }
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void Start()
        {
            if (TowerRegistry.Instance != null)
            {
                TowerRegistry.Instance.Changed += HandleRegistryChanged;
            }
        }

        private void Update()
        {
            if (selectedTower == null)
            {
                return;
            }

            int gold = Phase1EconomyBridge.CurrentGold;
            if (gold != lastKnownGold)
            {
                Refresh();
            }
        }

        private void OnDestroy()
        {
            if (TowerRegistry.Instance != null)
            {
                TowerRegistry.Instance.Changed -= HandleRegistryChanged;
            }
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void ConfigureGeneratedUI(
            GameObject root,
            Text title,
            Text status,
            Button upgrade,
            Text upgradeLabel,
            Button sell,
            Text sellLabel,
            RectTransform evolutionRoot,
            Button close)
        {
            panelRoot = root;
            titleText = title;
            statusText = status;
            upgradeButton = upgrade;
            upgradeButtonText = upgradeLabel;
            sellButton = sell;
            sellButtonText = sellLabel;
            evolutionButtonRoot = evolutionRoot;
            closeButton = close;
        }

        public void OpenMenu(TowerBase tower)
        {
            if (!IsConfigured || tower == null || tower.Data == null)
            {
                Debug.LogError("[Phase 1] TowerActionUI is missing references or received an invalid tower.");
                return;
            }

            selectedTower = tower;
            selectedTower.EnsureEvolutionCandidates();
            panelRoot.SetActive(true);
            Refresh();
        }

        public void CloseMenu()
        {
            selectedTower = null;
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void Refresh()
        {
            if (selectedTower == null || selectedTower.Data == null)
            {
                CloseMenu();
                return;
            }

            lastKnownGold = Phase1EconomyBridge.CurrentGold;
            TowerData data = selectedTower.Data;
            titleText.text = data.DisplayName + "  Lv." + selectedTower.CurrentLevel;

            if (data.Stage == TowerStage.Advanced)
            {
                statusText.text = "高级形态\n" + data.Description;
            }
            else if (selectedTower.IsAtBottleneck)
            {
                statusText.text = "成长瓶颈\n建造并升级其他塔系以解锁未来形态";
            }
            else
            {
                statusText.text = "可直接升级。升级到 Lv." + data.MaxDirectUpgradeLevel + " 以显示未来形态";
            }

            bool canDirectUpgrade = selectedTower.CurrentLevel < data.MaxDirectUpgradeLevel;
            upgradeButton.gameObject.SetActive(canDirectUpgrade);
            upgradeButton.interactable = canDirectUpgrade && lastKnownGold >= data.UpgradeCost;
            upgradeButtonText.text = "升级  $" + data.UpgradeCost;

            sellButtonText.text = "出售  +$" + selectedTower.GetSellRefund();
            RebuildEvolutionButtons();
        }

        private void RebuildEvolutionButtons()
        {
            Phase1UIFactory.ClearChildren(evolutionButtonRoot);
            if (selectedTower == null || !selectedTower.IsAtBottleneck)
            {
                return;
            }

            selectedTower.EnsureEvolutionCandidates();
            for (int i = 0; i < selectedTower.EvolutionCandidates.Count; i++)
            {
                TowerData target = selectedTower.EvolutionCandidates[i];
                if (target == null)
                {
                    continue;
                }

                TowerData capturedTarget = target;
                bool unlocked = selectedTower.CanEvolveInto(target);
                string label = target.DisplayName + "  $" + target.EvolutionCost + "\n" +
                               target.GetRequirementStatus(TowerRegistry.Instance);
                Button button = Phase1UIFactory.CreateButton(
                    evolutionButtonRoot,
                    label,
                    unlocked
                        ? new Color(0.18f, 0.48f, 0.30f, 0.98f)
                        : new Color(0.34f, 0.28f, 0.27f, 0.98f));
                button.interactable = unlocked && lastKnownGold >= target.EvolutionCost;
                button.onClick.AddListener(() => EvolveSelected(capturedTarget));
            }
        }

        private void UpgradeSelected()
        {
            if (selectedTower != null)
            {
                selectedTower.TryUpgrade();
                Refresh();
            }
        }

        private void SellSelected()
        {
            if (selectedTower == null)
            {
                return;
            }

            TowerBase tower = selectedTower;
            CloseMenu();
            tower.Sell();
        }

        private void EvolveSelected(TowerData target)
        {
            if (selectedTower != null && selectedTower.TryEvolve(target))
            {
                CloseMenu();
            }
            else
            {
                Refresh();
            }
        }

        private void HandleRegistryChanged()
        {
            if (selectedTower != null)
            {
                Refresh();
            }
        }
    }
}
