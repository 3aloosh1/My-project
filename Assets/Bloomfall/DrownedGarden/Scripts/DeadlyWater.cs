using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class DeadlyWater : MonoBehaviour
    {
        public GardenLevel level;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player")) level.Hurt(true);
        }
    }
}
