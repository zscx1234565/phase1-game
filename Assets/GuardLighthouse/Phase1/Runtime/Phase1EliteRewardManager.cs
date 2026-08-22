using UnityEngine;

namespace GuardLighthouse.Phase1
{
    /// <summary>
    /// Phase1 精英怪奖励管理器
    /// 处理精英怪击杀后的特殊奖励
    /// </summary>
    public class Phase1EliteRewardManager : MonoBehaviour
    {
        public static Phase1EliteRewardManager Instance;

        [Header("奖励设置")]
        [Tooltip("额外金币奖励")]
        public int bonusGoldReward = 30;

        [Tooltip("恢复生命值")]
        public int healthRestore = 2;

        [Tooltip("奖励类型")]
        public Phase1EliteRewardType rewardType = Phase1EliteRewardType.ExtraGold;

        [Header("统计")]
        public int totalElitesKilled = 0;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        /// <summary>
        /// 精英怪被击杀时调用
        /// </summary>
        public void OnEliteKilled(int baseGoldReward)
        {
            totalElitesKilled++;

            Debug.Log("=================================================");
            Debug.Log($"✨✨✨ 精英怪被击杀！（第 {totalElitesKilled} 个）✨✨✨");
            Debug.Log("=================================================");

            switch (rewardType)
            {
                case Phase1EliteRewardType.ExtraGold:
                    GiveExtraGold();
                    break;

                case Phase1EliteRewardType.HealthRestore:
                    RestoreHealth();
                    break;

                case Phase1EliteRewardType.InstantCash:
                    GiveInstantCash();
                    break;
            }

            Debug.Log($"💰 基础金币: {baseGoldReward}");
            Debug.Log($"📊 本局击杀精英总数: {totalElitesKilled}");
            Debug.Log("=================================================");
        }

        private void GiveExtraGold()
        {
            if (Phase1TestEconomy.Instance != null)
            {
                Phase1TestEconomy.Instance.AddGold(bonusGoldReward);
                Debug.Log($"💰💰💰 额外金币奖励: +{bonusGoldReward}");
            }
        }

        private void RestoreHealth()
        {
            // Phase1系统没有生命值概念，转换为金币奖励
            Debug.Log($"❤️❤️❤️ 生命恢复奖励转换为金币");
            if (Phase1TestEconomy.Instance != null)
            {
                Phase1TestEconomy.Instance.AddGold(bonusGoldReward);
                Debug.Log($"💰 获得金币: +{bonusGoldReward}");
            }
        }

        private void GiveInstantCash()
        {
            int cashAmount = 100;
            if (Phase1TestEconomy.Instance != null)
            {
                Phase1TestEconomy.Instance.AddGold(cashAmount);
                Debug.Log($"💎💎💎 获得大量金币: +{cashAmount}");
            }
        }

        /// <summary>
        /// 重置统计
        /// </summary>
        public void ResetStats()
        {
            totalElitesKilled = 0;
        }
    }

    /// <summary>
    /// Phase1 精英怪奖励类型
    /// </summary>
    public enum Phase1EliteRewardType
    {
        ExtraGold,      // 额外金币 +30
        HealthRestore,  // 恢复生命 +2
        InstantCash     // 大量金币 +100
    }
}
