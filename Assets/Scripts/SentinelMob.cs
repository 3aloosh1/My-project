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
    public float meleeRange = 1.2f;
    public float attackCooldown = 1.5f;
    private float nextAttackTime;

    [Header("Health")]
    public int maxHealth = 50;
    private int currentHealth;

    [Header("Damage Feedback")]
    public Color hitFlashColor = Color.red;
    public float hitFlashDuration = 0.08f;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;
    private CameraFollow cameraFollow;

    private Vector2 startPosition;
    private int direction = 1;
    private bool chasing;

    void Start()
    {
        currentHealth = maxHealth;

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        if (Camera.main != null)
            cameraFollow = Camera.main.GetComponent<CameraFollow>();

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

        if (chasing && distance <= meleeRange && Time.time >= nextAttackTime)
        {
            Attack();
        }

        if (animator != null)
            animator.SetBool("Walking", true);
    }

    void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;

        if (animator != null)
            animator.SetTrigger("Attack");

        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats != null)
            stats.TakeDamage(damage);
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

    public void TakeDamage(int damageAmount)
{
    currentHealth -= damageAmount;

    Debug.Log("Sentinel Health: " + currentHealth);

    if (sr != null)
        StartCoroutine(FlashEffect.Flash(sr, hitFlashColor, hitFlashDuration));

    if (currentHealth <= 0)
    {
        Die();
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

    if (cameraFollow != null)
        cameraFollow.Shake(0.2f, 0.1f);

    rb.velocity = Vector2.zero;
    enabled = false;

   Destroy(gameObject, 1.5f);
}
}