
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class FrozenSanctuaryGameplay : MonoBehaviour
{
    public float moveSpeed = 3950f;
    public float runSpeed = 4850f;
    public float jumpForce = 3910f;
    public float groundCheckRadius = 45f;
    public float jumpReleaseGravity = 1.55f;
    public float groundAcceleration = 65000f;
    public float groundBraking = 72000f;
    public float airAcceleration = 40500f;
    public float airSpeedMultiplier = 0.55f;

    public LayerMask groundLayer;
    public Animator animator;
    public FrozenDialogueManager dialogueManager;

    public KeyCode attackKey = KeyCode.K;
    public KeyCode meltKey = KeyCode.E;

    public float meltRange = 2500f;
    public int attackDamage = 1;
    public FrozenStaffProjectile projectilePrefab;
    public Transform firePoint;
    public FrozenCrystalFlower[] crystalFlowers;
    public float flowerRange = 1750f;
    public float guardianStrikeRange = 2900f;

    private Rigidbody2D body;
    private float baseGravity;
    private bool jumpHeld;
    private Collider2D feet;
    private SpriteRenderer sprite;
    private float horizontal;
    private bool running;
    private float jumpUntil = -1f;
    private float minimumAscentUntil;
    private float groundedUntil = -1f;
    private float moveVelocity;

    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[8];

    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int Grounded = Animator.StringToHash("Grounded");
    private static readonly int VerticalSpeed = Animator.StringToHash("Height");
    private static readonly int Attack = Animator.StringToHash("Attack");

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        baseGravity = body.gravityScale;
        feet = GetComponent<Collider2D>();
        sprite = animator.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Time.timeScale <= 0) return;

        if (dialogueManager != null && dialogueManager.IsOpen)
        {
            horizontal = 0f;
            jumpUntil = groundedUntil = -1f;
            animator.SetFloat(Speed, 0f);
            return;
        }

        horizontal = Input.GetAxisRaw("Horizontal");

        running = Input.GetKey(KeyCode.LeftShift) ||
                  Input.GetKey(KeyCode.RightShift);

        if (horizontal != 0f)
            sprite.flipX = horizontal < 0f;

        jumpHeld = Input.GetKey(KeyCode.Space);

        if (Input.GetKeyDown(KeyCode.Space))
            jumpUntil = Time.time + 0.14f;

        if (Input.GetKeyDown(attackKey))
        {
            animator.SetTrigger(Attack);
            FireStaff();
        }

        if (Input.GetKeyDown(meltKey) && !CollectFlowerNearAren())
            MeltBarrierInFront();
    }

    void FixedUpdate()
    {
        if (dialogueManager != null && dialogueManager.IsOpen) return;

        var filter = new ContactFilter2D { useTriggers = false };
        filter.SetLayerMask(groundLayer);

        int count = feet.Cast(
            Vector2.down,
            filter,
            groundHits,
            groundCheckRadius
        );

        bool grounded = false;
        float platformVertical = 0f;
        float platformSpeed = 0f;

        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = groundHits[i];

            if (hit.normal.y < 0.5f ||
                !hit.collider.CompareTag("Ground"))
                continue;

            Vector2 platformVelocity =
                hit.rigidbody != null
                    ? hit.rigidbody.velocity
                    : Vector2.zero;

            grounded =
                body.velocity.y - platformVelocity.y <= 100f;

            if (grounded)
            {
                platformSpeed = platformVelocity.x;
                platformVertical = platformVelocity.y;
            }

            break;
        }

        if (grounded)
            groundedUntil = Time.time + 0.1f;

        float vertical = grounded
            ? Mathf.Min(body.velocity.y, platformVertical)
            : body.velocity.y;

        if (Time.time <= jumpUntil &&
            Time.time <= groundedUntil)
        {
            vertical = jumpForce;
            minimumAscentUntil = Time.time + 0.18f;
            jumpUntil = groundedUntil = -1f;
            grounded = false;
        }

        
        float desired = horizontal *
                        (running ? runSpeed : moveSpeed);

    
        if (!grounded)
        {
            desired *= airSpeedMultiplier;
        }

        float acceleration = grounded
            ? (horizontal == 0f
                ? groundBraking
                : groundAcceleration)
            : airAcceleration;

        moveVelocity = Mathf.MoveTowards(
            moveVelocity,
            desired,
            acceleration * Time.fixedDeltaTime
        );

        
        if (!grounded)
        {
            moveVelocity = Mathf.Clamp(
                moveVelocity,
                -runSpeed * airSpeedMultiplier,
                runSpeed * airSpeedMultiplier
            );
        }

        
        body.gravityScale =
            !grounded &&
            vertical > 0f &&
            !jumpHeld &&
            Time.time >= minimumAscentUntil
                ? baseGravity * jumpReleaseGravity
                : baseGravity;

        float horizontalVelocity =
            StopAtGuardian(moveVelocity + platformSpeed, vertical);

        body.velocity = new Vector2(
            horizontalVelocity,
            vertical
        );

        animator.SetFloat(
            Speed,
            Mathf.Abs(moveVelocity) / runSpeed
        );

        animator.SetFloat(
            VerticalSpeed,
            Mathf.Clamp(vertical / 800f, -1f, 1f)
        );

        animator.SetBool(Grounded, grounded);
    }

    float StopAtGuardian(
        float horizontalVelocity,
        float verticalVelocity)
    {
        FrozenSanctuaryManager manager =
            FrozenSanctuaryManager.Instance;

        if (horizontalVelocity == 0f ||
            manager == null ||
            manager.guardianRestored ||
            !manager.guardian.TryGetComponent(
                out BoxCollider2D guard) ||
            !guard.enabled)
            return horizontalVelocity;

        Bounds player = feet.bounds;
        Bounds boss = guard.bounds;
        Bounds nextPlayer = player;

        nextPlayer.center += Vector3.up *
            (verticalVelocity * Time.fixedDeltaTime);

        if (Mathf.Max(player.max.y, nextPlayer.max.y) <= boss.min.y ||
            Mathf.Min(player.min.y, nextPlayer.min.y) >= boss.max.y)
            return horizontalVelocity;

        float distance;

        if (horizontalVelocity > 0f &&
            player.center.x < boss.center.x)
        {
            distance = boss.min.x - player.max.x;
        }
        else if (horizontalVelocity < 0f &&
                 player.center.x > boss.center.x)
        {
            distance = player.min.x - boss.max.x;
        }
        else
        {
            return horizontalVelocity;
        }

        float allowedSpeed =
            Mathf.Max(0f, distance - 2f) / Time.fixedDeltaTime;

        return Mathf.Sign(horizontalVelocity) *
               Mathf.Min(Mathf.Abs(horizontalVelocity), allowedSpeed);
    }

    void FireStaff()
    {
        FrozenSanctuaryManager manager =
            FrozenSanctuaryManager.Instance;

        Vector2 origin = body.position +
            Vector2.up * (firePoint.position.y - transform.position.y);

        Vector2 facing =
            sprite.flipX ? Vector2.left : Vector2.right;

        Vector2 heading = facing;
        float bestDistance = 6250f;
        GameObject target = null;

        if (!manager.guardianRestored &&
            manager.guardian.TryGetComponent(
                out BoxCollider2D guardianBox))
        {
            Vector2 offset =
                guardianBox.ClosestPoint(origin) - origin;

            Bounds bounds = guardianBox.bounds;

            float verticalDistance =
                Mathf.Abs(bounds.center.y - body.position.y);

            float horizontalDistance =
                Mathf.Abs(bounds.center.x - body.position.x);

            if (guardianBox.enabled &&
                horizontalDistance <=
                bounds.extents.x + guardianStrikeRange &&
                verticalDistance <= bounds.extents.y + 850f)
            {
                bestDistance = offset.magnitude;

                heading = bestDistance > 1f
                    ? offset / bestDistance
                    : facing;

                if (Mathf.Abs(heading.x) > 0.01f)
                    sprite.flipX = heading.x < 0f;

                manager.HitEnemy(manager.guardian, attackDamage);

                SpawnStaffShot(
                    origin,
                    heading,
                    null,
                    bestDistance,
                    true
                );

                return;
            }
        }

        foreach (GameObject enemy in manager.snowlings)
        {
            AimAt(
                enemy,
                origin,
                facing,
                ref heading,
                ref bestDistance,
                ref target
            );
        }

        if (!manager.guardianRestored)
        {
            AimAt(
                manager.guardian,
                origin,
                facing,
                ref heading,
                ref bestDistance,
                ref target
            );
        }

        SpawnStaffShot(
            origin,
            heading,
            target,
            bestDistance,
            target != null
        );
    }

    void SpawnStaffShot(
        Vector2 origin,
        Vector2 heading,
        GameObject target,
        float distance,
        bool confirmed)
    {
        if (projectilePrefab == null) return;

        FrozenStaffProjectile shot =
            Instantiate(projectilePrefab, origin, Quaternion.identity);

        shot.GetComponent<SpriteRenderer>().flipX = sprite.flipX;

        shot.transform.right =
            sprite.flipX ? -heading : heading;

        shot.Launch(
            heading,
            gameObject,
            attackDamage,
            7800f
        );

        if (confirmed)
            shot.SetConfirmedTarget(target, distance);
    }

    bool CollectFlowerNearAren()
    {
        FrozenCrystalFlower closest = null;
        float nearestDistance = flowerRange * flowerRange;

        foreach (FrozenCrystalFlower flower in crystalFlowers)
        {
            if (flower == null ||
                !flower.gameObject.activeInHierarchy)
                continue;

            float distance =
                ((Vector2)flower.transform.position - body.position)
                .sqrMagnitude;

            if (distance > nearestDistance)
                continue;

            closest = flower;
            nearestDistance = distance;
        }

        if (closest == null) return false;

        animator.SetTrigger(Attack);

        closest.Collect(
            FrozenSanctuaryManager.Instance
        );

        return true;
    }

    void AimAt(
        GameObject enemy,
        Vector2 origin,
        Vector2 facing,
        ref Vector2 heading,
        ref float bestDistance,
        ref GameObject target)
    {
        if (enemy == null ||
            !enemy.activeInHierarchy ||
            !enemy.TryGetComponent(out Collider2D hurtbox) ||
            !hurtbox.enabled ||
            (hurtbox.attachedRigidbody != null &&
             !hurtbox.attachedRigidbody.simulated))
            return;

        Vector2 center = hurtbox.bounds.center;

        float direction = Vector2.Dot(
            center - origin,
            facing
        );

        float verticalMiss =
            Mathf.Abs(hurtbox.ClosestPoint(origin).y - origin.y);

        if (direction < -100f || verticalMiss > 1550f)
            return;

        Vector2 hitPoint = hurtbox.ClosestPoint(origin);
        Vector2 offset = hitPoint - origin;
        float distance = offset.magnitude;

        if (distance >= bestDistance)
            return;

        Vector2 shotDirection = distance > 1f
            ? offset / distance
            : facing;

        var filter = new ContactFilter2D
        {
            useTriggers = false
        };

        int count = Physics2D.Raycast(
            origin,
            shotDirection,
            filter,
            groundHits,
            distance
        );

        for (int i = 0; i < count; i++)
        {
            Collider2D obstruction = groundHits[i].collider;

            if (obstruction.usedByEffector &&
                shotDirection.y > 0f)
                continue;

            if (obstruction != hurtbox &&
                obstruction.attachedRigidbody != body &&
                (obstruction.CompareTag("Ground") ||
                 obstruction.CompareTag("IceBarrier")))
                return;
        }

        target = enemy;
        heading = shotDirection;
        bestDistance = distance;
    }

    public void ResetAfterRespawn()
    {
        horizontal = 0f;
        groundedUntil = jumpUntil = -1f;
        moveVelocity = 0f;

        animator.ResetTrigger(Attack);
        animator.SetFloat(Speed, 0f);
        animator.SetBool(Grounded, true);
        animator.Play("Idle", 0, 0f);
    }

    void MeltBarrierInFront()
    {
        FrozenIceBarrier nearest = null;
        float nearestDistance = meltRange;

        foreach (FrozenIceBarrier barrier
                 in FindObjectsOfType<FrozenIceBarrier>())
        {
            if (barrier.IsMelting) continue;

            Collider2D barrierCollider =
                barrier.GetComponent<Collider2D>();

            Vector2 offset =
                (Vector2)barrier.transform.position - body.position;

            if (Mathf.Abs(offset.y) > 2200f)
                continue;

            float distance = Vector2.Distance(
                barrierCollider.ClosestPoint(body.position),
                body.position
            );

            if (distance > nearestDistance)
                continue;

            nearest = barrier;
            nearestDistance = distance;
        }

        if (nearest == null) return;

        animator.SetTrigger(Attack);
        nearest.Melt();
    }
}
