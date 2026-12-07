using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    public abstract class EnemyController : MonoBehaviour
    {
        public int maxHealth = 2;
        public int Health { get; protected set; }
        public bool Defeated => Health <= 0;

        public abstract bool Hit();
    }
}
