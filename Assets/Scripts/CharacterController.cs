using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
namespace _Game.Scripts {
    public class RandomMovement : MonoBehaviour {
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private float range = 10f;
        [SerializeField] private List<Transform> zonePoints;
        private bool _move;

        public UnityEvent hasReachedDestination = new UnityEvent();

        private void Start() {
            agent = GetComponent<NavMeshAgent>();
            if (zonePoints == null || zonePoints.Count == 0) {
                enabled = false;
                // Debug.LogError("zonePoints:" + zonePoints, gameObject);
            }
        }

        public void SetZonePoints(List<Transform> zonePoints) {
            this.zonePoints = zonePoints;
            enabled = true;
        }

        private void Update() {
            if (_move && agent.remainingDistance <= agent.stoppingDistance) {
                _move = false;
                hasReachedDestination.Invoke();
            }
        }

        public void FindAndStartMoveNextPoint() {
            while (!_move) {
                Transform centrePoint = zonePoints[Random.Range(0, zonePoints.Count)];
                if (RandomPoint(centrePoint.position, range, out var point)) {
                    Debug.DrawRay(point, Vector3.up, Color.blue, 1.0f);
                    agent.SetDestination(point);
                    _move = true;
                }
            }
        }

        private bool RandomPoint(Vector3 center, float range, out Vector3 result) {
            Vector3 randomPoint = center + Random.insideUnitSphere * range;
            if (NavMesh.SamplePosition(randomPoint, out var hit, 1.0f, NavMesh.AllAreas)) {
                result = hit.position;
                return true;
            }
            result = Vector3.zero;
            return false;
        }
    }
}