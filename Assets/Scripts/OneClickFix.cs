using UnityEngine;

/// <summary>
/// 一键修复所有问题
/// 使用最激进的方法确保敌人显示正确且道路无缝隙
/// </summary>
public class OneClickFix : MonoBehaviour
{
    [Header("一键修复")]
    [Tooltip("点击下方按钮或运行游戏自动修复")]
    public bool autoFixOnStart = true;

    [Header("当前状态")]
    public int enemiesFixed = 0;
    public int roadsFixed = 0;

    private void Start()
    {
        if (autoFixOnStart)
        {
            FixEverything();
        }
    }

    private void Update()
    {
        // 持续监控并修复新生成的敌人
        FixEnemiesInRuntime();
    }

    /// <summary>
    /// 修复所有问题
    /// </summary>
    [ContextMenu("🔧 一键修复所有问题")]
    public void FixEverything()
    {
        Debug.Log("=====================================");
        Debug.Log("   🔧 开始一键修复所有问题");
        Debug.Log("=====================================");

        // 1. 修复相机和质量设置
        FixCameraAndQuality();

        // 2. 修复道路缝隙
        FixAllRoads();

        // 3. 修复敌人层级
        FixAllEnemies();

        // 4. 修复敌人Prefab
        FixEnemyPrefabs();

        Debug.Log("=====================================");
        Debug.Log("   ✅ 修复完成！");
        Debug.Log($"   道路: {roadsFixed} 个");
        Debug.Log($"   敌人: {enemiesFixed} 个");
        Debug.Log("=====================================");
    }

    /// <summary>
    /// 修复相机和质量设置
    /// </summary>
    private void FixCameraAndQuality()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = Mathf.Round(cam.orthographicSize);
        }

        // 禁用抗锯齿（这是导致缝隙的主要原因）
        QualitySettings.antiAliasing = 0;

        Debug.Log("✓ 相机和质量设置已修复");
    }

    /// <summary>
    /// 修复所有道路
    /// </summary>
    private void FixAllRoads()
    {
        roadsFixed = 0;

        // 查找所有可能是道路的对象
        SpriteRenderer[] allSprites = FindObjectsOfType<SpriteRenderer>();

        foreach (var sr in allSprites)
        {
            if (IsRoadSprite(sr))
            {
                // 设置渲染层级（确保在最底层）
                sr.sortingOrder = -10;

                // Z轴设置
                Vector3 pos = sr.transform.position;
                pos.z = 1f; // 正数Z，让它在后面
                sr.transform.position = pos;

                // 缩放修复（消除缝隙）
                Vector3 scale = sr.transform.localScale;
                scale.x = 1.02f; // 2%缩放，确保覆盖缝隙
                scale.y = 1.02f;
                sr.transform.localScale = scale;

                // 材质设置（Point过滤，消除模糊导致的缝隙）
                if (sr.sprite != null && sr.sprite.texture != null)
                {
                    sr.sprite.texture.filterMode = FilterMode.Point;
                    sr.sprite.texture.wrapMode = TextureWrapMode.Clamp;
                }

                roadsFixed++;
            }
        }

        Debug.Log($"✓ 已修复 {roadsFixed} 个道路瓦片");
    }

    /// <summary>
    /// 修复所有敌人
    /// </summary>
    private void FixAllEnemies()
    {
        enemiesFixed = 0;

        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();

        foreach (var enemy in enemies)
        {
            SpriteRenderer sr = enemy.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                // 设置渲染层级（确保在最上层）
                sr.sortingOrder = 1000;

                // Z轴设置
                Vector3 pos = enemy.transform.position;
                pos.z = -10f; // 负数Z，让它在前面
                enemy.transform.position = pos;

                enemiesFixed++;
            }
        }

        Debug.Log($"✓ 已修复 {enemiesFixed} 个场景中的敌人");
    }

    /// <summary>
    /// 修复敌人Prefab
    /// </summary>
    private void FixEnemyPrefabs()
    {
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner == null) return;

        int prefabCount = 0;

        if (FixSingleEnemyPrefab(spawner.enemyPrefab)) prefabCount++;
        if (FixSingleEnemyPrefab(spawner.mutantEnemyPrefab)) prefabCount++;
        if (FixSingleEnemyPrefab(spawner.bossEnemyPrefab)) prefabCount++;

        Debug.Log($"✓ 已修复 {prefabCount} 个敌人Prefab");
    }

    private bool FixSingleEnemyPrefab(GameObject prefab)
    {
        if (prefab == null) return false;

        SpriteRenderer sr = prefab.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = 1000;
        }

        return true;
    }

    /// <summary>
    /// 运行时持续修复敌人
    /// </summary>
    private void FixEnemiesInRuntime()
    {
        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();

        foreach (var enemy in enemies)
        {
            SpriteRenderer sr = enemy.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sortingOrder != 1000)
            {
                sr.sortingOrder = 1000;

                Vector3 pos = enemy.transform.position;
                pos.z = -10f;
                enemy.transform.position = pos;
            }
        }
    }

    /// <summary>
    /// 判断是否是道路Sprite
    /// </summary>
    private bool IsRoadSprite(SpriteRenderer sr)
    {
        string name = sr.gameObject.name.ToLower();

        // 根据名称判断
        if (name.Contains("road") || name.Contains("tile") || name.Contains("path"))
        {
            return true;
        }

        // 根据父物体判断
        if (sr.transform.parent != null)
        {
            string parentName = sr.transform.parent.name.ToLower();
            if (parentName.Contains("road") || parentName.Contains("path"))
            {
                return true;
            }
        }

        // 根据颜色判断（棕色通常是道路）
        Color c = sr.color;
        if (c.r > 0.4f && c.r < 0.8f && c.g > 0.2f && c.g < 0.6f && c.b < 0.4f)
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// 显示调试信息
    /// </summary>
    [ContextMenu("显示调试信息")]
    public void ShowDebugInfo()
    {
        Debug.Log("========== 调试信息 ==========");

        // 道路信息
        SpriteRenderer[] allSprites = FindObjectsOfType<SpriteRenderer>();
        int roadCount = 0;
        foreach (var sr in allSprites)
        {
            if (IsRoadSprite(sr))
            {
                if (roadCount == 0)
                {
                    Debug.Log($"道路示例: {sr.gameObject.name}");
                    Debug.Log($"  Sorting Order: {sr.sortingOrder}");
                    Debug.Log($"  Z Position: {sr.transform.position.z}");
                    Debug.Log($"  Scale: {sr.transform.localScale}");
                    Debug.Log($"  Color: {sr.color}");
                }
                roadCount++;
            }
        }
        Debug.Log($"道路总数: {roadCount}");

        // 敌人信息
        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
        Debug.Log($"\n敌人总数: {enemies.Length}");
        if (enemies.Length > 0)
        {
            SpriteRenderer sr = enemies[0].GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Debug.Log($"敌人示例: {enemies[0].gameObject.name}");
                Debug.Log($"  Sorting Order: {sr.sortingOrder}");
                Debug.Log($"  Z Position: {enemies[0].transform.position.z}");
            }
        }

        // 相机信息
        Camera cam = Camera.main;
        if (cam != null)
        {
            Debug.Log($"\n相机设置:");
            Debug.Log($"  正交: {cam.orthographic}");
            Debug.Log($"  正交大小: {cam.orthographicSize}");
        }

        Debug.Log($"\n质量设置:");
        Debug.Log($"  抗锯齿: {QualitySettings.antiAliasing}");

        Debug.Log("==============================");
    }

    private void OnGUI()
    {
        // 显示快捷修复按钮
        GUILayout.BeginArea(new Rect(Screen.width - 210, 10, 200, 100));

        if (GUILayout.Button("🔧 一键修复", GUILayout.Height(40)))
        {
            FixEverything();
        }

        if (GUILayout.Button("显示调试信息", GUILayout.Height(30)))
        {
            ShowDebugInfo();
        }

        GUILayout.Label($"道路: {roadsFixed} | 敌人: {enemiesFixed}");

        GUILayout.EndArea();
    }
}
