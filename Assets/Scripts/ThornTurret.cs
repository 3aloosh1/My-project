
using UnityEngine;

public class ThornTurret : MonoBehaviour
{
    [Header("Target")]
    public Transform player;
    public float attackRange = 8f;

    [Header("Attack")]
    public GameObject thornPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    public float projectileSpeed = 8f;

    [Header("Health")]
    public int maxHealth = 100;

    [Header("Animation")]
    public Animator animator;

    [Header("Damage Feedback")]
    public Color hitFlashColor = Color.red;
    public float hitFlashDuration = 0.08f;

    private int currentHealth;
    private float nextAttackTime;
    private bool isDead;

    [Header("Restoration")]
    public Sprite restoredSprite;
   public float restoredScale = 0.02f;
    private SpriteRenderer spriteRenderer;
    private CameraFollow cameraFollow;
    private bool isRestored = false;
    [Header("Friendly Follow")]
    public float followSpeed = 3f;
    public float followDistance = 2f;

    [Header("Friendly Attack")]
    public float friendlyAttackRange = 6f;
    public float friendlyFireRate = 1.5f;
    private float nextFriendlyAttackTime;
    public GameObject friendlyProjectilePrefab;
    void Start()
    {
        currentHealth = maxHealth;
        nextAttackTime = Time.time;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (Camera.main != null)
            cameraFollow = Camera.main.GetComponent<CameraFollow>();
    }

    void Update()
    {
     if (isRestored)
{
    FollowPlayer();

    if (Time.time >= nextFriendlyAttackTime)
    {
        nextFriendlyAttackTime = Time.time + friendlyFireRate;
        FriendlyAttack();
    }

    return;
}
        if (isDead || player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackRange &&
            Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    void Attack()
    {
        nextAttackTime = Time.time + fireRate;

        if (animator != null)
            animator.SetTrigger("Attack");

        Invoke(nameof(Shoot), 0.3f);
    }

    void Shoot()
    {
        if (isDead || player == null ||
            thornPrefab == null || firePoint == null)
            return;

        // Calculate shooting direction
        float direction = player.position.x >= transform.position.x
            ? 1f
            : -1f;

        // Create projectile
        GameObject thorn = Instantiate(
            thornPrefab,
            firePoint.position,
            Quaternion.identity
        );

        // Launch projectile
        ThornProjectile projectile =
            thorn.GetComponent<ThornProjectile>();

        if (projectile != null)
        {
            projectile.Launch(
                new Vector2(direction, 0f),
                projectileSpeed
            );
        }

        // Face the player
        Vector3 scale = transform.localScale;

        scale.x = Mathf.Abs(scale.x) * direction;

        transform.localScale = scale;
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log("Turret Health: " + currentHealth);

        if (spriteRenderer != null)
            StartCoroutine(FlashEffect.Flash(spriteRenderer, hitFlashColor, hitFlashDuration));

        if (currentHealth <= 0)
        {
            Die();
        }
        else if (animator != null)
        {
            animator.SetTrigger("Hit");
        }
    }

 void Die()
{
    isDead = true;

    CancelInvoke();

    if (animator != null)
        animator.SetTrigger("Death");

    if (cameraFollow != null)
        cameraFollow.Shake(0.2f, 0.1f);

   Invoke(nameof(RestoreTurret), 1.8f);
}

void RestoreTurret()
{
    if (restoredSprite == null)
    {
        Debug.LogError("Restored Sprite is missing!");
        return;
    }

    // Stop infected animations
  if (animator != null)
    animator.enabled = true;

    // Change appearance
    if (spriteRenderer != null)
        spriteRenderer.sprite = restoredSprite;
    transform.localScale = new Vector3(restoredScale, restoredScale, 1f);
    isRestored = true;

    Debug.Log("Thorn Turret has been restored!");
}
void FollowPlayer()
{
    if (player == null)
        return;

    float distance = Vector2.Distance(transform.position, player.position);
    if (animator != null)
    animator.SetBool("Walking", distance > followDistance);

    if (distance > followDistance)
    {
        Vector2 targetPosition = new Vector2(
            player.position.x + (transform.position.x < player.position.x ? -followDistance : followDistance),
            transform.position.y
        );

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );
    }
}
void FriendlyAttack()
{
    if (friendlyProjectilePrefab == null || player == null)
        return;

    EnemyController[] enemies = FindObjectsOfType<EnemyController>();

    EnemyController closestEnemy = null;
    float closestDistance = friendlyAttackRange;

    foreach (EnemyController enemy in enemies)
    {
        float distance = Vector2.Distance(
            transform.position,
            enemy.transform.position
        );

        if (distance < closestDistance)
        {
            closestDistance = distance;
            closestEnemy = enemy;
        }
    }

    if (closestEnemy == null)
    return;

if (animator != null)
    animator.SetTrigger("Attack");

    Vector2 direction = (
        closestEnemy.transform.position - transform.position
    ).normalized;

    GameObject bullet = Instantiate(
        friendlyProjectilePrefab,
        transform.position,
        Quaternion.identity
    );

    PlayerProjectile projectile = bullet.GetComponent<PlayerProjectile>();

    if (projectile != null)
        projectile.Launch(direction);
}
}
