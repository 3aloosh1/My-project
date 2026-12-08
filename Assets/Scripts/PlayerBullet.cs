using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public float speed;
    public int damage;
    public ABShooting player;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private float timer = 0;
    private float lifeTime = 2;

    void Start()
    {
        player = FindObjectOfType<ABShooting>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        if (sr != null && player != null && player.sr != null)
            sr.flipX = player.sr.flipX;
    }

    void Update()
    {
        if (sr != null)
        {
            float direction = sr.flipX ? -1f : 1f;
            if (rb != null)
                rb.velocity = new Vector2(direction * speed, rb.velocity.y);
            else
                transform.position += Vector3.right * direction * speed * Time.deltaTime;
        }

        timer += Time.deltaTime;
        if (timer >= lifeTime)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        StormBird stormBird = other.GetComponentInParent<StormBird>();
        if (stormBird != null)
        {
            stormBird.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        EnemyController enemy = other.GetComponentInParent<EnemyController>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        SentinelMob sentinel = other.GetComponentInParent<SentinelMob>();
        if (sentinel != null)
        {
            sentinel.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Wall"))
            Destroy(gameObject);
    }
}
