using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    public sealed class PlayerStats : MonoBehaviour
    {
        public const int MaxHealth = 3;
        public int Health { get; private set; } = MaxHealth;
        public int Lives { get; private set; } = 3;
        public float SafeUntil { get; private set; }

        public bool CanTakeDamage => Time.time >= SafeUntil;

        public void TakeDamage()
        {
            if (!CanTakeDamage) return;
            SafeUntil = Time.time + 1.1f;
            Health--;
            if (Health > 0) return;
            Lives = Mathf.Max(0, Lives - 1);
            Health = MaxHealth;
        }

        public void Heal() => Health = Mathf.Min(MaxHealth, Health + 1);
        public void RestoreHealth() => Health = MaxHealth;
        public void RestoreLives() => Lives = 3;
    }
}
