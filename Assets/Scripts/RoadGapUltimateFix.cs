using UnityEngine;

/// <summary>
/// 道路缝隙终极修复器
/// 使用更激进的方法消除道路缝隙
/// </summary>
public class RoadGapUltimateFix : MonoBehaviour
{
    [Header("缝隙修复方案")]
    [Tooltip("修复方法")]
    public FixMethod method = FixMethod.ScaleAndAlign;

    [Header("缩放修复")]
    [Tooltip("道路缩放倍数")]
    [Range(1.0f, 1.2f)]
    public float scaleFactor = 1.015f;

    [Header("像素对齐")]
    [Tooltip("启用像素完美对齐")]
    public bool enablePixelPerfect = true;

    [Tooltip("每单位像素数")]
    public float pixelsPerUnit = 100f;

    [Header("材质修复")]
    [Tooltip("禁用材质过滤（消除缝隙的关键）")]
    public bool disableFiltering = true;

    [Header("相机设置")]
    [Tooltip("自动修复相机设置")]
    public bool fixCameraSettings = true;

    public enum FixMethod
    {
        ScaleOnly,          // 仅缩放
        AlignOnly,          // 仅对齐
        ScaleAndAlign,      // 缩放+对齐
        OverlapTiles,       // 瓦片重叠
        MaterialFix         // 材质修复
    }

    private void Start()
    {
        Debug.Log("========== 道路缝隙终极修复 ==========");

        if (fixCameraSettings)
        {
            FixCamera();
        }

        ApplyFix();

        Debug.Log("========================================");
    }

    [ContextMenu("应用修复")]
    public void ApplyFix()
    {
        // 查找所有道路
        Transform roadParent = GameObject.Find("Roads")?.transform;
        if (roadParent == null)
        {
            Debug.LogWarning("未找到Roads父物体，尝试搜索所有道路...");
            FixAllRoadSprites();
            return;
        }

        Debug.Log($"找到道路父物体，子物体数量: {roadParent.childCount}");

        switch (method)
        {
            case FixMethod.ScaleOnly:
                ApplyScaleFix(roadParent);
                break;

            case FixMethod.AlignOnly:
                ApplyAlignmentFix(roadParent);
                break;

            case FixMethod.ScaleAndAlign:
                ApplyScaleFix(roadParent);
                ApplyAlignmentFix(roadParent);
                break;

            case FixMethod.OverlapTiles:
                ApplyOverlapFix(roadParent);
                break;

            case FixMethod.MaterialFix:
                ApplyMaterialFix(roadParent);
                break;
        }

        Debug.Log($"✓ 道路缝隙修复完成，使用方法: {method}");
    }

    /// <summary>
    /// 缩放修复
    /// </summary>
    private void ApplyScaleFix(Transform parent)
    {
        int count = 0;
        foreach (Transform child in parent)
        {
            Vector3 scale = child.localScale;
            scale.x = scaleFactor;
            scale.y = scaleFactor;
            child.localScale = scale;
            count++;
        }
        Debug.Log($"✓ 已对 {count} 个道路瓦片应用缩放修复 (x{scaleFactor})");
    }

    /// <summary>
    /// 对齐修复
    /// </summary>
    private void ApplyAlignmentFix(Transform parent)
    {
        if (!enablePixelPerfect) return;

        int count = 0;
        float pixelSize = 1f / pixelsPerUnit;

        foreach (Transform child in parent)
        {
            Vector3 pos = child.position;
            pos.x = Mathf.Round(pos.x / pixelSize) * pixelSize;
            pos.y = Mathf.Round(pos.y / pixelSize) * pixelSize;
            pos.z = 0; // 确保Z轴一致
            child.position = pos;
            count++;
        }
        Debug.Log($"✓ 已对 {count} 个道路瓦片应用像素对齐");
    }

    /// <summary>
    /// 重叠修复（最激进）
    /// </summary>
    private void ApplyOverlapFix(Transform parent)
    {
        int count = 0;
        float overlapFactor = 1.05f; // 5%重叠

        foreach (Transform child in parent)
        {
            Vector3 scale = child.localScale;
            scale.x = overlapFactor;
            scale.y = overlapFactor;
            child.localScale = scale;
            count++;
        }
        Debug.Log($"✓ 已对 {count} 个道路瓦片应用重叠修复 (x{overlapFactor})");
    }

    /// <summary>
    /// 材质修复（禁用过滤）
    /// </summary>
    private void ApplyMaterialFix(Transform parent)
    {
        if (!disableFiltering) return;

        int count = 0;
        foreach (Transform child in parent)
        {
            SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null && sr.sprite.texture != null)
            {
                sr.sprite.texture.filterMode = FilterMode.Point;
                count++;
            }
        }
        Debug.Log($"✓ 已对 {count} 个道路瓦片应用材质修复（Point过滤）");
    }

    /// <summary>
    /// 修复所有道路Sprite
    /// </summary>
    private void FixAllRoadSprites()
    {
        SpriteRenderer[] allRenderers = FindObjectsOfType<SpriteRenderer>();
        int count = 0;

        foreach (var sr in allRenderers)
        {
            if (IsRoadObject(sr.gameObject))
            {
                // 应用所有修复
                Vector3 scale = sr.transform.localScale;
                scale.x = scaleFactor;
                scale.y = scaleFactor;
                sr.transform.localScale = scale;

                if (enablePixelPerfect)
                {
                    float pixelSize = 1f / pixelsPerUnit;
                    Vector3 pos = sr.transform.position;
                    pos.x = Mathf.Round(pos.x / pixelSize) * pixelSize;
                    pos.y = Mathf.Round(pos.y / pixelSize) * pixelSize;
                    pos.z = 0;
                    sr.transform.position = pos;
                }

                if (disableFiltering && sr.sprite != null && sr.sprite.texture != null)
                {
                    sr.sprite.texture.filterMode = FilterMode.Point;
                }

                count++;
            }
        }

        Debug.Log($"✓ 已修复 {count} 个道路对象");
    }

    /// <summary>
    /// 判断是否是道路对象
    /// </summary>
    private bool IsRoadObject(GameObject obj)
    {
        string name = obj.name.ToLower();
        return name.Contains("road") || name.Contains("tile") || name.Contains("path");
    }

    /// <summary>
    /// 修复相机设置
    /// </summary>
    private void FixCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        // 确保是正交相机
        if (!cam.orthographic)
        {
            cam.orthographic = true;
            Debug.Log("✓ 已将相机设置为正交模式");
        }

        // 禁用MSAA（会导致缝隙）
        QualitySettings.antiAliasing = 0;
        Debug.Log("✓ 已禁用抗锯齿（消除缝隙）");

        // 设置像素完美
        if (enablePixelPerfect)
        {
            cam.orthographicSize = Mathf.Round(cam.orthographicSize);
            Debug.Log($"✓ 相机正交大小: {cam.orthographicSize}");
        }
    }

    /// <summary>
    /// 测试不同的缩放值
    /// </summary>
    [ContextMenu("测试缩放值")]
    public void TestScaleValues()
    {
        Transform roadParent = GameObject.Find("Roads")?.transform;
        if (roadParent == null)
        {
            Debug.LogWarning("未找到Roads父物体");
            return;
        }

        Debug.Log("========== 测试不同缩放值 ==========");
        Debug.Log("尝试缩放: 1.005, 1.01, 1.015, 1.02");
        Debug.Log("请在Inspector中调整scaleFactor并重新应用修复");
        Debug.Log("建议值:");
        Debug.Log("  1.005 - 轻微缝隙可能仍存在");
        Debug.Log("  1.01 - 平衡（推荐）");
        Debug.Log("  1.015 - 激进修复");
        Debug.Log("  1.02 - 可能有重叠");
    }
}
