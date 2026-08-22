using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 5;
    public int goldReward = 10;

    [Header("Display Settings")]
    public string enemyDisplayName = "Enemy";

    private EnemyStats enemyStats;

    private int currentHealth;
    private bool isDead = false;
    private bool hasRegisteredBossUI = false;

    private void Awake()
    {
        enemyStats = GetComponent<EnemyStats>();
        currentHealth = maxHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth > 0 ? maxHealth : 5;
    }

    public string GetEnemyDisplayName()
    {
        return string.IsNullOrEmpty(enemyDisplayName) ? "Enemy" : enemyDisplayName;
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= damage;

        // 更新Boss UI
        if (hasRegisteredBossUI && BossHealthBarUI.Instance != null)
        {
            BossHealthBarUI.Instance.UpdateBossHealth(this);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddGold(goldReward);
        }

        if (hasRegisteredBossUI)
        {
            if (BossHealthBarUI.Instance != null)
            {
                BossHealthBarUI.Instance.UnregisterBoss(this);
            }
            hasRegisteredBossUI = false;
        }

        Destroy(gameObject);
    }

    public void RegisterAsBoss()
    {
        if (BossHealthBarUI.Instance != null && !hasRegisteredBossUI)
        {
            BossHealthBarUI.Instance.RegisterBoss(this);
            hasRegisteredBossUI = true;
        }
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetHealthPercentage()
    {
        int max = GetMaxHealth();
        if (max <= 0)
        {
            return 0f;
        }

        return (float)currentHealth / max;
    }
}
