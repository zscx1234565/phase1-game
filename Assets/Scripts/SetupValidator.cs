using UnityEngine;

/// <summary>
/// 验证脚本 - 检查所有组件是否正确设置
/// </summary>
public class SetupValidator : MonoBehaviour
{
    [Header("验证选项")]
    [Tooltip("启动时自动验证")]
    public bool validateOnStart = true;

    [Tooltip("显示详细日志")]
    public bool verboseLog = true;

    private void Start()
    {
        if (validateOnStart)
        {
            ValidateSetup();
        }
    }

    [ContextMenu("验证场景设置")]
    public void ValidateSetup()
    {
        Debug.Log("========== 开始验证场景设置 ==========");

        bool allGood = true;

        // 验证PathManager
        allGood &= ValidatePathManager();

        // 验证EnemySpawner
        allGood &= ValidateEnemySpawner();

        // 验证GameManager
        allGood &= ValidateGameManager();

        // 验证道路设置
        allGood &= ValidateRoads();

        // 验证敌人Prefab
        allGood &= ValidateEnemyPrefab();

        // 验证相机设置
        allGood &= ValidateCamera();

        Debug.Log("========================================");
        if (allGood)
        {
            Debug.Log("✓✓✓ 所有检查通过！场景配置正确！");
        }
        else
        {
            Debug.LogWarning("⚠ 部分检查未通过，请查看上方日志修复问题。");
        }
        Debug.Log("========================================");
    }

    private bool ValidatePathManager()
    {
        PathManager pm = FindObjectOfType<PathManager>();

        if (pm == null)
        {
            Debug.LogError("✗ 场景中没有 PathManager！");
            return false;
        }

        if (pm.waypoints == null || pm.waypoints.Length == 0)
        {
            Debug.LogWarning("⚠ PathManager 没有设置 waypoints！");
            return false;
        }

        if (verboseLog)
        {
            Debug.Log($"✓ PathManager 正常，路径点数量: {pm.waypoints.Length}");
        }

        return true;
    }

    private bool ValidateEnemySpawner()
    {
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();

        if (spawner == null)
        {
            Debug.LogError("✗ 场景中没有 EnemySpawner！");
            return false;
        }

        bool hasIssue = false;

        if (spawner.enemyPrefab == null)
        {
            Debug.LogWarning("⚠ EnemySpawner 没有设置 enemyPrefab！");
            hasIssue = true;
        }

        if (spawner.spawnPoint == null)
        {
            Debug.LogWarning("⚠ EnemySpawner 没有设置 spawnPoint！");
            hasIssue = true;
        }

        if (!hasIssue && verboseLog)
        {
            Debug.Log($"✓ EnemySpawner 正常，生成间隔: {spawner.spawnInterval}s");
        }

        return !hasIssue;
    }

    private bool ValidateGameManager()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("⚠ 场景中没有 GameManager！");
            return false;
        }

        if (verboseLog)
        {
            Debug.Log("✓ GameManager 正常");
        }

        return true;
    }

    private bool ValidateRoads()
    {
        RoadTileManager[] roads = FindObjectsOfType<RoadTileManager>();

        if (roads.Length == 0)
        {
            Debug.LogWarning("⚠ 场景中没有道路瓦片（RoadTileManager）！");
            return false;
        }

        // 检查第一个道路瓦片的设置
        RoadTileManager firstRoad = roads[0];
        SpriteRenderer sr = firstRoad.GetComponent<SpriteRenderer>();

        if (sr == null)
        {
            Debug.LogError("✗ 道路瓦片没有 SpriteRenderer！");
            return false;
        }

        if (verboseLog)
        {
            Debug.Log($"✓ 道路瓦片正常，数量: {roads.Length}");
            Debug.Log($"  渲染层级 Order: {sr.sortingOrder}");
            Debug.Log($"  Gap Fix Scale: {firstRoad.gapFixScale}");
            Debug.Log($"  Pixel Perfect: {firstRoad.pixelPerfect}");
        }

        return true;
    }

    private bool ValidateEnemyPrefab()
    {
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();

        if (spawner == null || spawner.enemyPrefab == null)
        {
            return true; // 已在ValidateEnemySpawner中报告
        }

        GameObject enemyPrefab = spawner.enemyPrefab;
        bool hasIssue = false;

        // 检查必需组件
        if (enemyPrefab.GetComponent<EnemyHealth>() == null)
        {
            Debug.LogWarning("⚠ 敌人Prefab没有 EnemyHealth 组件！");
            hasIssue = true;
        }

        if (enemyPrefab.GetComponent<EnemyPathMover>() == null)
        {
            Debug.LogWarning("⚠ 敌人Prefab没有 EnemyPathMover 组件！");
            hasIssue = true;
        }

        SpriteRenderer enemySr = enemyPrefab.GetComponent<SpriteRenderer>();
        if (enemySr == null)
        {
            Debug.LogWarning("⚠ 敌人Prefab没有 SpriteRenderer 组件！");
            hasIssue = true;
        }

        // 检查渲染层级
        SpriteLayerManager layerManager = enemyPrefab.GetComponent<SpriteLayerManager>();
        if (layerManager == null)
        {
            Debug.LogWarning("⚠ 敌人Prefab没有 SpriteLayerManager 组件！敌人可能被道路覆盖。");
            Debug.LogWarning("  建议：在敌人Prefab上添加 SpriteLayerManager，设置为 Enemy 类型");
            hasIssue = true;
        }
        else if (verboseLog)
        {
            Debug.Log("✓ 敌人Prefab有 SpriteLayerManager，渲染层级正确");
        }

        if (!hasIssue && verboseLog)
        {
            Debug.Log($"✓ 敌人Prefab配置正常: {enemyPrefab.name}");
            if (enemySr != null)
            {
                Debug.Log($"  渲染层级 Order: {enemySr.sortingOrder}");
            }
        }

        return !hasIssue;
    }

    private bool ValidateCamera()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogWarning("⚠ 场景中没有主相机！");
            return false;
        }

        if (!mainCamera.orthographic)
        {
            Debug.LogWarning("⚠ 主相机不是正交模式（Orthographic）！2D游戏建议使用正交相机。");
        }

        if (verboseLog)
        {
            Debug.Log($"✓ 相机设置: {(mainCamera.orthographic ? "正交" : "透视")}");
            if (mainCamera.orthographic)
            {
                Debug.Log($"  正交大小: {mainCamera.orthographicSize}");
            }
        }

        return true;
    }

    /// <summary>
    /// 显示渲染层级对比
    /// </summary>
    [ContextMenu("显示渲染层级对比")]
    public void ShowLayerComparison()
    {
        Debug.Log("========== 渲染层级对比 ==========");

        // 道路
        RoadTileManager[] roads = FindObjectsOfType<RoadTileManager>();
        if (roads.Length > 0)
        {
            SpriteRenderer roadSr = roads[0].GetComponent<SpriteRenderer>();
            if (roadSr != null)
            {
                Debug.Log($"道路: Order = {roadSr.sortingOrder}, Z = {roads[0].transform.position.z:F3}");
            }
        }
        else
        {
            Debug.Log("道路: 未找到");
        }

        // 敌人
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner != null && spawner.enemyPrefab != null)
        {
            SpriteRenderer enemySr = spawner.enemyPrefab.GetComponent<SpriteRenderer>();
            if (enemySr != null)
            {
                Debug.Log($"敌人: Order = {enemySr.sortingOrder}, Z = {spawner.enemyPrefab.transform.position.z:F3}");
            }
        }
        else
        {
            Debug.Log("敌人: 未设置Prefab");
        }

        // 运行中的敌人
        EnemyHealth[] activeEnemies = FindObjectsOfType<EnemyHealth>();
        if (activeEnemies.Length > 0)
        {
            Debug.Log($"\n当前场景中的敌人 ({activeEnemies.Length}个):");
            int displayCount = Mathf.Min(3, activeEnemies.Length);
            for (int i = 0; i < displayCount; i++)
            {
                SpriteRenderer sr = activeEnemies[i].GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    Debug.Log($"  {activeEnemies[i].name}: Order = {sr.sortingOrder}, Z = {activeEnemies[i].transform.position.z:F3}");
                }
            }
        }

        Debug.Log("\n理论层级（数字越大显示越上方）:");
        Debug.Log("  Background: 0");
        Debug.Log("  Road: 10");
        Debug.Log("  BuildSpot: 20");
        Debug.Log("  Tower: 30");
        Debug.Log("  Enemy: 40 ⭐");
        Debug.Log("  Projectile: 50");
        Debug.Log("  UI: 60");

        Debug.Log("=====================================");
    }
}
