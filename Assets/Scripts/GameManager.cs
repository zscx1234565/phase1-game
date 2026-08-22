using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player Stats")]
    public int playerLives = 20;
    public int playerGold = 200;
    public int playerSanity = 100;
    private bool isGameOver = false;

    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void LoseLife(int amount)
    {
        if (isGameOver) return;

        playerLives -= amount;
        if (playerLives < 0)
            playerLives = 0;

        Debug.Log("玩家生命剩余: " + playerLives);

        if (playerLives <= 0)
        {
            GameOver();
        }
    }

    public void AddGold(int amount)
    {
        playerGold += amount;
        Debug.Log("金币增加，当前金币: " + playerGold);
    }

    public bool SpendGold(int amount)
    {
        if (playerGold < amount)
        {
            Debug.Log("金币不足！");
            return false;
        }

        playerGold -= amount;
        Debug.Log("花费金币，当前金币: " + playerGold);
        return true;
    }

    private void GameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over！");
    }

    public int GetLives()
    {
        return playerLives;
    }

    public int GetGold()
    {
        return playerGold;
    }

    public void LoseSanity(int amount)
{
    playerSanity -= amount;

    if (playerSanity < 0)
        playerSanity = 0;

    Debug.Log("理智：" + playerSanity);
}

public void GainSanity(int amount)
{
    playerSanity += amount;

    if (playerSanity > 100)
        playerSanity = 100;

    Debug.Log("理智：" + playerSanity);
}

public int GetSanity()
{
    return playerSanity;
}
}