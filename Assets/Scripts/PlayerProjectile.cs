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
    EnemyController enemy = other.GetComponentInParent<EnemyController>();

    if (enemy != null)
    {
        enemy.TakeDamage(damage);
        Destroy(gameObject);
        return;
    }

    ThornTurret turret = other.GetComponentInParent<ThornTurret>();

    if (turret != null)
    {
        turret.TakeDamage(damage);
        Destroy(gameObject);
    }
}
}