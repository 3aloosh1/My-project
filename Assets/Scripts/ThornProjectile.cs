
using UnityEngine;

public class ThornProjectile : MonoBehaviour
{
    public int damage = 1;
    public float lifetime = 4f;

    private Vector2 direction;
    private float speed;

    public void Launch(Vector2 dir, float projectileSpeed)
    {
        direction = dir.normalized;
        speed = projectileSpeed;

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(
            direction * speed * Time.deltaTime,
            Space.World
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);
            else
            {
                PlayerStats playerStats = other.GetComponent<PlayerStats>();
                if (playerStats != null)
                    playerStats.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}
