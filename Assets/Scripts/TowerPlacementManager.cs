using UnityEngine;
using UnityEngine.EventSystems;

public class TowerPlacementManager : MonoBehaviour
{
    public static TowerPlacementManager Instance;

    [Header("Camera")]
    public Camera worldCamera;

    [Header("Placement Layers")]
    [Tooltip("岛屿上允许建塔的区域")]
    public LayerMask buildableAreaMask;

    [Tooltip("道路、灯塔、岩石等禁止建塔的区域")]
    public LayerMask noBuildMask;

    [Header("Tower Spacing")]
    [Tooltip("除了塔自身占地之外，额外要求的塔间距")]
    public float extraTowerSpacing = 0.15f;

    [Header("Placement")]
    [Tooltip("成功建造一座塔后，是否继续保持建造模式")]
    public bool continuePlacementAfterBuild = false;

    [Header("Preview Colors")]
    public Color validPreviewColor =
        new Color(0.35f, 1f, 0.35f, 0.55f);

    public Color invalidPreviewColor =
        new Color(1f, 0.3f, 0.3f, 0.55f);

    private TowerData currentTowerData;

    private GameObject previewObject;
    private SpriteRenderer[] previewRenderers;
    private TowerBase previewTowerBase;

    private bool isPlacing = false;
    private bool currentPositionValid = false;

    public bool IsPlacing => isPlacing;
    public TowerData CurrentTowerData => currentTowerData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (worldCamera == null)
        {
            worldCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (!isPlacing)
            return;

        if (worldCamera == null)
        {
            worldCamera = Camera.main;

            if (worldCamera == null)
            {
                Debug.LogError("TowerPlacementManager 找不到 Camera！");
                CancelPlacement();
                return;
            }
        }

        UpdatePreviewPosition();

        if (Input.GetKeyDown(KeyCode.Escape) ||
            Input.GetMouseButtonDown(1))
        {
            CancelPlacement();
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (IsPointerOverUI())
                return;

            TryPlaceTower();
        }
    }

    public bool BeginPlacement(TowerData towerData)
    {
        if (towerData == null)
        {
            Debug.LogError("BeginPlacement 失败：TowerData 为空！");
            return false;
        }

        if (towerData.towerPrefab == null)
        {
            Debug.LogError(
                $"BeginPlacement 失败：{towerData.towerName} 没有设置 Tower Prefab！"
            );

            return false;
        }

        CancelPlacement();

        currentTowerData = towerData;
        isPlacing = true;

        CreatePreview();

        Debug.Log(
            $"进入建造模式：{towerData.towerName}，左键放置，右键或 Esc 取消。"
        );

        return true;
    }

    public void CancelPlacement()
    {
        if (previewObject != null)
        {
            Destroy(previewObject);
        }

        previewObject = null;
        previewRenderers = null;
        previewTowerBase = null;

        currentTowerData = null;
        isPlacing = false;
        currentPositionValid = false;
    }

    private void CreatePreview()
    {
        previewObject = Instantiate(
            currentTowerData.towerPrefab,
            Vector3.zero,
            Quaternion.identity
        );

        previewObject.name =
            currentTowerData.towerName + "_PlacementPreview";

        previewTowerBase =
            previewObject.GetComponent<TowerBase>();

        // 关闭预览塔上的所有脚本，
        // 防止预览状态下攻击敌人或响应点击。
        MonoBehaviour[] behaviours =
            previewObject.GetComponentsInChildren<MonoBehaviour>();

        foreach (MonoBehaviour behaviour in behaviours)
        {
            behaviour.enabled = false;
        }

        // 预览不能参与物理碰撞。
        Collider2D[] colliders =
            previewObject.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D collider in colliders)
        {
            collider.enabled = false;
        }

        Rigidbody2D[] rigidbodies =
            previewObject.GetComponentsInChildren<Rigidbody2D>();

        foreach (Rigidbody2D rb in rigidbodies)
        {
            rb.simulated = false;
        }

        previewRenderers =
            previewObject.GetComponentsInChildren<SpriteRenderer>();

        UpdatePreviewPosition();
    }

    private void UpdatePreviewPosition()
    {
        if (previewObject == null ||
            currentTowerData == null)
        {
            return;
        }

        Vector3 mousePosition =
            worldCamera.ScreenToWorldPoint(Input.mousePosition);

        mousePosition.z = 0f;

        previewObject.transform.position = mousePosition;

        currentPositionValid =
            IsPlacementValid(mousePosition);

        RefreshPreviewColor();
    }

    private bool IsPlacementValid(Vector2 position)
    {
        if (currentTowerData == null)
            return false;

        // 1. 必须位于岛屿的可建造区域内。
        Collider2D buildableArea =
            Physics2D.OverlapPoint(
                position,
                buildableAreaMask
            );

        if (buildableArea == null)
        {
            return false;
        }

        float radius =
            Mathf.Max(
                0.05f,
                currentTowerData.placementRadius
            );

        // 2. 塔的占地区域不能碰到道路、灯塔、岩石等禁建区域。
        Collider2D blockedArea =
            Physics2D.OverlapCircle(
                position,
                radius,
                noBuildMask
            );

        if (blockedArea != null)
        {
            return false;
        }

        // 3. 与现有塔保持距离。
        TowerBase[] towers =
            FindObjectsOfType<TowerBase>();

        foreach (TowerBase tower in towers)
        {
            if (tower == null)
                continue;

            // 跳过当前的预览塔。
            if (tower == previewTowerBase)
                continue;

            float otherRadius = 0.45f;

            if (tower.Data != null)
            {
                otherRadius =
                    Mathf.Max(
                        0.05f,
                        tower.Data.placementRadius
                    );
            }

            float requiredDistance =
                radius +
                otherRadius +
                extraTowerSpacing;

            float actualDistance =
                Vector2.Distance(
                    position,
                    tower.transform.position
                );

            if (actualDistance < requiredDistance)
            {
                return false;
            }
        }

        return true;
    }

    private void RefreshPreviewColor()
    {
        if (previewRenderers == null)
            return;

        Color targetColor =
            currentPositionValid
                ? validPreviewColor
                : invalidPreviewColor;

        foreach (SpriteRenderer renderer in previewRenderers)
        {
            if (renderer != null)
            {
                renderer.color = targetColor;
            }
        }
    }

    private void TryPlaceTower()
    {
        if (!currentPositionValid)
        {
            Debug.Log("这个位置不能建塔。");
            return;
        }

        if (currentTowerData == null)
            return;

        if (GameManager.Instance == null)
        {
            Debug.LogError(
                "无法建塔：场景中没有 GameManager！"
            );

            return;
        }

        bool paid =
            GameManager.Instance.SpendGold(
                currentTowerData.cost
            );

        if (!paid)
        {
            Debug.Log(
                $"金币不足，无法建造 {currentTowerData.towerName}"
            );

            return;
        }

        Vector3 buildPosition =
            previewObject.transform.position;

        GameObject towerObject =
            Instantiate(
                currentTowerData.towerPrefab,
                buildPosition,
                Quaternion.identity
            );

        TowerBase towerBase =
            towerObject.GetComponent<TowerBase>();

        if (towerBase == null)
        {
            Debug.LogError(
                "新建的塔缺少 TowerBase！已返还金币。"
            );

            GameManager.Instance.AddGold(
                currentTowerData.cost
            );

            Destroy(towerObject);
            return;
        }

        towerBase.Initialize(currentTowerData);

        Debug.Log(
            $"自由建造成功：{currentTowerData.towerName}，位置：{buildPosition}"
        );

        if (continuePlacementAfterBuild)
        {
            CreateNewPreviewAfterBuild();
        }
        else
        {
            CancelPlacement();
        }
    }

    private void CreateNewPreviewAfterBuild()
    {
        if (previewObject != null)
        {
            Destroy(previewObject);
        }

        previewObject = null;
        previewRenderers = null;
        previewTowerBase = null;

        CreatePreview();
    }

    private bool IsPointerOverUI()
    {
        return
            EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject();
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
            return;

        if (!isPlacing ||
            previewObject == null ||
            currentTowerData == null)
        {
            return;
        }

        Gizmos.color =
            currentPositionValid
                ? Color.green
                : Color.red;

        Gizmos.DrawWireSphere(
            previewObject.transform.position,
            currentTowerData.placementRadius
        );
    }
}