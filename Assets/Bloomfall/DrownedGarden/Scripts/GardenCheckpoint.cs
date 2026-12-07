using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class GardenCheckpoint : MonoBehaviour
    {
        public GardenLevel level;
        public int index;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player")) level.SetCheckpoint(index);
        }
    }
}
