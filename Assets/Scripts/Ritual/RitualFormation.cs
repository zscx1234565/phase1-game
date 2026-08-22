using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RitualFormation : MonoBehaviour
{
    [Header("Formation Info")]
    public string formationName = "未命名法阵";
    public RitualShape shape = RitualShape.Line;

    [TextArea]
    public string description = "尚未设置法阵效果。";

    [Header("Required Nodes")]
    public List<RitualNode> requiredNodes =
        new List<RitualNode>();

    [Header("Optional Element Rules")]
    public bool requireSameElement = false;
    public bool requireSpecificElement = false;
    public RitualElement requiredElement = RitualElement.None;

    [Header("Line Visual")]
    public float lineWidth = 0.08f;

    public Color inactiveColor =
        new Color(0.15f, 0.2f, 0.3f, 0.35f);

    public Color progressingColor =
        new Color(0.25f, 0.65f, 0.9f, 0.75f);

    public Color activeColor =
        new Color(0.2f, 1f, 0.85f, 1f);

    private LineRenderer lineRenderer;
    private bool isActive;

    public bool IsActive => isActive;
    public int RequiredNodeCount => requiredNodes.Count;

    private void Awake()
    {
        InitializeLineRenderer();
    }

    private void Start()
    {
        EvaluateFormation();
    }

    private void LateUpdate()
    {
        UpdateLinePositions();
    }

    private void InitializeLineRenderer()
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.useWorldSpace = true;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.numCapVertices = 4;
        lineRenderer.numCornerVertices = 4;
        lineRenderer.sortingOrder = 5;

        if (lineRenderer.sharedMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");

            if (shader != null)
            {
                lineRenderer.material = new Material(shader);
            }
        }

        UpdateLinePositions();
        RefreshLineVisual();
    }

    public void EvaluateFormation()
    {
        bool previousState = isActive;

        isActive =
            AreAllNodesOccupied() &&
            AreElementRulesSatisfied();

        RefreshLineVisual();

        if (previousState != isActive)
        {
            if (RitualFormationManager.Instance != null)
            {
                RitualFormationManager.Instance
                    .OnFormationStateChanged(this);
            }

            if (isActive)
            {
                Debug.Log(
                    "法阵已激活：" + formationName
                );
            }
            else
            {
                Debug.Log(
                    "法阵已解除：" + formationName
                );
            }
        }
    }

    public int GetOccupiedNodeCount()
    {
        int count = 0;

        foreach (RitualNode node in requiredNodes)
        {
            if (node != null && node.IsOccupied)
            {
                count++;
            }
        }

        return count;
    }

    public int GetMissingNodeCount()
    {
        return Mathf.Max(
            0,
            RequiredNodeCount - GetOccupiedNodeCount()
        );
    }

    public bool AreAllNodesOccupied()
    {
        if (requiredNodes == null || requiredNodes.Count == 0)
            return false;

        foreach (RitualNode node in requiredNodes)
        {
            if (node == null || !node.IsOccupied)
            {
                return false;
            }
        }

        return true;
    }

    public bool AreElementRulesSatisfied()
    {
        if (!AreAllNodesOccupied())
            return false;

        if (requireSpecificElement)
        {
            foreach (RitualNode node in requiredNodes)
            {
                if (node.GetElement() != requiredElement)
                {
                    return false;
                }
            }
        }

        if (requireSameElement)
        {
            RitualElement firstElement =
                requiredNodes[0].GetElement();

            if (firstElement == RitualElement.None)
                return false;

            foreach (RitualNode node in requiredNodes)
            {
                if (node.GetElement() != firstElement)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public string GetGuideText()
    {
        int occupied = GetOccupiedNodeCount();
        int required = RequiredNodeCount;

        if (isActive)
        {
            return
                "已激活：" + formationName +
                "\n" + description;
        }

        if (occupied >= required && !AreElementRulesSatisfied())
        {
            return
                formationName + "：" +
                occupied + " / " + required +
                "\n节点已占满，但元素不符合要求";
        }

        if (occupied == 0)
        {
            return
                "可构筑：" + formationName +
                "\n进度：0 / " + required;
        }

        return
            formationName + "：" +
            occupied + " / " + required +
            "\n还缺少 " + GetMissingNodeCount() +
            " 个节点";
    }

    private void UpdateLinePositions()
    {
        if (lineRenderer == null)
            return;

        if (requiredNodes == null ||
            requiredNodes.Count < 2)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        bool shouldClose =
            shape == RitualShape.Triangle ||
            shape == RitualShape.Loop;

        int positionCount = requiredNodes.Count;

        if (shouldClose)
        {
            positionCount++;
        }

        lineRenderer.positionCount = positionCount;

        for (int i = 0; i < requiredNodes.Count; i++)
        {
            RitualNode node = requiredNodes[i];

            if (node == null)
                continue;

            lineRenderer.SetPosition(
                i,
                node.transform.position
            );
        }

        if (shouldClose && requiredNodes[0] != null)
        {
            lineRenderer.SetPosition(
                positionCount - 1,
                requiredNodes[0].transform.position
            );
        }
    }

    private void RefreshLineVisual()
    {
        if (lineRenderer == null)
            return;

        Color targetColor;

        if (isActive)
        {
            targetColor = activeColor;
        }
        else if (GetOccupiedNodeCount() > 0)
        {
            targetColor = progressingColor;
        }
        else
        {
            targetColor = inactiveColor;
        }

        lineRenderer.startColor = targetColor;
        lineRenderer.endColor = targetColor;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
    }
}