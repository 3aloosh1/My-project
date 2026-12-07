using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class FrozenSnowlingAnimatorDriver : MonoBehaviour
{
    public Transform target;
    public float wakeDistance = 1450f;
    public float moveSpeed = 800f;
    public float attackRange = 760f;
    public int damage = 1;
    public int health = 2;

    private Animator animator;
    private SpriteRenderer sprite;
    private Rigidbody2D body;
    private bool striking;
    private float nextAttack;
    private bool harmless;

    void Awake()
    {
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        body = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        FrozenSanctuaryManager manager = FrozenSanctuaryManager.Instance;
        if (manager == null || manager.RunEnded || harmless) return;
        Vector2 offset = target.position - transform.position;
        float distance = offset.magnitude;
        if (distance < wakeDistance && Mathf.Abs(offset.x) > 1f)
            sprite.flipX = offset.x < 0f;

        if (distance <= attackRange && Time.time >= nextAttack)
        {
            animator.SetTrigger("Attack");
            striking = true;
            nextAttack = Time.time + 1.4f;
        }

        bool moving = distance < wakeDistance && distance > attackRange && !striking;
        if (moving)
        {
            Vector2 edge = body.position + new Vector2(Mathf.Sign(offset.x) * 175f, -70f);
            moving = Physics2D.Raycast(edge, Vector2.down, 310f, LayerMask.GetMask("FrozenGround")).collider != null;
        }
        animator.SetFloat("Speed", moving ? 1f : 0f);
        body.velocity = new Vector2(moving ? Mathf.Sign(offset.x) * moveSpeed : 0f, body.velocity.y);
    }

    // Called at the contact frame of the Attack clip.
    public void Strike()
    {
        striking = false;
        if (!isActiveAndEnabled || harmless) return;
        if (Vector2.Distance(transform.position, target.position) <= attackRange)
            FrozenSanctuaryManager.Instance.DamagePlayer(damage);
    }

    public bool TakeStaffHit(int amount)
    {
        if (harmless || !enabled || health <= 0) return false;
        health = Mathf.Max(0, health - amount);
        return health == 0;
    }

    public void MakeHarmless()
    {
        harmless = true;
        body.velocity = Vector2.zero;
        body.simulated = false;
        animator.ResetTrigger("Attack");
        animator.SetBool("Calm", true);
        animator.SetFloat("Speed", 0f);
    }
}
