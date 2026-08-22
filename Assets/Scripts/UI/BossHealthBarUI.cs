using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBarUI : MonoBehaviour
{
    public static BossHealthBarUI Instance;

    [Header("UI References")]
    public GameObject healthBarPanel;
    public Slider healthSlider;
    public TMP_Text bossNameText;
    public TMP_Text healthValueText;

    private readonly List<EnemyHealth> activeBosses = new List<EnemyHealth>();
    private EnemyHealth currentBoss;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (healthBarPanel != null)
        {
            healthBarPanel.SetActive(false);
        }

        Debug.Log("BossHealthBarUI 初始化成功");
    }

    public void RegisterBoss(EnemyHealth boss)
    {
        if (boss == null)
            return;

        RemoveInvalidBosses();

        if (!activeBosses.Contains(boss))
        {
            activeBosses.Add(boss);
        }

        currentBoss = boss;

        ShowCurrentBoss();
    }

    public void UpdateBossHealth(EnemyHealth boss)
    {
        if (boss == null)
            return;

        if (boss != currentBoss)
            return;

        RefreshHealthBar();
    }

    public void UnregisterBoss(EnemyHealth boss)
    {
        if (boss == null)
            return;

        activeBosses.Remove(boss);

        if (currentBoss != boss)
            return;

        currentBoss = null;

        RemoveInvalidBosses();

        if (activeBosses.Count > 0)
        {
            currentBoss = activeBosses[activeBosses.Count - 1];
            ShowCurrentBoss();
        }
        else
        {
            Hide();
        }
    }

    private void ShowCurrentBoss()
    {
        if (currentBoss == null)
        {
            Hide();
            return;
        }

        if (healthBarPanel == null)
        {
            Debug.LogError("BossHealthBarUI 没有绑定 Health Bar Panel！");
            return;
        }

        healthBarPanel.SetActive(true);

        RefreshHealthBar();
    }

    private void RefreshHealthBar()
    {
        if (currentBoss == null)
            return;

        int currentHealth = currentBoss.GetCurrentHealth();
        int maxHealth = currentBoss.GetMaxHealth();

        if (maxHealth < 1)
            maxHealth = 1;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (bossNameText != null)
        {
            bossNameText.text = currentBoss.GetEnemyDisplayName();
        }

        if (healthSlider != null)
        {
            healthSlider.minValue = 0;
            healthSlider.maxValue = maxHealth;
            healthSlider.SetValueWithoutNotify(currentHealth);
        }

        if (healthValueText != null)
        {
            healthValueText.text = currentHealth + " / " + maxHealth;
        }
    }

    private void RemoveInvalidBosses()
    {
        for (int i = activeBosses.Count - 1; i >= 0; i--)
        {
            if (activeBosses[i] == null)
            {
                activeBosses.RemoveAt(i);
            }
        }
    }

    public void Hide()
    {
        currentBoss = null;

        if (healthBarPanel != null)
        {
            healthBarPanel.SetActive(false);
        }
    }
}