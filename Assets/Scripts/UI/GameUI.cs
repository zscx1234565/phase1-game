using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("Text References")]
    public TMP_Text livesText;
    public TMP_Text goldText;
    public TMP_Text waveText;
    public TMP_Text sanityText;
    public TMP_Text pollutionText;
    public TMP_Text wavePreviewText;

    [Header("Button References")]
    public Button startWaveButton;
    public TMP_Text startWaveButtonText;

    private void Start()
    {
        if (startWaveButton != null)
        {
            startWaveButton.onClick.RemoveAllListeners();
            startWaveButton.onClick.AddListener(OnClickStartWave);
        }

        RefreshUI();
        RefreshWaveButtonState();
    }

    private void Update()
    {
        RefreshUI();
        RefreshWaveButtonState();
    }

    private void RefreshUI()
    {
        if (GameManager.Instance != null)
        {
            if (livesText != null)
                livesText.text = "生命: " + GameManager.Instance.GetLives();

            if (goldText != null)
                goldText.text = "金币: " + GameManager.Instance.GetGold();

            if (sanityText != null)
                sanityText.text = "理智: " + GameManager.Instance.GetSanity();
        }

        if (WaveManager.Instance != null && waveText != null)
        {
            waveText.text = "波次: " + WaveManager.Instance.GetCurrentWave();
        }

        RefreshPollutionText();
        RefreshWavePreviewText();
    }

    private void RefreshPollutionText()
    {
        if (pollutionText == null)
            return;

        if (SanityPollutionSystem.Instance == null)
        {
            pollutionText.text = "污染：未启用";
            return;
        }

        string stageName = SanityPollutionSystem.Instance.GetCurrentStageName();

        int nextMutantCount = 0;

        if (WaveManager.Instance != null)
        {
            nextMutantCount = WaveManager.Instance.GetNextWaveMutantEnemyCount();
        }

        pollutionText.text =
            "污染：" + stageName +
            "\n下波畸变：" + nextMutantCount;
    }

    private void RefreshWavePreviewText()
    {
        if (wavePreviewText == null)
            return;

        if (WaveManager.Instance == null)
        {
            wavePreviewText.text = "下波预告：无 WaveManager";
            return;
        }

        if (RunManager.Instance != null && RunManager.Instance.IsCombat())
        {
            wavePreviewText.text =
                "战斗中" +
                "\n当前第 " + WaveManager.Instance.GetCurrentWave() + " 波";
            return;
        }

        if (RunManager.Instance != null && RunManager.Instance.IsReward())
        {
            wavePreviewText.text =
                "选择赐福" +
                "\n完成后进入下一波准备";
            return;
        }

        wavePreviewText.text = WaveManager.Instance.GetNextWavePreviewText();
    }

    private void RefreshWaveButtonState()
    {
        if (startWaveButton == null || startWaveButtonText == null)
            return;

        if (RunManager.Instance == null)
        {
            startWaveButton.interactable = false;
            startWaveButtonText.text = "No RunManager";
            return;
        }

        if (RunManager.Instance.IsPrepare())
        {
            startWaveButton.interactable = true;

            int nextWave = 1;
            int nextWaveEnemyCount = 0;
            int nextMutantEnemyCount = 0;
            int nextBossEnemyCount = 0;

            if (WaveManager.Instance != null)
            {
                nextWave = WaveManager.Instance.GetCurrentWave() + 1;
                nextWaveEnemyCount = WaveManager.Instance.GetNextWaveEnemyCount();
                nextMutantEnemyCount = WaveManager.Instance.GetNextWaveMutantEnemyCount();
                nextBossEnemyCount = WaveManager.Instance.GetNextWaveBossEnemyCount();
            }

            string buttonText =
                "开始第 " + nextWave + " 波" +
                "（" + nextWaveEnemyCount;

            if (nextMutantEnemyCount > 0)
            {
                buttonText += " + 畸变 " + nextMutantEnemyCount;
            }

            if (nextBossEnemyCount > 0)
            {
                buttonText += " + Boss " + nextBossEnemyCount;
            }

            buttonText += "）";

            startWaveButtonText.text = buttonText;
        }
        else if (RunManager.Instance.IsCombat())
        {
            startWaveButton.interactable = false;
            startWaveButtonText.text = "战斗中...";
        }
        else if (RunManager.Instance.IsReward())
        {
            startWaveButton.interactable = false;
            startWaveButtonText.text = "选择赐福";
        }
        else
        {
            startWaveButton.interactable = false;
            startWaveButtonText.text = "Game Over";
        }
    }

    private void OnClickStartWave()
    {
        if (RunManager.Instance == null)
        {
            Debug.LogError("场景中没有 RunManager。");
            return;
        }

        RunManager.Instance.StartCombat();
    }
}