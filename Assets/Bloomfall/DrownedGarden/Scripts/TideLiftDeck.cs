using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class TideLiftDeck : MonoBehaviour
    {
        public Transform movingRoot;
        private void Reset() => movingRoot = transform.parent;
    }
}
