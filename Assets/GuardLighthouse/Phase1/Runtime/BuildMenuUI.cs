using UnityEngine;
using UnityEngine.UI;

namespace GuardLighthouse.Phase1
{
    public sealed class BuildMenuUI : MonoBehaviour
    {
        public static BuildMenuUI Instance { get; private set; }

        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text titleText;
        [SerializeField] private RectTransform towerButtonRoot;
        [SerializeField] private Button closeButton;
        [SerializeField] private ProfessionData professionOverride;

        private BuildSpot selectedSpot;

        public bool IsConfigured
        {
            get { return panelRoot != null && titleText != null && towerButtonRoot != null && closeButton != null; }
        }

        private void Awake()
        {
            Instance = this;
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(CloseMenu);
            }
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void ConfigureGeneratedUI(GameObject root, Text title, RectTransform buttonRoot, Button close, ProfessionData profession)
        {
            panelRoot = root;
            titleText = title;
            towerButtonRoot = buttonRoot;
            closeButton = close;
            professionOverride = profession;
        }

        public void OpenMenu(BuildSpot spot)
        {
            selectedSpot = spot;
            ProfessionData profession = professionOverride;
            if (profession == null && RunContext.Instance != null)
            {
                profession = RunContext.Instance.StartingProfession;
            }

            if (!IsConfigured || selectedSpot == null || profession == null)
            {
                Debug.LogError("[Phase 1] BuildMenuUI 缺少 UI 引用、BuildSpot 或 ProfessionData。");
                return;
            }

            titleText.text = "建造 - " + profession.DisplayName;
            RebuildTowerButtons(profession);
            panelRoot.SetActive(true);
        }

        public void CloseMenu()
        {
            selectedSpot = null;
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void RebuildTowerButtons(ProfessionData profession)
        {
            Phase1UIFactory.ClearChildren(towerButtonRoot);
            for (int i = 0; i < profession.StartingTowers.Count; i++)
            {
                TowerData tower = profession.StartingTowers[i];
                if (tower == null)
                {
                    continue;
                }

                TowerData capturedTower = tower;
                string label = tower.DisplayName + "  $" + tower.BuildCost + "\n" + tower.Description;
                Button button = Phase1UIFactory.CreateButton(
                    towerButtonRoot,
                    label,
                    new Color(0.18f, 0.38f, 0.48f, 0.96f));
                button.interactable = Phase1EconomyBridge.CurrentGold >= tower.BuildCost;
                button.onClick.AddListener(() => BuildSelected(capturedTower));
            }
        }

        private void BuildSelected(TowerData tower)
        {
            if (selectedSpot != null && selectedSpot.BuildTower(tower))
            {
                CloseMenu();
            }
            else
            {
                ProfessionData profession = professionOverride;
                if (profession == null && RunContext.Instance != null)
                {
                    profession = RunContext.Instance.StartingProfession;
                }
                if (profession != null)
                {
                    RebuildTowerButtons(profession);
                }
            }
        }
    }
}
