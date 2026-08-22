using UnityEngine;

public class EnemyPathMover : MonoBehaviour
{
    [Header("Fallback Move Settings")]
    public float moveSpeed = 2f;

    private EnemyStats enemyStats;

    private Transform[] waypoints;
    private int currentWaypointIndex = 0;
    private bool hasReachedEnd = false;

    private void Start()
    {
        enemyStats = GetComponent<EnemyStats>();

        // 确保敌人的渲染层级正确
        SpriteLayerManager layerManager = GetComponent<SpriteLayerManager>();
        if (layerManager == null)
        {
            layerManager = gameObject.AddComponent<SpriteLayerManager>();
            layerManager.SetLayerType(SpriteLayerManager.LayerType.Enemy);
        }

        if (PathManager.Instance == null)
        {
            Debug.LogError("场景中没有 PathManager！");
            return;
        }

        waypoints = PathManager.Instance.GetWaypoints();

        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogError("PathManager 里没有配置 waypoints！");
            return;
        }

        transform.position = waypoints[0].position;
        currentWaypointIndex = 1;
    }

    private void Update()
    {
        if (hasReachedEnd) return;
        if (waypoints == null || waypoints.Length == 0) return;

        if (currentWaypointIndex >= waypoints.Length)
        {
            ReachEnd();
            return;
        }

        Transform target = waypoints[currentWaypointIndex];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            GetMoveSpeed() * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            currentWaypointIndex++;
        }
    }

    private float GetMoveSpeed()
    {
        if (enemyStats != null)
        {
            return enemyStats.moveSpeed;
        }

        return moveSpeed;
    }

    private void ReachEnd()
    {
        if (hasReachedEnd) return;

        hasReachedEnd = true;

        if (GameManager.Instance != null)
        {
            int lifeDamage = GetLifeDamage();
            int sanityDamage = GetSanityDamage();

            if (lifeDamage > 0)
            {
                GameManager.Instance.LoseLife(lifeDamage);
            }

            if (sanityDamage > 0)
            {
                GameManager.Instance.LoseSanity(sanityDamage);
            }

            LogLeakMessage(lifeDamage, sanityDamage);
        }
        else
        {
            Debug.LogError("场景中没有 GameManager！");
        }

        Destroy(gameObject);
    }

    private void LogLeakMessage(int lifeDamage, int sanityDamage)
    {
        if (enemyStats == null)
        {
            Debug.Log("敌人突破防线！生命 -" + lifeDamage);
            return;
        }

        if (enemyStats.IsBossEnemy())
        {
            Debug.Log("Boss 突破防线！生命 -" + lifeDamage + "，理智 -" + sanityDamage);
            return;
        }

        if (enemyStats.IsMutantEnemy())
        {
            Debug.Log("畸变怪突破防线！生命 -" + lifeDamage + "，理智 -" + sanityDamage);
            return;
        }

        Debug.Log("普通怪突破防线！生命 -" + lifeDamage);
    }

    private int GetLifeDamage()
    {
        if (enemyStats != null)
        {
            return enemyStats.lifeDamage;
        }

        return 1;
    }

    private int GetSanityDamage()
    {
        if (enemyStats != null)
        {
            return enemyStats.sanityDamage;
        }

        return 0;
    }
}