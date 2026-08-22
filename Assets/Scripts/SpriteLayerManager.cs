using UnityEngine;

/// <summary>
/// 统一管理游戏中各种对象的渲染层级
/// 确保怪物、塔、道路等对象按正确顺序渲染
/// </summary>
public class SpriteLayerManager : MonoBehaviour
{
    public enum LayerType
    {
        Background = 0,      // 背景
        Road = 10,           // 道路
        BuildSpot = 20,      // 建造点
        Tower = 30,          // 塔
        Enemy = 40,          // 敌人
        Projectile = 50,     // 子弹/投射物
        UI = 60              // UI特效
    }

    [Header("Layer Settings")]
    [SerializeField] private LayerType layerType = LayerType.Enemy;

    [Header("Additional Offset")]
    [Tooltip("在基础层级上的额外偏移量")]
    [SerializeField] private int orderOffset = 0;

    [Header("Auto Apply")]
    [Tooltip("是否在Start时自动应用层级")]
    [SerializeField] private bool applyOnStart = true;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogWarning($"{gameObject.name} 没有 SpriteRenderer 组件，SpriteLayerManager 无法工作！");
        }
    }

    private void Start()
    {
        if (applyOnStart)
        {
            ApplyLayer();
        }
    }

    /// <summary>
    /// 应用渲染层级设置
    /// </summary>
    public void ApplyLayer()
    {
        if (spriteRenderer == null)
            return;

        int finalOrder = (int)layerType + orderOffset;
        spriteRenderer.sortingOrder = finalOrder;

        // 同时调整Z轴位置，确保3D场景中也正确显示
        Vector3 pos = transform.position;
        pos.z = -finalOrder * 0.01f; // Z轴越小越靠前
        transform.position = pos;

        Debug.Log($"{gameObject.name} 设置渲染层级：{layerType} (Order: {finalOrder}, Z: {pos.z})");
    }

    /// <summary>
    /// 动态修改层级类型
    /// </summary>
    public void SetLayerType(LayerType newType)
    {
        layerType = newType;
        ApplyLayer();
    }

    /// <summary>
    /// 设置额外偏移
    /// </summary>
    public void SetOrderOffset(int offset)
    {
        orderOffset = offset;
        ApplyLayer();
    }

    /// <summary>
    /// 应用到所有子物体的SpriteRenderer
    /// </summary>
    public void ApplyToChildren()
    {
        SpriteRenderer[] childRenderers = GetComponentsInChildren<SpriteRenderer>();

        foreach (var renderer in childRenderers)
        {
            int finalOrder = (int)layerType + orderOffset;
            renderer.sortingOrder = finalOrder;
        }
    }
}
