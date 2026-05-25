using UnityEngine;
using UnityEngine.AI;

namespace DeliveryKing3D
{
    /// <summary>
    /// NavMeshAgent 래퍼 — 배달 차량의 이동·도착 관리.
    /// 1학기 A* 의 DeliveryRider 와 같은 역할이지만, 격자 대신 NavMesh 사용.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class DeliveryVehicle : MonoBehaviour
    {
        [Header("이동 설정")]
        [SerializeField] private float defaultSpeed = 6f;
        [SerializeField] private float arrivalThreshold = 1f;

        private NavMeshAgent agent;
        public bool IsMoving => agent != null && agent.hasPath && agent.remainingDistance > arrivalThreshold;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.speed = defaultSpeed;
            agent.angularSpeed = 360f;
            agent.acceleration = 12f;
            agent.stoppingDistance = arrivalThreshold;
            agent.autoBraking = true;
        }

        /// <summary>지정 위치로 이동 시작 — NavMesh 위 가장 가까운 점으로 보정.</summary>
        public bool MoveTo(Vector3 worldPos)
        {
            if (NavMesh.SamplePosition(worldPos, out var hit, 5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
                Debug.Log($"<color=#9CDCFE>[Vehicle] 🛵 목적지 설정: {hit.position}</color>");
                return true;
            }
            Debug.LogWarning($"[Vehicle] NavMesh 위에 도달 가능한 점이 없음: {worldPos}");
            return false;
        }

        /// <summary>현재 경로 정보 (디버그·시각화용).</summary>
        public Vector3[] CurrentPath => agent.hasPath ? agent.path.corners : System.Array.Empty<Vector3>();
    }
}
