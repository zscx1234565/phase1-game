using UnityEngine;
using UnityEngine.EventSystems;

public class BuildSpot : MonoBehaviour
{
    private bool isBuilt;
    private GameObject builtTower;

    public bool IsBuilt => isBuilt;
    public GameObject BuiltTower => builtTower;

    private void OnMouseDown()
    {
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (isBuilt)
        {
            TowerBase towerBase =
                builtTower != null ? builtTower.GetComponent<TowerBase>() : null;

            if (towerBase == null)
            {
                Debug.LogError("已建造的塔缺少 TowerBase！");
                return;
            }

            if (TowerActionUI.Instance == null)
            {
                Debug.LogError("场景中没有 TowerActionUI！");
                return;
            }

            TowerActionUI.Instance.OpenMenu(this, towerBase);
            return;
        }

        if (BuildMenuUI.Instance == null)
        {
            Debug.LogError("场景中没有 BuildMenuUI！");
            return;
        }

        BuildMenuUI.Instance.OpenMenu(this);
    }

    public bool BuildTower(TowerData towerData)
    {
        if (isBuilt)
        {
            Debug.Log("这个位置已经建过塔了。");
            return false;
        }

        if (!ValidateTowerData(towerData))
            return false;

        if (GameManager.Instance == null)
        {
            Debug.LogError("场景中没有 GameManager！");
            return false;
        }

        if (!GameManager.Instance.SpendGold(towerData.cost))
        {
            Debug.Log($"金币不足，无法建造 {towerData.towerName}");
            return false;
        }

        GameObject newTower = Instantiate(
            towerData.towerPrefab,
            transform.position,
            Quaternion.identity
        );

        TowerBase towerBase = newTower.GetComponent<TowerBase>();

        if (towerBase == null)
        {
            Debug.LogError("新建的塔缺少 TowerBase，请给塔 Prefab 挂上 TowerBase！");
            Destroy(newTower);
            GameManager.Instance.AddGold(towerData.cost);
            return false;
        }

        builtTower = newTower;
        isBuilt = true;

        towerBase.Initialize(towerData, this);

        Debug.Log($"建造成功：{towerData.towerName}");
        return true;
    }

    public bool ReplaceTower(
        TowerBase currentTower,
        TowerData targetTowerData,
        int inheritedInvestment,
        out TowerBase evolvedTower
    )
    {
        evolvedTower = null;

        if (!isBuilt || currentTower == null || builtTower != currentTower.gameObject)
        {
            Debug.LogError("ReplaceTower 失败：BuildSpot 当前塔与请求进化的塔不一致。");
            return false;
        }

        if (!ValidateTowerData(targetTowerData))
            return false;

        GameObject newTower = Instantiate(
            targetTowerData.towerPrefab,
            transform.position,
            Quaternion.identity
        );

        TowerBase newTowerBase = newTower.GetComponent<TowerBase>();

        if (newTowerBase == null)
        {
            Debug.LogError("进化目标 Prefab 缺少 TowerBase！");
            Destroy(newTower);
            return false;
        }

        builtTower = newTower;
        isBuilt = true;

        newTowerBase.Initialize(
            targetTowerData,
            this,
            inheritedInvestment,
            targetTowerData.startingLevel
        );

        evolvedTower = newTowerBase;

        Destroy(currentTower.gameObject);
        return true;
    }

    public void ClearBuiltTower()
    {
        builtTower = null;
        isBuilt = false;
    }

    public void HandleTowerDestroyed(TowerBase tower)
    {
        if (tower == null)
            return;

        if (builtTower == tower.gameObject)
        {
            ClearBuiltTower();
        }
    }

    private bool ValidateTowerData(TowerData towerData)
    {
        if (towerData == null)
        {
            Debug.LogError("TowerData 为空！");
            return false;
        }

        if (towerData.towerPrefab == null)
        {
            Debug.LogError($"{towerData.towerName} 没有设置 towerPrefab！");
            return false;
        }

        return true;
    }
}
