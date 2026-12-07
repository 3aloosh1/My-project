using UnityEngine;

// Prefab: SpriteRenderer + Rigidbody2D (Gravity Scale 0) + Collider2D with Is Trigger = on.
public class StormProjectile : MonoBehaviour
{
    public int damage = 1;
    public float lifetime = 4f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<StormBird>() != null) return;
        if (other.GetComponent<StormProjectile>() != null) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null)
                ph.TakeDamage(damage);
            else
            {
                PlayerStats stats = other.GetComponent<PlayerStats>();
                if (stats != null)
                    stats.TakeDamage(damage);
            }
        }

        if (!other.isTrigger)
            Destroy(gameObject);
    }
}
