using UnityEngine;
using UnityEditor;

/// <summary>
/// CircularPathGenerator 的编辑器扩展
/// 提供快速测试和生成按钮
/// </summary>
[CustomEditor(typeof(CircularPathGenerator))]
public class PathGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CircularPathGenerator generator = (CircularPathGenerator)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("快速操作", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        // 生成路径按钮
        if (GUILayout.Button("生成路径", GUILayout.Height(30)))
        {
            Undo.RecordObject(generator, "Generate Path");
            generator.GeneratePath();
            EditorUtility.SetDirty(generator);
        }

        // 清除路径按钮
        if (GUILayout.Button("清除路径", GUILayout.Height(30)))
        {
            if (EditorUtility.DisplayDialog("确认清除", "确定要清除当前路径吗？", "确定", "取消"))
            {
                Undo.RecordObject(generator, "Clear Path");
                generator.ClearExistingPath();
                EditorUtility.SetDirty(generator);
            }
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();

        // 快速创建道路瓦片按钮
        if (generator.roadTilePrefab == null)
        {
            EditorGUILayout.HelpBox("未设置道路瓦片Prefab。点击下方按钮快速创建简单道路瓦片。", MessageType.Warning);

            if (GUILayout.Button("创建简单道路瓦片", GUILayout.Height(25)))
            {
                CreateSimpleRoadTile(generator);
            }
        }

        EditorGUILayout.Space();

        // 显示统计信息
        EditorGUILayout.LabelField("预览信息", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"路径类型: {generator.pathType}");
        EditorGUILayout.LabelField($"路径点数量: {generator.waypointCount}");
        EditorGUILayout.LabelField($"路径半径: {generator.radius:F2}");
        EditorGUILayout.LabelField($"是否循环: {(generator.closePath ? "是" : "否")}");
    }

    /// <summary>
    /// 快速创建简单的道路瓦片Prefab
    /// </summary>
    private void CreateSimpleRoadTile(CircularPathGenerator generator)
    {
        // 创建道路瓦片GameObject
        GameObject roadTile = new GameObject("RoadTile");

        // 添加SpriteRenderer
        SpriteRenderer sr = roadTile.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSimpleSprite();
        sr.color = new Color(0.6f, 0.4f, 0.2f); // 棕色道路

        // 添加RoadTileManager
        RoadTileManager tileManager = roadTile.AddComponent<RoadTileManager>();
        tileManager.tileSize = generator.tileSize;
        tileManager.pixelPerfect = true;
        tileManager.autoApplyGapFix = true;
        tileManager.gapFixScale = 1.005f;

        // 添加SpriteLayerManager
        SpriteLayerManager layerManager = roadTile.AddComponent<SpriteLayerManager>();

        // 保存为Prefab
        string path = "Assets/Prefabs/RoadTile.prefab";

        // 确保Prefabs文件夹存在
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(roadTile, path);
        DestroyImmediate(roadTile);

        // 分配给generator
        generator.roadTilePrefab = prefab;
        EditorUtility.SetDirty(generator);

        Debug.Log($"已创建道路瓦片Prefab: {path}");
        EditorUtility.DisplayDialog("创建成功", $"道路瓦片Prefab已创建并保存到：\n{path}", "确定");
    }

    /// <summary>
    /// 创建简单的正方形Sprite
    /// </summary>
    private Sprite CreateSimpleSprite()
    {
        int size = 64;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];

        // 填充为白色
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size
        );
    }
}
