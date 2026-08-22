using UnityEngine;
using UnityEditor;

/// <summary>
/// 快速测试设置工具
/// 一键创建测试场景所需的所有组件
/// </summary>
public class QuickTestSetup : EditorWindow
{
    [MenuItem("工具/快速测试循环地图")]
    public static void ShowWindow()
    {
        QuickTestSetup window = GetWindow<QuickTestSetup>("循环地图测试");
        window.minSize = new Vector2(400, 600);
    }

    private CircularPathGenerator.PathType pathType = CircularPathGenerator.PathType.Circle;
    private float radius = 5f;
    private int waypointCount = 20;
    private float tileSize = 0.5f;
    private Color roadColor = new Color(0.6f, 0.4f, 0.2f);

    private void OnGUI()
    {
        GUILayout.Label("循环地图快速测试", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        EditorGUILayout.HelpBox("此工具将自动创建：\n1. 循环路径生成器\n2. 道路瓦片Prefab\n3. PathManager\n4. 测试用敌人", MessageType.Info);
        EditorGUILayout.Space();

        // 参数设置
        GUILayout.Label("路径设置", EditorStyles.boldLabel);
        pathType = (CircularPathGenerator.PathType)EditorGUILayout.EnumPopup("路径类型", pathType);
        radius = EditorGUILayout.Slider("路径半径", radius, 2f, 15f);
        waypointCount = EditorGUILayout.IntSlider("路径点数量", waypointCount, 8, 50);
        tileSize = EditorGUILayout.Slider("道路瓦片大小", tileSize, 0.3f, 2f);

        EditorGUILayout.Space();
        roadColor = EditorGUILayout.ColorField("道路颜色", roadColor);

        EditorGUILayout.Space(20);

        // 创建按钮
        if (GUILayout.Button("创建完整测试场景", GUILayout.Height(40)))
        {
            CreateCompleteTestScene();
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("仅创建路径生成器", GUILayout.Height(30)))
        {
            CreatePathGeneratorOnly();
        }

        if (GUILayout.Button("仅创建道路Prefab", GUILayout.Height(30)))
        {
            CreateRoadPrefab();
        }

        EditorGUILayout.Space(20);

        // 测试按钮
        GUILayout.Label("测试功能", EditorStyles.boldLabel);

        if (GUILayout.Button("测试生成一波敌人", GUILayout.Height(30)))
        {
            TestSpawnEnemies();
        }

        if (GUILayout.Button("清除所有敌人", GUILayout.Height(30)))
        {
            ClearAllEnemies();
        }
    }

    /// <summary>
    /// 创建完整的测试场景
    /// </summary>
    private void CreateCompleteTestScene()
    {
        // 1. 创建或获取PathManager
        PathManager pathManager = FindObjectOfType<PathManager>();
        if (pathManager == null)
        {
            GameObject pmObj = new GameObject("PathManager");
            pathManager = pmObj.AddComponent<PathManager>();
            Debug.Log("✓ 已创建 PathManager");
        }

        // 2. 创建道路Prefab
        GameObject roadPrefab = CreateRoadPrefab();

        // 3. 创建CircularPathGenerator
        GameObject generatorObj = new GameObject("CircularPathGenerator");
        CircularPathGenerator generator = generatorObj.AddComponent<CircularPathGenerator>();

        generator.pathType = pathType;
        generator.radius = radius;
        generator.waypointCount = waypointCount;
        generator.closePath = true;
        generator.roadTilePrefab = roadPrefab;
        generator.tileSize = tileSize;
        generator.generateOnStart = false;

        Debug.Log("✓ 已创建 CircularPathGenerator");

        // 4. 生成路径
        generator.GeneratePath();
        Debug.Log("✓ 已生成循环路径");

        // 5. 确保有EnemySpawner
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner == null)
        {
            GameObject spawnerObj = new GameObject("EnemySpawner");
            spawner = spawnerObj.AddComponent<EnemySpawner>();

            // 设置生成点为第一个路径点
            if (pathManager.waypoints != null && pathManager.waypoints.Length > 0)
            {
                spawner.spawnPoint = pathManager.waypoints[0];
            }

            Debug.Log("✓ 已创建 EnemySpawner");
        }

        // 6. 确保有GameManager
        if (GameManager.Instance == null)
        {
            GameObject gmObj = new GameObject("GameManager");
            gmObj.AddComponent<GameManager>();
            Debug.Log("✓ 已创建 GameManager");
        }

        // 7. 设置相机位置
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(0, 0, -10);
            mainCamera.orthographic = true;
            mainCamera.orthographicSize = radius + 3f;
            Debug.Log("✓ 已调整相机位置");
        }

        // 选中生成器
        Selection.activeGameObject = generatorObj;

        EditorUtility.DisplayDialog("测试场景创建完成",
            "已成功创建：\n" +
            "• PathManager\n" +
            "• CircularPathGenerator\n" +
            "• 循环路径和道路\n" +
            "• EnemySpawner\n" +
            "• GameManager\n\n" +
            "现在可以点击 '测试生成一波敌人' 来测试效果！",
            "确定");
    }

    /// <summary>
    /// 仅创建路径生成器
    /// </summary>
    private void CreatePathGeneratorOnly()
    {
        GameObject generatorObj = new GameObject("CircularPathGenerator");
        CircularPathGenerator generator = generatorObj.AddComponent<CircularPathGenerator>();

        generator.pathType = pathType;
        generator.radius = radius;
        generator.waypointCount = waypointCount;
        generator.closePath = true;
        generator.tileSize = tileSize;

        Selection.activeGameObject = generatorObj;
        Debug.Log("✓ 已创建 CircularPathGenerator");
    }

    /// <summary>
    /// 创建道路瓦片Prefab
    /// </summary>
    private GameObject CreateRoadPrefab()
    {
        // 检查是否已存在
        string path = "Assets/Prefabs/RoadTile.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null)
        {
            Debug.Log("道路Prefab已存在，使用现有的");
            return existing;
        }

        // 创建道路瓦片GameObject
        GameObject roadTile = new GameObject("RoadTile");

        // 添加SpriteRenderer
        SpriteRenderer sr = roadTile.AddComponent<SpriteRenderer>();
        sr.sprite = CreateRoadSprite();
        sr.color = roadColor;

        // 添加RoadTileManager
        RoadTileManager tileManager = roadTile.AddComponent<RoadTileManager>();
        tileManager.tileSize = tileSize;
        tileManager.pixelPerfect = true;
        tileManager.autoApplyGapFix = true;
        tileManager.gapFixScale = 1.005f;

        // 添加SpriteLayerManager
        roadTile.AddComponent<SpriteLayerManager>();

        // 确保Prefabs文件夹存在
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        // 保存为Prefab
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(roadTile, path);
        DestroyImmediate(roadTile);

        Debug.Log($"✓ 已创建道路瓦片Prefab: {path}");
        return prefab;
    }

    /// <summary>
    /// 创建道路Sprite
    /// </summary>
    private Sprite CreateRoadSprite()
    {
        int size = 128;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];

        // 创建带边框的道路纹理
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int index = y * size + x;

                // 边框
                if (x < 2 || x >= size - 2 || y < 2 || y >= size - 2)
                {
                    pixels[index] = new Color(0.3f, 0.2f, 0.1f); // 深色边框
                }
                else
                {
                    pixels[index] = Color.white; // 主体用白色，颜色由SpriteRenderer控制
                }
            }
        }

        texture.SetPixels(pixels);
        texture.filterMode = FilterMode.Point; // 像素完美
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size / tileSize // PPU
        );
    }

    /// <summary>
    /// 测试生成敌人
    /// </summary>
    private void TestSpawnEnemies()
    {
        if (!Application.isPlaying)
        {
            EditorUtility.DisplayDialog("提示", "请先运行游戏（Play模式）才能测试生成敌人！", "确定");
            return;
        }

        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner == null)
        {
            EditorUtility.DisplayDialog("错误", "场景中没有 EnemySpawner！", "确定");
            return;
        }

        if (spawner.enemyPrefab == null)
        {
            EditorUtility.DisplayDialog("错误", "EnemySpawner 没有设置 enemyPrefab！\n请在Inspector中设置敌人Prefab。", "确定");
            return;
        }

        // 生成一波测试敌人
        spawner.StartSpawnWave(10); // 10个普通敌人
        Debug.Log("✓ 开始生成测试敌人（10个）");
    }

    /// <summary>
    /// 清除所有敌人
    /// </summary>
    private void ClearAllEnemies()
    {
        if (!Application.isPlaying)
        {
            EditorUtility.DisplayDialog("提示", "请在Play模式下使用此功能！", "确定");
            return;
        }

        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
        int count = enemies.Length;

        foreach (var enemy in enemies)
        {
            Destroy(enemy.gameObject);
        }

        Debug.Log($"✓ 已清除 {count} 个敌人");
    }
}
