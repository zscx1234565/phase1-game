using UnityEngine;

/// <summary>
/// 紧急修复：立即修复敌人显示和道路缝隙问题
/// 将此脚本添加到任意GameObject并运行游戏即可自动修复
/// </summary>
public class EmergencyFix : MonoBehaviour
{
    [Header("修复选项")]
    [Tooltip("自动修复敌人渲染层级")]
    public bool fixEnemyLayers = true;

    [Tooltip("自动修复道路缝隙")]
    public bool fixRoadGaps = true;

    [Header("层级设置")]
    [Tooltip("道路的Sorting Order")]
    public int roadSortingOrder = 0;

    [Tooltip("敌人的Sorting Order")]
    public int enemySortingOrder = 100;

    [Header("缝隙修复")]
    [Tooltip("道路缩放倍数（消除缝隙）")]
    [Range(1.0f, 1.05f)]
    public float roadScaleFix = 1.01f;

    private void Start()
    {
        Debug.Log("========== 紧急修复开始 ==========");

        if (fixEnemyLayers)
        {
            FixEnemyLayers();
        }

        if (fixRoadGaps)
        {
            FixRoadGaps();
        }

        Debug.Log("========== 紧急修复完成 ==========");
    }

    private void Update()
    {
        // 持续修复新生成的敌人
        if (fixEnemyLayers)
        {
            EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
            foreach (var enemy in enemies)
            {
                SpriteRenderer sr = enemy.GetComponent<SpriteRenderer>();
                if (sr != null && sr.sortingOrder != enemySortingOrder)
                {
                    sr.sortingOrder = enemySortingOrder;

                    // 同时调整Z轴
                    Vector3 pos = enemy.transform.position;
                    pos.z = -1f; // 确保在道路前面
                    enemy.transform.position = pos;
                }
            }
        }
    }

    /// <summary>
    /// 修复敌人渲染层级
    /// </summary>
    private void FixEnemyLayers()
    {
        Debug.Log("--- 修复敌人渲染层级 ---");

        // 修复场景中已有的敌人
        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
        int fixedCount = 0;

        foreach (var enemy in enemies)
        {
            SpriteRenderer sr = enemy.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sortingOrder = enemySortingOrder;

                // 调整Z轴位置
                Vector3 pos = enemy.transform.position;
                pos.z = -1f;
                enemy.transform.position = pos;

                fixedCount++;
            }
        }

        Debug.Log($"✓ 已修复 {fixedCount} 个场景中的敌人");

        // 修复敌人Prefab
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner != null)
        {
            FixEnemyPrefab(spawner.enemyPrefab, "普通敌人");
            FixEnemyPrefab(spawner.mutantEnemyPrefab, "畸变敌人");
            FixEnemyPrefab(spawner.bossEnemyPrefab, "Boss");
        }
    }

    private void FixEnemyPrefab(GameObject prefab, string name)
    {
        if (prefab == null) return;

        SpriteRenderer sr = prefab.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = enemySortingOrder;
            Debug.Log($"✓ 已修复 {name} Prefab 的渲染层级 -> {enemySortingOrder}");
        }
    }

    /// <summary>
    /// 修复道路缝隙
    /// </summary>
    private void FixRoadGaps()
    {
        Debug.Log("--- 修复道路缝隙 ---");

        // 查找所有道路瓦片
        SpriteRenderer[] allRenderers = FindObjectsOfType<SpriteRenderer>();
        int roadCount = 0;

        foreach (var sr in allRenderers)
        {
            // 检查是否是道路（根据名称或父物体判断）
            if (sr.gameObject.name.Contains("Road") ||
                sr.gameObject.name.Contains("road") ||
                sr.gameObject.name.Contains("Tile") ||
                (sr.transform.parent != null && sr.transform.parent.name.Contains("Road")))
            {
                // 设置道路的Sorting Order
                sr.sortingOrder = roadSortingOrder;

                // 调整Z轴
                Vector3 pos = sr.transform.position;
                pos.z = 0;
                sr.transform.position = pos;

                // 缩放修复缝隙
                Vector3 scale = sr.transform.localScale;
                if (Mathf.Abs(scale.x - roadScaleFix) > 0.001f)
                {
                    scale.x = roadScaleFix;
                    scale.y = roadScaleFix;
                    sr.transform.localScale = scale;
                }

                roadCount++;
            }
        }

        Debug.Log($"✓ 已修复 {roadCount} 个道路瓦片");
        Debug.Log($"  道路 Sorting Order: {roadSortingOrder}");
        Debug.Log($"  道路缩放倍数: {roadScaleFix}");
    }

    /// <summary>
    /// 显示当前层级信息
    /// </summary>
    [ContextMenu("显示层级信息")]
    public void ShowLayerInfo()
    {
        Debug.Log("========== 当前渲染层级信息 ==========");

        // 道路
        SpriteRenderer[] allRenderers = FindObjectsOfType<SpriteRenderer>();
        foreach (var sr in allRenderers)
        {
            if (sr.gameObject.name.Contains("Road") || sr.gameObject.name.Contains("road"))
            {
                Debug.Log($"道路: {sr.gameObject.name}");
                Debug.Log($"  Sorting Order: {sr.sortingOrder}");
                Debug.Log($"  Z Position: {sr.transform.position.z}");
                Debug.Log($"  Scale: {sr.transform.localScale}");
                break;
            }
        }

        // 敌人
        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
        if (enemies.Length > 0)
        {
            SpriteRenderer enemySr = enemies[0].GetComponent<SpriteRenderer>();
            if (enemySr != null)
            {
                Debug.Log($"\n敌人: {enemies[0].gameObject.name}");
                Debug.Log($"  Sorting Order: {enemySr.sortingOrder}");
                Debug.Log($"  Z Position: {enemies[0].transform.position.z}");
            }
        }

        Debug.Log("\n应该的层级关系:");
        Debug.Log($"  道路: {roadSortingOrder} (后面)");
        Debug.Log($"  敌人: {enemySortingOrder} (前面)");
        Debug.Log("=====================================");
    }
}
