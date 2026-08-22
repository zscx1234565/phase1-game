using System.Collections;
using UnityEngine;

namespace GuardLighthouse.Phase1
{
    /// <summary>
    /// Phase 1 测试场景的简化敌人生成器
    /// </summary>
    public sealed class Phase1EnemySpawner : MonoBehaviour
    {
        [Header("敌人 Prefab")]
        [SerializeField] private GameObject enemyPrefab;

        [Header("循环路径点")]
        [SerializeField] private Transform[] waypoints;

        [Header("波次设置")]
        [SerializeField] private int enemiesPerWave = 10;
        [SerializeField] private float spawnInterval = 1.5f;
        [SerializeField] private float waveInterval = 5f;
        [SerializeField] private bool autoStart = true;

        [Header("敌人属性")]
        [SerializeField] private int baseHealth = 20;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private int goldReward = 10;

        [Header("精英怪设置")]
        [SerializeField] private bool enableElites = true;
        [SerializeField] private int elitesPerWave = 1;
        [SerializeField] private float eliteHealthMultiplier = 2.5f;
        [SerializeField] private float eliteSizeMultiplier = 1.5f;
        [SerializeField] private int eliteGoldBonus = 50;
        [SerializeField] private Color eliteColor = new Color(1f, 0.84f, 0f);

        private int currentWave = 0;
        private bool isSpawning = false;
        private int aliveEnemyCount = 0;
        private int elitesSpawnedThisWave = 0;

        public int CurrentWave => currentWave;
        public int AliveEnemyCount => aliveEnemyCount;

        private void Start()
        {
            if (autoStart)
            {
                StartNextWave();
            }
        }

        public void StartNextWave()
        {
            if (isSpawning)
            {
                Debug.Log("[Phase 1 Spawner] 正在生成中，无法开始新波次");
                return;
            }

            currentWave++;
            StartCoroutine(SpawnWaveCoroutine());
        }

        private IEnumerator SpawnWaveCoroutine()
        {
            isSpawning = true;
            elitesSpawnedThisWave = 0;

            int waveHealth = Mathf.RoundToInt(baseHealth * (1f + currentWave * 0.2f));
            int waveEnemyCount = enemiesPerWave + Mathf.FloorToInt(currentWave * 0.5f);

            Debug.Log($"[Phase 1 Spawner] 第 {currentWave} 波开始：{waveEnemyCount} 个敌人，血量 {waveHealth}");

            if (enableElites)
            {
                Debug.Log($"⭐⭐⭐ 本波将生成 {elitesPerWave} 个精英怪！⭐⭐⭐");
            }

            // 计算精英怪生成位置（分散在波次中）
            int eliteSpawnInterval = waveEnemyCount / (elitesPerWave + 1);

            for (int i = 0; i < waveEnemyCount; i++)
            {
                bool shouldBeElite = enableElites &&
                                     elitesSpawnedThisWave < elitesPerWave &&
                                     i > 0 &&
                                     (i % eliteSpawnInterval == 0);

                SpawnEnemy(waveHealth, shouldBeElite);

                if (shouldBeElite)
                {
                    elitesSpawnedThisWave++;
                }

                yield return new WaitForSeconds(spawnInterval);
            }

            isSpawning = false;

            // 等待所有敌人被消灭后自动开始下一波
            StartCoroutine(WaitForWaveComplete());
        }

        private IEnumerator WaitForWaveComplete()
        {
            yield return new WaitForSeconds(2f);

            while (aliveEnemyCount > 0)
            {
                yield return new WaitForSeconds(1f);
            }

            Debug.Log($"[Phase 1 Spawner] 第 {currentWave} 波完成！{waveInterval} 秒后开始下一波");
            yield return new WaitForSeconds(waveInterval);

            StartNextWave();
        }

        private void SpawnEnemy(int health, bool isElite = false)
        {
            if (enemyPrefab == null)
            {
                Debug.LogError("[Phase 1 Spawner] 敌人 Prefab 未设置！");
                return;
            }

            Vector3 spawnPos = (waypoints != null && waypoints.Length > 0) ? waypoints[0].position : Vector3.zero;
            GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            enemy.name = isElite ? $"EliteEnemy_Wave{currentWave}" : $"Enemy_Wave{currentWave}_{aliveEnemyCount}";

            // 配置敌人循环移动组件
            Phase1EnemyCircularMover mover = enemy.GetComponent<Phase1EnemyCircularMover>();
            if (mover == null)
            {
                mover = enemy.AddComponent<Phase1EnemyCircularMover>();
            }
            mover.Configure(waypoints, moveSpeed);

            // 配置敌人生命值组件
            Phase1EnemyHealth enemyHealth = enemy.GetComponent<Phase1EnemyHealth>();
            if (enemyHealth == null)
            {
                enemyHealth = enemy.AddComponent<Phase1EnemyHealth>();
            }

            int finalHealth = health;
            int finalGold = goldReward;

            // 如果是精英怪，应用精英属性
            if (isElite)
            {
                Debug.Log("⭐⭐⭐ 生成精英怪！⭐⭐⭐");

                finalHealth = Mathf.RoundToInt(health * eliteHealthMultiplier);
                finalGold = goldReward + eliteGoldBonus;

                // 修改外观
                enemy.transform.localScale = Vector3.one * eliteSizeMultiplier;

                Renderer renderer = enemy.GetComponent<Renderer>();
                if (renderer != null)
                {
                    Material mat = new Material(renderer.material);
                    mat.color = eliteColor;
                    renderer.material = mat;
                    Debug.Log($"✓ 精英怪颜色: {eliteColor}");
                }

                Debug.Log($"✓ 精英怪属性 - 生命: {finalHealth}, 金币: {finalGold}, 大小: {eliteSizeMultiplier}");
            }

            enemyHealth.Configure(finalHealth, finalGold, OnEnemyDied, isElite);

            aliveEnemyCount++;

            // 通知灯塔
            if (Phase1Lighthouse.Instance != null)
            {
                Phase1Lighthouse.Instance.OnEnemySpawned();
            }
        }

        private void OnEnemyDied()
        {
            aliveEnemyCount--;
            if (aliveEnemyCount < 0) aliveEnemyCount = 0;

            // 通知灯塔
            if (Phase1Lighthouse.Instance != null)
            {
                Phase1Lighthouse.Instance.OnEnemyDied();
            }
        }
    }
}
