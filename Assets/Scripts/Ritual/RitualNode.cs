using UnityEngine;

public class RitualNode : MonoBehaviour
{
    [Header("Node Identity")]
    [SerializeField] private string nodeId = "A";

    [Header("Optional Visual")]
    public SpriteRenderer nodeRenderer;
    public Color emptyColor = new Color(0.35f, 0.35f, 0.45f, 0.7f);
    public Color occupiedColor = new Color(0.4f, 0.85f, 1f, 1f);

    private RitualTower currentTower;

    public string NodeId => nodeId;
    public RitualTower CurrentTower => currentTower;
    public bool IsOccupied => currentTower != null;

    private void Awake()
    {
        RefreshVisual();
    }

    public bool RegisterTower(RitualTower tower)
    {
        if (tower == null)
            return false;

        if (currentTower != null && currentTower != tower)
        {
            Debug.LogWarning(
                "法阵节点 " + nodeId +
                " 已经存在塔，无法重复登记。"
            );

            return false;
        }

        currentTower = tower;

        RefreshVisual();
        NotifyRitualSystem();

        Debug.Log(
            "塔 " + tower.gameObject.name +
            " 已登记到法阵节点 " + nodeId
        );

        return true;
    }

    public void UnregisterTower(RitualTower tower)
    {
        if (tower == null)
            return;

        if (currentTower != tower)
            return;

        currentTower = null;

        RefreshVisual();
        NotifyRitualSystem();

        Debug.Log("法阵节点 " + nodeId + " 已释放");
    }

    public RitualElement GetElement()
    {
        if (currentTower == null)
            return RitualElement.None;

        return currentTower.Element;
    }

    public RitualTowerQuality GetTowerQuality()
    {
        if (currentTower == null)
            return RitualTowerQuality.Common;

        return currentTower.Quality;
    }

    private void RefreshVisual()
    {
        if (nodeRenderer == null)
            return;

        nodeRenderer.color = IsOccupied
            ? occupiedColor
            : emptyColor;
    }

    private void NotifyRitualSystem()
    {
        if (RitualFormationManager.Instance != null)
        {
            RitualFormationManager.Instance.RefreshAllFormations();
        }
    }
}