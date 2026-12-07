using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class GuardianSpawner : MonoBehaviour
    {
        public SeaWitch enemyPrefab;
        public Transform spawnPoint;
        public GardenLevel level;

        public SeaWitch Instance { get; private set; }
        private bool spawnRequested;
        private float readyAt;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && !Instance) spawnRequested = true;
        }

        private void Update()
        {
            if (!spawnRequested || Instance || Time.time < readyAt) return;
            spawnRequested = false;
            Instance = SpawnEnemy();
            level.StartGuardianEncounter(Instance);
        }

        public void ResetEncounter(bool atGuardianCheckpoint)
        {
            if (Instance)
            {
                Instance.gameObject.SetActive(false);
                Destroy(Instance.gameObject);
                Instance = null;
            }
            spawnRequested = atGuardianCheckpoint;
            readyAt = Time.time + .8f;
        }

        public SeaWitch SpawnRestoredGuardian()
        {
            spawnRequested = false;
            if (!Instance) Instance = SpawnEnemy();
            Instance.Restore();
            return Instance;
        }

        private SeaWitch SpawnEnemy() =>
            Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation, spawnPoint);
    }
}
