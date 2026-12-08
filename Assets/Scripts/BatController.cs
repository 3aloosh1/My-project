using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyController))]
public class BatController : MonoBehaviour
{
    [Header("Hover")]
    public float hoverRange = 1.5f;
    public float hoverSpeed = 2f;
    public float flySpeed = 2.5f;

    [Header("Dive Attack")]
    public float detectionRange = 5f;
    public float diveSpeed = 7f;

    private Rigidbody2D rb;
    private Animator animator;
    private Transform player;

    private Vector2 homePosition;
    private bool diving;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        homePosition = transform.position;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
            player = playerObject.transform;
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(transform.position, player.position);
        diving = distance <= detectionRange;

        if (animator != null)
            animator.SetBool("Diving", diving);
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        Vector2 target = diving
            ? (Vector2)player.position
            : homePosition + new Vector2(Mathf.Sin(Time.time * hoverSpeed) * hoverRange, 0f);

        Vector2 toTarget = target - rb.position;
        float speed = diving ? diveSpeed : flySpeed;

        rb.velocity = Vector2.ClampMagnitude(toTarget * 3f, speed);

        Flip(rb.velocity.x);
    }

    void Flip(float moveDirection)
    {
        if (Mathf.Abs(moveDirection) < 0.05f)
            return;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(moveDirection);
        transform.localScale = scale;
    }
}
