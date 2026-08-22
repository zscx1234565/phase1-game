using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private enum SpawnEnemyKind
    {
        Normal,
        Mutant,
        Boss
    }

    [Header("Enemy Prefabs")]
    public GameObject enemyPrefab;
    public GameObject mutantEnemyPrefab;
    public GameObject bossEnemyPrefab;

    [Header("Spawn Point")]
    public Transform spawnPoint;

    [Header("Spawn Settings")]
    public float spawnInterval = 1f;

    private bool isSpawning = false;

    public bool IsSpawning => isSpawning;

    public void StartSpawnWave(int normalEnemyCount)
    {
        StartSpawnWave(normalEnemyCount, 0, 0);
    }

    public void StartSpawnWave(int normalEnemyCount, int mutantEnemyCount)
    {
        StartSpawnWave(normalEnemyCount, mutantEnemyCount, 0);
    }

    public void StartSpawnWave(int normalEnemyCount, int mutantEnemyCount, int bossEnemyCount)
    {
        StartSpawnWave(
            normalEnemyCount,
            mutantEnemyCount,
            bossEnemyCount,
            spawnInterval,
            1f,
            1f,
            1f
        );
    }

    public void StartSpawnWave(
        int normalEnemyCount,
        int mutantEnemyCount,
        int bossEnemyCount,
        float customSpawnInterval,
        float enemyHealthMultiplier,
        float enemySpeedMultiplier,
        float goldRewardMultiplier
    )
    {
        if (isSpawning)
        {
            Debug.Log("EnemySpawner 正在刷怪中，不能重复开始一波。");
            return;
        }

        StartCoroutine(
            SpawnEnemies(
                normalEnemyCount,
                mutantEnemyCount,
                bossEnemyCount,
                customSpawnInterval,
                enemyHealthMultiplier,
                enemySpeedMultiplier,
                goldRewardMultiplier
            )
        );
    }

    private IEnumerator SpawnEnemies(
        int normalEnemyCount,
        int mutantEnemyCount,
        int bossEnemyCount,
        float customSpawnInterval,
        float enemyHealthMultiplier,
        float enemySpeedMultiplier,
        float goldRewardMultiplier
    )
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawner 缺少 enemyPrefab！");
            yield break;
        }

        isSpawning = true;

        int totalEnemies = normalEnemyCount + mutantEnemyCount;

        // 生成普通怪和畸变怪
        for (int i = 0; i < totalEnemies; i++)
        {
            if (i < normalEnemyCount)
            {
                SpawnOneEnemy(SpawnEnemyKind.Normal);
            }
            else
            {
                SpawnOneEnemy(SpawnEnemyKind.Mutant);
            }

            yield return new WaitForSeconds(customSpawnInterval);
        }

        // 生成Boss
        for (int i = 0; i < bossEnemyCount; i++)
        {
            SpawnOneEnemy(SpawnEnemyKind.Boss);
            yield return new WaitForSeconds(customSpawnInterval);
        }

        isSpawning = false;
        Debug.Log("本波怪物刷完了！");
    }

    private GameObject SpawnOneEnemy(SpawnEnemyKind kind)
    {
        GameObject prefabToSpawn = GetPrefabForKind(kind);

        Vector3 spawnPosition = Vector3.zero;

        if (spawnPoint != null)
        {
            spawnPosition = spawnPoint.position;
        }

        GameObject enemy = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);

        switch (kind)
        {
            case SpawnEnemyKind.Mutant:
                Debug.Log("生成畸变怪：" + enemy.name);
                break;

            case SpawnEnemyKind.Boss:
                Debug.Log("生成 Boss：" + enemy.name);
                EnemyHealth health = enemy.GetComponent<EnemyHealth>();
                if (health != null)
                {
                    health.RegisterAsBoss();
                }
                break;
        }

        return enemy;
    }

    private GameObject GetPrefabForKind(SpawnEnemyKind kind)
    {
        switch (kind)
        {
            case SpawnEnemyKind.Mutant:
                return mutantEnemyPrefab != null ? mutantEnemyPrefab : enemyPrefab;

            case SpawnEnemyKind.Boss:
                return bossEnemyPrefab != null ? bossEnemyPrefab : enemyPrefab;

            case SpawnEnemyKind.Normal:
            default:
                return enemyPrefab;
        }
    }
}
