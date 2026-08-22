using UnityEngine;

namespace GuardLighthouse.Phase1
{
    /// <summary>
    /// Phase 1 塔攻击适配器 - 检测并攻击 Phase1EnemyHealth
    /// </summary>
    public sealed class Phase1TowerAttack : MonoBehaviour
    {
        [SerializeField] private float attackRange = 3.5f;
        [SerializeField] private float attackInterval = 1f;
        [SerializeField] private int damage = 5;
        [SerializeField] private GameObject projectilePrefab;

        private float attackTimer = 0f;

        private void Update()
        {
            attackTimer += Time.deltaTime;

            if (attackTimer >= attackInterval)
            {
                attackTimer = 0f;
                TryAttack();
            }
        }

        private void TryAttack()
        {
            Phase1EnemyHealth target = FindNearestEnemy();
            if (target == null) return;

            // 发射炮弹
            if (projectilePrefab != null)
            {
                GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                Phase1Projectile proj = projectile.GetComponent<Phase1Projectile>();
                if (proj != null)
                {
                    proj.Initialize(target.transform, damage);
                }
            }
            else
            {
                // 直接造成伤害
                target.TakeDamage(damage);
            }

            Debug.Log($"[Phase 1 Tower] {gameObject.name} 攻击敌人，造成 {damage} 伤害");
        }

        private Phase1EnemyHealth FindNearestEnemy()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, attackRange);
            Phase1EnemyHealth nearest = null;
            float nearestDist = float.MaxValue;

            foreach (Collider hit in hits)
            {
                Phase1EnemyHealth enemy = hit.GetComponent<Phase1EnemyHealth>();
                if (enemy != null && !enemy.IsDead)
                {
                    float dist = Vector3.Distance(transform.position, hit.transform.position);
                    if (dist < nearestDist)
                    {
                        nearestDist = dist;
                        nearest = enemy;
                    }
                }
            }

            return nearest;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
