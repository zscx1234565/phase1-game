using UnityEngine;

namespace GuardLighthouse.Phase1
{
    /// <summary>
    /// Phase 1 敌人循环移动组件 - 沿路径循环移动
    /// </summary>
    public sealed class Phase1EnemyCircularMover : MonoBehaviour
    {
        private Transform[] waypoints;
        private float speed = 2f;
        private int currentWaypointIndex = 0;
        private bool isMoving = false;

        public void Configure(Transform[] pathWaypoints, float moveSpeed)
        {
            waypoints = pathWaypoints;
            speed = moveSpeed;
            isMoving = true;

            if (waypoints != null && waypoints.Length > 0)
            {
                Vector3 startPos = waypoints[0].position;
                startPos.z = 0f; // 怪物在z=0平面
                transform.position = startPos;
            }
        }

        private void Update()
        {
            if (!isMoving || waypoints == null || waypoints.Length == 0)
            {
                return;
            }

            Transform targetWaypoint = waypoints[currentWaypointIndex];
            if (targetWaypoint == null)
            {
                return;
            }

            // 朝当前路径点移动
            Vector3 targetPos = targetWaypoint.position;
            targetPos.z = 0f; // 保持在z=0平面
            Vector3 direction = (targetPos - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;

            // 到达路径点
            if (Vector3.Distance(transform.position, targetPos) < 0.3f)
            {
                currentWaypointIndex++;
                if (currentWaypointIndex >= waypoints.Length)
                {
                    currentWaypointIndex = 0; // 循环
                }
            }
        }
    }
}
