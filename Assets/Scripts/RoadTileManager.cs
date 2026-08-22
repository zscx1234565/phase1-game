using UnityEngine;

/// <summary>
/// 管理道路瓦片的渲染，确保道路连接处无缝隙
/// </summary>
public class RoadTileManager : MonoBehaviour
{
    [Header("Road Tile Settings")]
    [Tooltip("道路瓦片的大小")]
    public float tileSize = 1f;

    [Header("Rendering Settings")]
    [Tooltip("是否使用精确像素对齐")]
    public bool pixelPerfect = true;

    [Tooltip("每单位的像素数（PPU），用于像素对齐")]
    public int pixelsPerUnit = 100;

    [Header("Gap Fix")]
    [Tooltip("轻微缩放道路瓦片以消除缝隙（推荐 1.001 - 1.01）")]
    [Range(1.0f, 1.1f)]
    public float gapFixScale = 1.005f;

    [Tooltip("是否自动应用缝隙修复")]
    public bool autoApplyGapFix = true;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        ApplyRoadSettings();
    }

    /// <summary>
    /// 应用道路渲染设置
    /// </summary>
    public void ApplyRoadSettings()
    {
        // 设置渲染层级
        SpriteLayerManager layerManager = GetComponent<SpriteLayerManager>();
        if (layerManager == null)
        {
            layerManager = gameObject.AddComponent<SpriteLayerManager>();
        }
        layerManager.SetLayerType(SpriteLayerManager.LayerType.Road);

        // 像素对齐
        if (pixelPerfect)
        {
            AlignToPixelGrid();
        }

        // 修复缝隙
        if (autoApplyGapFix)
        {
            ApplyGapFix();
        }

        // 确保使用正确的材质设置
        if (spriteRenderer != null)
        {
            // 禁用抗锯齿可以减少缝隙
            spriteRenderer.material.SetFloat("_PixelSnap", 1);
        }
    }

    /// <summary>
    /// 对齐到像素网格，避免亚像素偏移导致的缝隙
    /// </summary>
    private void AlignToPixelGrid()
    {
        Vector3 pos = transform.position;

        float pixelSize = 1f / pixelsPerUnit;

        pos.x = Mathf.Round(pos.x / pixelSize) * pixelSize;
        pos.y = Mathf.Round(pos.y / pixelSize) * pixelSize;

        transform.position = pos;
    }

    /// <summary>
    /// 通过轻微缩放来消除缝隙
    /// </summary>
    private void ApplyGapFix()
    {
        Vector3 scale = transform.localScale;
        scale.x *= gapFixScale;
        scale.y *= gapFixScale;
        transform.localScale = scale;
    }

    /// <summary>
    /// 手动设置道路瓦片位置（自动对齐）
    /// </summary>
    public void SetPosition(Vector3 position)
    {
        transform.position = position;

        if (pixelPerfect)
        {
            AlignToPixelGrid();
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // 在编辑器中显示道路瓦片的边界
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(tileSize, tileSize, 0));
    }
#endif
}
