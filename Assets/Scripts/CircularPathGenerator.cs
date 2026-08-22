using UnityEngine;

/// <summary>
/// 循环地图生成器
/// 自动生成循环路径并确保道路无缝连接
/// </summary>
public class CircularPathGenerator : MonoBehaviour
{
    [Header("Path Settings")]
    [Tooltip("路径类型")]
    public PathType pathType = PathType.Circle;

    [Tooltip("路径半径")]
    public float radius = 5f;

    [Tooltip("路径点数量")]
    [Range(4, 100)]
    public int waypointCount = 16;

    [Tooltip("是否闭合路径（循环）")]
    public bool closePath = true;

    [Header("Road Tile Settings")]
    [Tooltip("道路瓦片Prefab")]
    public GameObject roadTilePrefab;

    [Tooltip("道路瓦片大小")]
    public float tileSize = 1f;

    [Tooltip("道路宽度（用于放置多个平行瓦片）")]
    public float roadWidth = 1f;

    [Header("Waypoint Settings")]
    [Tooltip("路径点的父物体（留空则自动创建）")]
    public Transform waypointParent;

    [Tooltip("路径点Prefab（留空则创建空对象）")]
    public GameObject waypointPrefab;

    [Header("Generation Settings")]
    [Tooltip("是否在Start时自动生成")]
    public bool generateOnStart = false;

    [Tooltip("生成的道路父物体")]
    public Transform roadParent;

    public enum PathType
    {
        Circle,      // 圆形
        Ellipse,     // 椭圆
        Square,      // 方形
        Custom       // 自定义（需手动设置waypoints）
    }

    private Transform[] generatedWaypoints;

    private void Start()
    {
        if (generateOnStart)
        {
            GeneratePath();
        }
    }

    /// <summary>
    /// 生成完整的循环路径
    /// </summary>
    [ContextMenu("Generate Path")]
    public void GeneratePath()
    {
        ClearExistingPath();
        GenerateWaypoints();

        if (roadTilePrefab != null)
        {
            GenerateRoadTiles();
        }

        AssignToPathManager();
    }

    /// <summary>
    /// 清除已有的路径
    /// </summary>
    [ContextMenu("Clear Path")]
    public void ClearExistingPath()
    {
        // 清除道路瓦片
        if (roadParent != null)
        {
            while (roadParent.childCount > 0)
            {
                DestroyImmediate(roadParent.GetChild(0).gameObject);
            }
        }

        // 清除路径点
        if (waypointParent != null)
        {
            while (waypointParent.childCount > 0)
            {
                DestroyImmediate(waypointParent.GetChild(0).gameObject);
            }
        }

        generatedWaypoints = null;
    }

    /// <summary>
    /// 生成路径点
    /// </summary>
    private void GenerateWaypoints()
    {
        // 创建父物体
        if (waypointParent == null)
        {
            GameObject parent = new GameObject("Waypoints");
            waypointParent = parent.transform;
            waypointParent.SetParent(transform);
            waypointParent.localPosition = Vector3.zero;
        }

        generatedWaypoints = new Transform[waypointCount];

        for (int i = 0; i < waypointCount; i++)
        {
            Vector3 position = CalculateWaypointPosition(i);

            GameObject waypoint;
            if (waypointPrefab != null)
            {
                waypoint = Instantiate(waypointPrefab, position, Quaternion.identity, waypointParent);
            }
            else
            {
                waypoint = new GameObject($"Waypoint_{i}");
                waypoint.transform.SetParent(waypointParent);
                waypoint.transform.position = position;
            }

            generatedWaypoints[i] = waypoint.transform;
        }

        Debug.Log($"生成了 {waypointCount} 个路径点");
    }

    /// <summary>
    /// 计算路径点位置
    /// </summary>
    private Vector3 CalculateWaypointPosition(int index)
    {
        float t = (float)index / waypointCount;
        Vector3 basePos = transform.position;

        switch (pathType)
        {
            case PathType.Circle:
                return CalculateCirclePosition(t) + basePos;

            case PathType.Ellipse:
                return CalculateEllipsePosition(t) + basePos;

            case PathType.Square:
                return CalculateSquarePosition(t) + basePos;

            default:
                return basePos;
        }
    }

    private Vector3 CalculateCirclePosition(float t)
    {
        float angle = t * 2f * Mathf.PI;
        return new Vector3(
            Mathf.Cos(angle) * radius,
            Mathf.Sin(angle) * radius,
            0
        );
    }

    private Vector3 CalculateEllipsePosition(float t)
    {
        float angle = t * 2f * Mathf.PI;
        float radiusX = radius;
        float radiusY = radius * 0.6f; // 椭圆的短轴为长轴的60%

        return new Vector3(
            Mathf.Cos(angle) * radiusX,
            Mathf.Sin(angle) * radiusY,
            0
        );
    }

    private Vector3 CalculateSquarePosition(float t)
    {
        float side = radius * 2f;
        float perimeter = side * 4f;
        float distance = t * perimeter;

        // 分四条边
        if (distance < side) // 右边
        {
            return new Vector3(radius, -radius + distance, 0);
        }
        else if (distance < side * 2) // 上边
        {
            float d = distance - side;
            return new Vector3(radius - d, radius, 0);
        }
        else if (distance < side * 3) // 左边
        {
            float d = distance - side * 2;
            return new Vector3(-radius, radius - d, 0);
        }
        else // 下边
        {
            float d = distance - side * 3;
            return new Vector3(-radius + d, -radius, 0);
        }
    }

    /// <summary>
    /// 生成道路瓦片
    /// </summary>
    private void GenerateRoadTiles()
    {
        if (roadTilePrefab == null || generatedWaypoints == null || generatedWaypoints.Length < 2)
        {
            Debug.LogWarning("无法生成道路瓦片：缺少必要的设置或路径点");
            return;
        }

        // 创建道路父物体
        if (roadParent == null)
        {
            GameObject parent = new GameObject("Roads");
            roadParent = parent.transform;
            roadParent.SetParent(transform);
            roadParent.localPosition = Vector3.zero;
        }

        int totalWaypoints = closePath ? generatedWaypoints.Length : generatedWaypoints.Length - 1;

        for (int i = 0; i < totalWaypoints; i++)
        {
            Transform start = generatedWaypoints[i];
            Transform end = generatedWaypoints[(i + 1) % generatedWaypoints.Length];

            GenerateRoadSegment(start.position, end.position, i);
        }

        Debug.Log($"生成了 {totalWaypoints} 段道路");
    }

    /// <summary>
    /// 生成一段道路（从起点到终点）
    /// </summary>
    private void GenerateRoadSegment(Vector3 start, Vector3 end, int segmentIndex)
    {
        float distance = Vector3.Distance(start, end);
        int tileCount = Mathf.CeilToInt(distance / tileSize);

        for (int i = 0; i < tileCount; i++)
        {
            float t = (float)i / tileCount;
            Vector3 position = Vector3.Lerp(start, end, t + 0.5f / tileCount);

            // 计算旋转（朝向下一个点）
            Vector3 direction = (end - start).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, 0, angle - 90); // -90因为sprite默认朝上

            // 实例化道路瓦片
            GameObject tile = Instantiate(roadTilePrefab, position, rotation, roadParent);
            tile.name = $"RoadTile_{segmentIndex}_{i}";

            // 应用道路管理器
            RoadTileManager tileManager = tile.GetComponent<RoadTileManager>();
            if (tileManager != null)
            {
                tileManager.tileSize = tileSize;
                tileManager.ApplyRoadSettings();
            }
        }
    }

    /// <summary>
    /// 将生成的路径点分配给PathManager
    /// </summary>
    private void AssignToPathManager()
    {
        if (PathManager.Instance == null)
        {
            Debug.LogWarning("场景中没有 PathManager，无法自动分配路径点");
            return;
        }

        if (generatedWaypoints != null && generatedWaypoints.Length > 0)
        {
            PathManager.Instance.waypoints = generatedWaypoints;
            Debug.Log($"已将 {generatedWaypoints.Length} 个路径点分配给 PathManager");
        }
    }

    private void OnDrawGizmos()
    {
        // 预览路径
        if (generatedWaypoints == null || generatedWaypoints.Length == 0)
        {
            // 绘制预览
            DrawPreviewPath();
        }
        else
        {
            // 绘制实际路径
            DrawActualPath();
        }
    }

    private void DrawPreviewPath()
    {
        Gizmos.color = Color.cyan;

        int previewPoints = waypointCount;
        Vector3 lastPos = CalculateWaypointPosition(0);

        for (int i = 1; i <= previewPoints; i++)
        {
            Vector3 currentPos = CalculateWaypointPosition(i % previewPoints);
            Gizmos.DrawLine(lastPos, currentPos);
            lastPos = currentPos;

            if (!closePath && i == previewPoints)
                break;
        }
    }

    private void DrawActualPath()
    {
        Gizmos.color = Color.green;

        for (int i = 0; i < generatedWaypoints.Length; i++)
        {
            if (generatedWaypoints[i] == null) continue;

            // 绘制路径点
            Gizmos.DrawSphere(generatedWaypoints[i].position, 0.2f);

            // 绘制连线
            if (i < generatedWaypoints.Length - 1)
            {
                Gizmos.DrawLine(generatedWaypoints[i].position, generatedWaypoints[i + 1].position);
            }
            else if (closePath && generatedWaypoints.Length > 0)
            {
                Gizmos.DrawLine(generatedWaypoints[i].position, generatedWaypoints[0].position);
            }
        }
    }
}
