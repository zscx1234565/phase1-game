using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance;

    public RunState CurrentState { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        EnterPrepareState();
    }

    public void EnterPrepareState()
    {
        CurrentState = RunState.Prepare;
        Debug.Log("========== PREPARE ==========");
    }

    public void StartCombat()
    {
        if (CurrentState != RunState.Prepare)
        {
            Debug.Log("当前不是准备阶段，不能开始战斗。");
            return;
        }

        if (WaveManager.Instance == null)
        {
            Debug.LogError("场景中没有 WaveManager。");
            return;
        }

        CurrentState = RunState.Combat;
        Debug.Log("========== COMBAT ==========");

        WaveManager.Instance.StartNextWave();
    }

    public void OnWaveFinished()
    {
        if (CurrentState != RunState.Combat)
            return;

        CurrentState = RunState.Reward;
        Debug.Log("========== REWARD ==========");

        if (BlessingManager.Instance != null)
        {
            BlessingManager.Instance.Show3Choices();
        }
        else
        {
            Debug.LogWarning("场景中没有 BlessingManager，直接回到准备阶段。");
            OnBlessingFinished();
        }
    }

    public void OnBlessingFinished()
    {
        EnterPrepareState();
    }

    public bool IsPrepare()
    {
        return CurrentState == RunState.Prepare;
    }

    public bool IsCombat()
    {
        return CurrentState == RunState.Combat;
    }

    public bool IsReward()
    {
        return CurrentState == RunState.Reward;
    }

    public bool IsGameOver()
    {
        return CurrentState == RunState.GameOver;
    }

    public void GameOver()
    {
        CurrentState = RunState.GameOver;
        Debug.Log("========== GAME OVER ==========");
    }
}