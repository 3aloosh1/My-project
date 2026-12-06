using UnityEngine;

public class SentinelMob : MonoBehaviour
{
    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float patrolDistance = 3f;

    [Header("Detection")]
    public float detectionRange = 6f;

    [Header("Attack")]
    public int damage = 1;
    [Header("Health")]
    public int maxHealth = 50;
    private int currentHealth;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 startPosition;
    private int direction = 1;
    private bool chasing;

    void Start()
    {
        currentHealth = maxHealth;

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        startPosition = transform.position;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        chasing = distance <= detectionRange;

        if (!chasing)
        {
            if (transform.position.x >= startPosition.x + patrolDistance)
                direction = -1;

            if (transform.position.x <= startPosition.x - patrolDistance)
                direction = 1;
        }

        if (animator != null)
            animator.SetBool("Walking", true);
    }

    void FixedUpdate()
    {
        if (chasing && player != null)
        {
            float moveDirection = Mathf.Sign(player.position.x - transform.position.x);
            rb.velocity = new Vector2(moveDirection * chaseSpeed, rb.velocity.y);
            Flip(moveDirection);
        }
        else
        {
            rb.velocity = new Vector2(direction * patrolSpeed, rb.velocity.y);
            Flip(direction);
        }
    }

    void Flip(float moveDirection)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(moveDirection);
        transform.localScale = scale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerStats stats = collision.gameObject.GetComponent<PlayerStats>();

            if (stats != null)
                stats.TakeDamage(damage);
        }
    }
    public void TakeDamage(int damageAmount)
{
    currentHealth -= damageAmount;

    Debug.Log("Sentinel Health: " + currentHealth);

    if (currentHealth <= 0)
    {
        Destroy(gameObject);
    }
}
private void Die()
{
    Debug.Log("SENTINEL DEATH FUNCTION CALLED!");
    Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

foreach (Collider2D col in colliders)
{
    col.enabled = false;
}

    if (animator != null)
    {
        animator.SetTrigger("Death");
    }

    rb.velocity = Vector2.zero;
    enabled = false;

   Destroy(gameObject, 1.5f);
}
}