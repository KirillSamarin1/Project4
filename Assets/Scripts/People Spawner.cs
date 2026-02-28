using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace _Game.Scripts {
    public class PeopleSpawner : MonoBehaviour {
        [SerializeField] private GameObject personePrefab;
        [SerializeField] private int spawnCountOnStart = 10;
        [SerializeField] private int spawnCount = 100;
        [SerializeField] private float spawnTimeout = 1f;
        [SerializeField] private List<Transform> spawnsPoints;
        [SerializeField] private List<Transform> zonePoints;
        [SerializeField] private List<GameObject> peoples;

        public static PeopleSpawner instance;
        private void Start() {
            instance = this;
            int count = 0;
            while (count++ < spawnCountOnStart) {
                SpawnPersone();
            }
            StartCoroutine(SpawnPersoneEnumerator());
        }

        private IEnumerator SpawnPersoneEnumerator() {
            int count = 0;
            while (count++ < spawnCount) {
                yield return new WaitForSeconds(spawnTimeout);
                SpawnPersone();
            }
        }

        private void SpawnPersone() {
            Transform spawnPoint = spawnsPoints[Random.Range(0, spawnsPoints.Count)];
            GameObject personeGameObject = Instantiate(personePrefab, spawnPoint.position, Quaternion.identity, gameObject.transform);
            RandomMovement randomMovement = personeGameObject.GetComponent<RandomMovement>();
            randomMovement.SetZonePoints(zonePoints);
            peoples.Add(personeGameObject);
        }

        public GameObject GetRandomGuestOrNull() {
            if (peoples != null && peoples.Count > 0) {
                return peoples[Random.Range(0, peoples.Count)];
            }
            return null;
        }
    }
}