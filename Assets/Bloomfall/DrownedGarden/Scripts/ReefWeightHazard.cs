using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class ReefWeightHazard : MonoBehaviour
    {
        private GardenLevel level;
        private void Awake() => level = FindObjectOfType<GardenLevel>();
        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.CompareTag("Player") && level && !level.IsRestored)
                level.Hurt();
        }
    }
}
