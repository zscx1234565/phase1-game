using UnityEngine;

namespace GuardLighthouse.Phase1
{
    /// <summary>
    /// Phase 1 敌人移动组件 - 简单直线移动到目标点
    /// </summary>
    public sealed class Phase1EnemyMover : MonoBehaviour
    {
        private Transform target;
        private float speed = 2f;
        private bool isMoving = false;

        public void Configure(Transform targetPoint, float moveSpeed)
        {
            target = targetPoint;
            speed = moveSpeed;
            isMoving = true;
        }

        private void Update()
        {
            if (!isMoving || target == null)
            {
                return;
            }

            // 朝目标点移动
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;

            // 到达目标点
            if (Vector3.Distance(transform.position, target.position) < 0.2f)
            {
                ReachTarget();
            }
        }

        private void ReachTarget()
        {
            isMoving = false;

            // 敌人到达终点，扣除玩家生命
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife(1);
            }

            // 销毁敌人
            Phase1EnemyHealth health = GetComponent<Phase1EnemyHealth>();
            if (health != null)
            {
                health.ReachEnd();
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
