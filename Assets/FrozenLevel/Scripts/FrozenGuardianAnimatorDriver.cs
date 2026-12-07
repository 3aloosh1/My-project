using UnityEngine;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer), typeof(Rigidbody2D))]
public class FrozenGuardianAnimatorDriver : MonoBehaviour
{
    public Transform target;
    public FrozenStaffProjectile projectilePrefab;
    public Sprite snowballSprite;
    public float attackRange = 5400f;
    public float attackInterval = 2.8f;

    public float chaseSpeed = 1175f;
    public float stopDistance = 1520f;
    public Vector2 arenaLimits = new Vector2(25000f, 34400f);

    private Animator animator;
    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private float nextAttack;
    private bool lastAttackWasBreath;

    void Awake()
    {
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        body = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        FrozenSanctuaryManager manager = FrozenSanctuaryManager.Instance;
        if (manager == null || manager.RunEnded) return;
        Vector2 offset = target.position - transform.position;
        if (Mathf.Abs(offset.x) > 25f) sprite.flipX = offset.x > 0f;
        if (offset.magnitude > attackRange || Time.time < nextAttack) return;
        bool breathe = offset.magnitude < 3300f && !lastAttackWasBreath;
        lastAttackWasBreath = breathe;
        animator.SetTrigger(breathe ? "Breath" : "Snowball");
        nextAttack = Time.time + attackInterval;
    }

    void FixedUpdate()
    {
        FrozenSanctuaryManager manager = FrozenSanctuaryManager.Instance;
        if (manager == null || manager.RunEnded || manager.guardianRestored || target.position.x < arenaLimits.x - 850f) return;
        Vector2 delta = (Vector2)target.position - body.position;
        if (Mathf.Abs(delta.x) <= stopDistance) return;
        float intended = target.position.x - Mathf.Sign(delta.x) * stopDistance;
        float goal = Mathf.Clamp(intended, arenaLimits.x, arenaLimits.y);
        body.MovePosition(new Vector2(Mathf.MoveTowards(body.position.x, goal, chaseSpeed * Time.fixedDeltaTime), body.position.y));
    }

    // Called by the throwing frame of the Snowball clip.
    public void ReleaseSnowball()
    {
        if (CanAttack()) LaunchSnow((target.position - transform.position).normalized, 4250f, 1.2f);
    }

    // Called by the exhale frame of the Ice Breath clip.
    public void ReleaseIceBreath()
    {
        if (!CanAttack()) return;
        Vector2 facing = sprite.flipX ? Vector2.right : Vector2.left;
        for (int angle = -16; angle <= 16; angle += 16)
        {
            Vector2 heading = Quaternion.Euler(0f, 0f, angle) * facing;
            LaunchSnow(heading, 3250f, 0.72f);
        }
    }

    bool CanAttack()
    {
        FrozenSanctuaryManager manager = FrozenSanctuaryManager.Instance;
        return isActiveAndEnabled && manager != null && !manager.RunEnded && !manager.guardianRestored;
    }

    void LaunchSnow(Vector2 direction, float speed, float lifetime)
    {
        Vector3 launchPoint = transform.position + new Vector3(direction.x * 420f, direction.y * 185f, 0f);
        FrozenStaffProjectile shot = Instantiate(projectilePrefab, launchPoint, Quaternion.identity);
        shot.transform.localScale = new Vector3(28f, 28f, 1f);
        SpriteRenderer shotSprite = shot.GetComponent<SpriteRenderer>();
        shotSprite.sprite = snowballSprite;
        shotSprite.color = new Color(0.76f, 0.93f, 1f);
        shot.lifetime = lifetime;
        shot.Launch(direction, gameObject, 1, speed);
    }
}
