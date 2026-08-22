using System.Collections;
using UnityEngine;

public class RitualTower : MonoBehaviour
{
    [Header("Ritual Identity")]
    public RitualElement element = RitualElement.None;
    public RitualTowerQuality quality = RitualTowerQuality.Common;

    [Header("Node Registration")]
    public float nodeSearchRadius = 0.75f;

    private RitualNode currentNode;
    private bool isRegistered;

    public RitualElement Element => element;
    public RitualTowerQuality Quality => quality;
    public RitualNode CurrentNode => currentNode;

    public int LoadCost => (int)quality;

    private IEnumerator Start()
    {
        // 等待一帧，确保塔已经完成初始化和位置设置。
        yield return null;

        RegisterToNearestNode();
    }

    public void RegisterToNearestNode()
    {
        if (isRegistered)
            return;

        RitualNode[] nodes = FindObjectsOfType<RitualNode>();

        RitualNode nearestNode = null;
        float nearestDistance = float.MaxValue;

        foreach (RitualNode node in nodes)
        {
            if (node == null)
                continue;

            if (node.IsOccupied)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                node.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestNode = node;
            }
        }

        if (nearestNode == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " 附近没有可用的法阵节点。"
            );

            return;
        }

        if (nearestDistance > nodeSearchRadius)
        {
            Debug.LogWarning(
                gameObject.name +
                " 找到了节点 " + nearestNode.NodeId +
                "，但距离过远：" + nearestDistance
            );

            return;
        }

        bool success = nearestNode.RegisterTower(this);

        if (!success)
            return;

        currentNode = nearestNode;
        isRegistered = true;
    }

    public void SetElement(RitualElement newElement)
    {
        element = newElement;

        if (RitualFormationManager.Instance != null)
        {
            RitualFormationManager.Instance.RefreshAllFormations();
        }
    }

    public void SetQuality(RitualTowerQuality newQuality)
    {
        quality = newQuality;

        if (RitualFormationManager.Instance != null)
        {
            RitualFormationManager.Instance.RefreshAllFormations();
        }
    }

    private void OnDestroy()
    {
        if (!isRegistered)
            return;

        if (currentNode != null)
        {
            currentNode.UnregisterTower(this);
        }

        currentNode = null;
        isRegistered = false;
    }
}