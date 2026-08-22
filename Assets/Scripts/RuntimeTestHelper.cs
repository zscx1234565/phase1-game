using UnityEngine;

/// <summary>
/// 运行时测试助手
/// 用于在游戏运行时快速测试循环地图和敌人显示
/// </summary>
public class RuntimeTestHelper : MonoBehaviour
{
    [Header("测试设置")]
    [Tooltip("按键生成敌人")]
    public KeyCode spawnKey = KeyCode.Space;

    [Tooltip("按键清除敌人")]
    public KeyCode clearKey = KeyCode.C;

    [Tooltip("按键切换显示层级信息")]
    public KeyCode toggleInfoKey = KeyCode.I;

    [Header("生成设置")]
    [Tooltip("每次生成的敌人数量")]
    public int spawnCount = 10;

    [Tooltip("是否显示调试信息")]
    public bool showDebugInfo = true;

    private bool showLayerInfo = false;
    private EnemySpawner spawner;
    private PathManager pathManager;

    private void Start()
    {
        spawner = FindObjectOfType<EnemySpawner>();
        pathManager = FindObjectOfType<PathManager>();

        if (spawner == null)
        {
            Debug.LogWarning("场景中没有 EnemySpawner！");
        }

        if (pathManager == null)
        {
            Debug.LogWarning("场景中没有 PathManager！");
        }

        if (showDebugInfo)
        {
            Debug.Log($"=== 运行时测试助手已启动 ===");
            Debug.Log($"按 [{spawnKey}] 生成 {spawnCount} 个敌人");
            Debug.Log($"按 [{clearKey}] 清除所有敌人");
            Debug.Log($"按 [{toggleInfoKey}] 切换显示层级信息");
        }

        // 检查渲染层级设置
        CheckRenderingSetup();
    }

    private void Update()
    {
        // 生成敌人
        if (Input.GetKeyDown(spawnKey))
        {
            SpawnTestEnemies();
        }

        // 清除敌人
        if (Input.GetKeyDown(clearKey))
        {
            ClearAllEnemies();
        }

        // 切换信息显示
        if (Input.GetKeyDown(toggleInfoKey))
        {
            showLayerInfo = !showLayerInfo;
            Debug.Log($"层级信息显示: {(showLayerInfo ? "开启" : "关闭")}");
        }
    }

    /// <summary>
    /// 生成测试敌人
    /// </summary>
    private void SpawnTestEnemies()
    {
        if (spawner == null)
        {
            Debug.LogError("无法生成敌人：场景中没有 EnemySpawner！");
            return;
        }

        if (spawner.enemyPrefab == null)
        {
            Debug.LogError("无法生成敌人：EnemySpawner 没有设置 enemyPrefab！");
            return;
        }

        if (spawner.IsSpawning)
        {
            Debug.LogWarning("正在生成中，请等待当前波次完成！");
            return;
        }

        spawner.StartSpawnWave(spawnCount);
        Debug.Log($"✓ 开始生成 {spawnCount} 个测试敌人");
    }

    /// <summary>
    /// 清除所有敌人
    /// </summary>
    private void ClearAllEnemies()
    {
        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
        int count = enemies.Length;

        foreach (var enemy in enemies)
        {
            Destroy(enemy.gameObject);
        }

        Debug.Log($"✓ 已清除 {count} 个敌人");
    }

    /// <summary>
    /// 检查渲染设置
    /// </summary>
    private void CheckRenderingSetup()
    {
        Debug.Log("=== 检查渲染层级设置 ===");

        // 检查道路
        RoadTileManager[] roads = FindObjectsOfType<RoadTileManager>();
        Debug.Log($"道路瓦片数量: {roads.Length}");

        if (roads.Length > 0)
        {
            SpriteRenderer sr = roads[0].GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Debug.Log($"道路渲染层级: Order={sr.sortingOrder}, Z={roads[0].transform.position.z:F3}");
            }
        }

        // 检查敌人Prefab
        if (spawner != null && spawner.enemyPrefab != null)
        {
            SpriteRenderer enemySr = spawner.enemyPrefab.GetComponent<SpriteRenderer>();
            if (enemySr != null)
            {
                Debug.Log($"敌人Prefab渲染层级: Order={enemySr.sortingOrder}");
            }

            SpriteLayerManager enemyLayer = spawner.enemyPrefab.GetComponent<SpriteLayerManager>();
            if (enemyLayer == null)
            {
                Debug.LogWarning("⚠ 敌人Prefab没有 SpriteLayerManager 组件！建议添加以确保正确显示。");
            }
            else
            {
                Debug.Log("✓ 敌人Prefab已设置 SpriteLayerManager");
            }
        }
    }

    private void OnGUI()
    {
        if (!showLayerInfo) return;

        // 显示层级信息面板
        GUILayout.BeginArea(new Rect(10, 10, 300, 400));
        GUILayout.Box("=== 渲染层级信息 ===");

        // 显示敌人信息
        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
        GUILayout.Label($"当前敌人数量: {enemies.Length}");

        if (enemies.Length > 0)
        {
            GUILayout.Label("--- 敌人层级 ---");

            int displayCount = Mathf.Min(5, enemies.Length);
            for (int i = 0; i < displayCount; i++)
            {
                SpriteRenderer sr = enemies[i].GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    GUILayout.Label($"{enemies[i].name}:");
                    GUILayout.Label($"  Order: {sr.sortingOrder}");
                    GUILayout.Label($"  Z: {enemies[i].transform.position.z:F3}");
                }
            }

            if (enemies.Length > displayCount)
            {
                GUILayout.Label($"... 还有 {enemies.Length - displayCount} 个敌人");
            }
        }

        // 显示道路信息
        RoadTileManager[] roads = FindObjectsOfType<RoadTileManager>();
        GUILayout.Label($"\n道路瓦片数量: {roads.Length}");

        if (roads.Length > 0)
        {
            GUILayout.Label("--- 道路层级 ---");
            SpriteRenderer sr = roads[0].GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                GUILayout.Label($"Order: {sr.sortingOrder}");
                GUILayout.Label($"Z: {roads[0].transform.position.z:F3}");
            }
        }

        // 显示操作提示
        GUILayout.Label("\n--- 操作提示 ---");
        GUILayout.Label($"[{spawnKey}] 生成敌人");
        GUILayout.Label($"[{clearKey}] 清除敌人");
        GUILayout.Label($"[{toggleInfoKey}] 隐藏此面板");

        GUILayout.EndArea();
    }

    /// <summary>
    /// 在Scene视图中显示调试信息
    /// </summary>
    private void OnDrawGizmos()
    {
        if (!showDebugInfo) return;

        // 显示路径
        if (pathManager != null && pathManager.waypoints != null)
        {
            Gizmos.color = Color.green;
            for (int i = 0; i < pathManager.waypoints.Length - 1; i++)
            {
                if (pathManager.waypoints[i] != null && pathManager.waypoints[i + 1] != null)
                {
                    Gizmos.DrawLine(
                        pathManager.waypoints[i].position,
                        pathManager.waypoints[i + 1].position
                    );
                }
            }

            // 如果是循环路径，连接最后一个点到第一个点
            if (pathManager.waypoints.Length > 2)
            {
                Transform first = pathManager.waypoints[0];
                Transform last = pathManager.waypoints[pathManager.waypoints.Length - 1];

                if (first != null && last != null)
                {
                    Gizmos.DrawLine(last.position, first.position);
                }
            }
        }

        // 显示生成点
        if (spawner != null && spawner.spawnPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(spawner.spawnPoint.position, 0.5f);
        }
    }
}
