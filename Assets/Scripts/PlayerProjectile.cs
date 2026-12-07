
using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    public int damage = 10;
    public float speed = 12f;
    public float lifetime = 3f;

    private Vector2 direction;

    public void Launch(Vector2 dir)
    {
        direction = dir.normalized;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("BULLET COLLIDED WITH: " + other.name);

        // The Storm Bird is an EnemyController too, so check its boss phase first.
        StormBird stormBird = other.GetComponentInParent<StormBird>();
        if (stormBird != null)
        {
            stormBird.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Check Sentinel Mob
        SentinelMob sentinel = other.GetComponentInParent<SentinelMob>();

        if (sentinel != null)
        {
            Debug.Log("BULLET HIT SENTINEL!");
            sentinel.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Check regular enemy
        EnemyController enemy = other.GetComponentInParent<EnemyController>();

        if (enemy != null)
        {
            Debug.Log("BULLET HIT ENEMY!");
            enemy.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Check Thorn Turret
        ThornTurret turret = other.GetComponentInParent<ThornTurret>();

        if (turret != null)
        {
            Debug.Log("BULLET HIT TURRET!");
            turret.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
