using UnityEngine;

[CreateAssetMenu(menuName = "TD/Wave Data")]
public class WaveData : ScriptableObject
{
    [Header("Basic Info")]
    public string waveName = "未命名波次";

    [TextArea]
    public string description;

    [Header("Enemy Count")]
    public int normalEnemyCount = 5;
    public int baseMutantEnemyCount = 0;
    public int bossEnemyCount = 0;

    [Header("Sanity Pollution")]
    public bool addSanityMutants = true;

    [Header("Spawn Settings")]
    public float spawnInterval = 1f;

    [Header("Wave Modifiers")]
    public float enemySpeedMultiplier = 1f;
    public float enemyHealthMultiplier = 1f;
    public float goldRewardMultiplier = 1f;
}