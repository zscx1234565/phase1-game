using UnityEngine;
using UnityEngine.EventSystems;

namespace GuardLighthouse.Phase1
{
    public sealed class BuildSpot : MonoBehaviour
    {
        [SerializeField] private Transform towerAnchor;
        [SerializeField] private Renderer spotRenderer;
        [SerializeField] private Color emptyColor = new Color(0.35f, 0.42f, 0.48f, 1f);
        [SerializeField] private Color occupiedColor = new Color(0.15f, 0.22f, 0.28f, 1f);

        private TowerBase currentTower;

        public TowerBase CurrentTower { get { return currentTower; } }
        public bool IsOccupied { get { return currentTower != null; } }

        private void Awake()
        {
            if (towerAnchor == null)
            {
                towerAnchor = transform;
            }
            if (spotRenderer == null)
            {
                spotRenderer = GetComponent<Renderer>();
            }
            RefreshVisual();
        }

        private void OnMouseDown()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (currentTower == null)
            {
                if (BuildMenuUI.Instance != null)
                {
                    BuildMenuUI.Instance.OpenMenu(this);
                }
            }
            else if (TowerActionUI.Instance != null)
            {
                TowerActionUI.Instance.OpenMenu(currentTower);
            }
        }

        public void ConfigureForGeneratedScene(Renderer renderer)
        {
            towerAnchor = transform;
            spotRenderer = renderer;
            RefreshVisual();
        }

        public bool BuildTower(TowerData data)
        {
            if (currentTower != null || data == null || data.TowerPrefab == null)
            {
                return false;
            }

            if (!Phase1EconomyBridge.TrySpend(data.BuildCost))
            {
                Debug.LogWarning("[Phase 1] Not enough gold to build " + data.DisplayName + ".");
                return false;
            }

            TowerBase tower;
            if (!TryInstantiateTower(data, data.BuildCost, out tower))
            {
                Phase1EconomyBridge.Add(data.BuildCost);
                return false;
            }

            currentTower = tower;
            RefreshVisual();
            return true;
        }

        public bool ReplaceTower(TowerBase oldTower, TowerData targetData, int newTotalInvested)
        {
            if (oldTower == null || oldTower != currentTower || targetData == null || targetData.TowerPrefab == null)
            {
                return false;
            }

            TowerBase replacement;
            if (!TryInstantiateTower(targetData, newTotalInvested, out replacement))
            {
                return false;
            }

            currentTower = replacement;
            Destroy(oldTower.gameObject);
            RefreshVisual();
            return true;
        }

        public void RemoveTower(TowerBase tower)
        {
            if (tower == null || tower != currentTower)
            {
                return;
            }

            currentTower = null;
            Destroy(tower.gameObject);
            RefreshVisual();
        }

        private bool TryInstantiateTower(TowerData data, int investedGold, out TowerBase tower)
        {
            tower = null;
            GameObject instance = Instantiate(data.TowerPrefab, towerAnchor.position, towerAnchor.rotation, towerAnchor);
            instance.name = data.DisplayName;
            tower = instance.GetComponentInChildren<TowerBase>(true);
            if (tower == null)
            {
                Debug.LogError("[Phase 1] Generated prefab for " + data.DisplayName + " is missing GuardLighthouse.Phase1.TowerBase.");
                Destroy(instance);
                return false;
            }

            tower.Initialize(data, this, investedGold);
            return true;
        }

        private void RefreshVisual()
        {
            if (spotRenderer != null && spotRenderer.sharedMaterial != null)
            {
                spotRenderer.material.color = currentTower == null ? emptyColor : occupiedColor;
            }
        }
    }
}
