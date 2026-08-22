using UnityEngine;

public enum TowerKind
{
    Basic,
    Cannon
}

public class TowerAttack : MonoBehaviour
{
    [Header("Tower Type")]
    public TowerKind towerKind = TowerKind.Basic;

    [Header("Attack Settings")]
    public float attackRange = 3.5f;
    public float attackInterval = 0.5f;
    public int damage = 2;

    private float attackTimer = 0f;

    private void Update()
    {
        float finalAttackInterval = GetFinalAttackInterval();

        attackTimer += Time.deltaTime;

        if (attackTimer >= finalAttackInterval)
        {
            attackTimer = 0f;
            Attack();
        }
    }

    private void Attack()
    {
        EnemyHealth target = GetNearestEnemyInRange();

        if (target == null)
        {
            return;
        }

        int finalDamage = GetFinalDamage();

        int targetId = target.GetInstanceID();

        target.TakeDamage(finalDamage);

        Debug.Log($"{gameObject.name} 攻击 Enemy #{targetId}，造成 {finalDamage} 点伤害");
    }

    private EnemyHealth GetNearestEnemyInRange()
    {
        float finalRange = GetFinalAttackRange();

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, finalRange);

        EnemyHealth nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;

            if (!hit.CompareTag("Enemy")) continue;

            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null) continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private int GetFinalDamage()
    {
        float multiplier = 1f;

        if (BlessingSystem.Instance != null)
        {
            if (towerKind == TowerKind.Basic)
            {
                multiplier *= BlessingSystem.Instance.basicTowerDamageMultiplier;
            }
            else if (towerKind == TowerKind.Cannon)
            {
                multiplier *= BlessingSystem.Instance.cannonTowerDamageMultiplier;
            }
        }

        int finalDamage = Mathf.RoundToInt(damage * multiplier);

        if (finalDamage < 1)
            finalDamage = 1;

        return finalDamage;
    }

    private float GetFinalAttackInterval()
    {
        float multiplier = 1f;

        if (BlessingSystem.Instance != null)
        {
            multiplier = BlessingSystem.Instance.globalAttackSpeedMultiplier;
        }

        if (multiplier <= 0f)
            multiplier = 1f;

        float finalInterval = attackInterval / multiplier;

        if (finalInterval < 0.05f)
            finalInterval = 0.05f;

        return finalInterval;
    }

    private float GetFinalAttackRange()
    {
        float multiplier = 1f;

        if (BlessingSystem.Instance != null)
        {
            multiplier = BlessingSystem.Instance.globalRangeMultiplier;
        }

        if (multiplier <= 0f)
            multiplier = 1f;

        return attackRange * multiplier;
    }

    public void SetStats(int newDamage, float newAttackInterval)
    {
        damage = newDamage;
        attackInterval = newAttackInterval;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        float range = attackRange;

        if (Application.isPlaying && BlessingSystem.Instance != null)
        {
            range = GetFinalAttackRange();
        }

        Gizmos.DrawWireSphere(transform.position, range);
    }
}