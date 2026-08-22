using UnityEngine;

public enum EnemyKind
{
    Normal,
    Mutant,
    Boss
}

public class EnemyStats : MonoBehaviour
{
    [Header("Basic Info")]
    public string enemyName = "Enemy";
    public EnemyKind enemyKind = EnemyKind.Normal;

    [Header("Compatibility")]
    public bool isMutant = false;

    [Header("Health")]
    public int maxHealth = 5;

    [Header("Reward")]
    public int goldReward = 10;

    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Leak Damage")]
    public int lifeDamage = 1;
    public int sanityDamage = 0;

    public bool IsMutantEnemy()
    {
        return enemyKind == EnemyKind.Mutant || isMutant;
    }

    public bool IsBossEnemy()
    {
        return enemyKind == EnemyKind.Boss;
    }

    public string GetDisplayName()
    {
        if (!string.IsNullOrEmpty(enemyName))
            return enemyName;

        switch (enemyKind)
        {
            case EnemyKind.Mutant:
                return "畸变怪";

            case EnemyKind.Boss:
                return "Boss";

            default:
                return "普通怪";
        }
    }
}