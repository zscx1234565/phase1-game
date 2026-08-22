using System;
using UnityEngine;

namespace GuardLighthouse.Phase1
{
    /// <summary>
    /// Phase 1 敌人生命值组件
    /// </summary>
    public sealed class Phase1EnemyHealth : MonoBehaviour
    {
        private int maxHealth = 20;
        private int currentHealth;
        private int goldReward = 10;
        private Action onDiedCallback;
        private bool isDead = false;
        private bool isElite = false;

        public int MaxHealth => maxHealth;
        public int CurrentHealth => currentHealth;
        public bool IsDead => isDead;
        public bool IsElite => isElite;

        public void Configure(int health, int gold, Action onDied, bool elite = false)
        {
            maxHealth = Mathf.Max(1, health);
            currentHealth = maxHealth;
            goldReward = Mathf.Max(0, gold);
            onDiedCallback = onDied;
            isElite = elite;
        }

        public void TakeDamage(int damage)
        {
            if (isDead)
            {
                return;
            }

            currentHealth -= damage;

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public void ReachEnd()
        {
            // 到达终点，不给奖励
            isDead = true;
            onDiedCallback?.Invoke();
            Destroy(gameObject);
        }

        private void Die()
        {
            isDead = true;

            // 给予金币奖励
            Phase1EconomyBridge.Add(goldReward);

            // 如果是精英怪，触发特殊奖励
            if (isElite && Phase1EliteRewardManager.Instance != null)
            {
                Phase1EliteRewardManager.Instance.OnEliteKilled(goldReward);
            }

            // 通知生成器
            onDiedCallback?.Invoke();

            // 销毁敌人
            Destroy(gameObject);
        }
    }
}
