using UnityEngine;

namespace GuardLighthouse.Phase1
{
    /// <summary>
    /// Phase 1 炮弹 - 飞向目标造成伤害
    /// </summary>
    public sealed class Phase1Projectile : MonoBehaviour
    {
        private Transform target;
        private int damage;
        private float speed = 8f;

        public void Initialize(Transform targetTransform, int dmg)
        {
            target = targetTransform;
            damage = dmg;
        }

        private void Update()
        {
            if (target == null)
            {
                Destroy(gameObject);
                return;
            }

            // 飞向目标
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;

            // 到达目标
            if (Vector3.Distance(transform.position, target.position) < 0.3f)
            {
                HitTarget();
            }
        }

        private void HitTarget()
        {
            if (target != null)
            {
                Phase1EnemyHealth health = target.GetComponent<Phase1EnemyHealth>();
                if (health != null)
                {
                    health.TakeDamage(damage);
                }
            }

            Destroy(gameObject);
        }
    }
}
