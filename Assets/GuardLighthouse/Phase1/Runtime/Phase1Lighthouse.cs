using UnityEngine;

namespace GuardLighthouse.Phase1
{
    /// <summary>
    /// Phase 1 灯塔系统 - 根据场上存活敌人数量降低亮度
    /// </summary>
    public sealed class Phase1Lighthouse : MonoBehaviour
    {
        public static Phase1Lighthouse Instance { get; private set; }

        [Header("灯塔设置")]
        [SerializeField] private Light lighthouseLight;
        [SerializeField] private int stage1Threshold = 10; // 阶段1警告
        [SerializeField] private int stage2Threshold = 20; // 阶段2危险
        [SerializeField] private int stage3Threshold = 30; // 阶段3游戏结束
        [SerializeField] private float maxIntensity = 8f;
        [SerializeField] private float minIntensity = 0.5f;

        private int currentAliveEnemies = 0;
        private int currentStage = 0;

        public int CurrentAliveEnemies => currentAliveEnemies;
        public int MaxAliveEnemies => stage3Threshold;
        public bool IsOverloaded => currentAliveEnemies >= stage3Threshold;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (lighthouseLight == null)
            {
                lighthouseLight = GetComponentInChildren<Light>();
            }

            if (lighthouseLight != null)
            {
                Debug.Log("[灯塔] 灯塔系统已启动");
            }
            else
            {
                Debug.LogWarning("[灯塔] 未找到灯光组件！");
            }

            UpdateLightIntensity();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void OnEnemySpawned()
        {
            currentAliveEnemies++;
            UpdateLightIntensity();
            CheckStageChange();

            if (IsOverloaded)
            {
                GameOver();
            }
        }

        public void OnEnemyDied()
        {
            currentAliveEnemies--;
            if (currentAliveEnemies < 0) currentAliveEnemies = 0;
            UpdateLightIntensity();
        }

        private void CheckStageChange()
        {
            int newStage = 0;
            if (currentAliveEnemies >= stage3Threshold)
            {
                newStage = 3;
            }
            else if (currentAliveEnemies >= stage2Threshold)
            {
                newStage = 2;
            }
            else if (currentAliveEnemies >= stage1Threshold)
            {
                newStage = 1;
            }

            if (newStage != currentStage && newStage > currentStage)
            {
                currentStage = newStage;
                ShowStageWarning(currentStage);
            }
        }

        private void ShowStageWarning(int stage)
        {
            switch (stage)
            {
                case 1:
                    Debug.LogWarning($"[灯塔 阶段1] 警告！敌人数量达到 {currentAliveEnemies}/{stage1Threshold}，灯塔开始变暗");
                    break;
                case 2:
                    Debug.LogWarning($"[灯塔 阶段2] 危险！敌人数量达到 {currentAliveEnemies}/{stage2Threshold}，灯塔严重衰减");
                    break;
                case 3:
                    Debug.LogError($"[灯塔 阶段3] 临界！敌人数量达到 {currentAliveEnemies}/{stage3Threshold}");
                    break;
            }
        }

        private void UpdateLightIntensity()
        {
            if (lighthouseLight == null) return;

            float ratio = 1f - (float)currentAliveEnemies / stage3Threshold;
            ratio = Mathf.Clamp01(ratio);
            lighthouseLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, ratio);

            // 修改灯光颜色：从白色到红色
            lighthouseLight.color = Color.Lerp(Color.red, Color.white, ratio);
        }

        private void GameOver()
        {
            Debug.LogError($"[灯塔] 敌人过载！当前 {currentAliveEnemies}/{stage3Threshold}，游戏结束！");
            Time.timeScale = 0f;
        }
    }
}
