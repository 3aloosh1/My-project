
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public class StormBird : MonoBehaviour
{
    public enum State
    {
        Idle, Flying, Diving, Storm, Grounded, Recovering, Dead
    }

    [Header("Health")]
    public int maxHealth = 10;

    [Header("Flying")]
    public float flySpeed = 6f;
    public float hoverHeight = 2.5f;
    public float patrolRange = 4f;
    public Vector2 flyTimeRange = new Vector2(2f, 4f);

    [Header("Dive")]
    public float telegraphTime = 0.7f;
    public float diveSpeed = 20f;
    public float diveTimeout = 2f;
    public float groundedTime = 4f;

    [Header("Storm attack")]
    public GameObject stormProjectilePrefab;
    public int projectilesPerWave = 5;
    public int waves = 2;
    public float fanSpread = 50f;
    public float projectileSpeed = 8f;
    public float timeBetweenWaves = 0.8f;

    [Header("Damage")]
    public int contactDamage = 1;
    public float contactCooldown = 1f;

    [Header("Events")]
    public UnityEvent onDefeated;

    public State CurrentState { get; private set; } = State.Idle;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Transform player;

    private int health;
    private bool hitSolid;
    private float nextContactTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        health = maxHealth;
    }

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");

        if (p != null)
            player = p.transform;
        else
            Debug.LogError("StormBird: Player not found!");

        StartCoroutine(BossLoop());
    }

    IEnumerator BossLoop()
    {
        yield return new WaitForSeconds(1f);

        while (CurrentState != State.Dead && player != null)
        {
            yield return Fly(Random.Range(
                flyTimeRange.x, flyTimeRange.y));

            if (Random.value < 0.5f)
                yield return Dive();
            else
                yield return StormAttack();
        }
    }

    Vector2 HoverPoint()
    {
        Vector2 p = new Vector2(
            player.position.x + Mathf.Sin(Time.time * 1.3f) * patrolRange,
            player.position.y + hoverHeight);

        Camera cam = Camera.main;

        if (cam != null && cam.orthographic)
        {
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            Vector3 c = cam.transform.position;

            p.x = Mathf.Clamp(
                p.x, c.x - halfW + 1.5f,
                c.x + halfW - 1.5f);

            p.y = Mathf.Min(p.y, c.y + halfH - 1.5f);
        }

        return p;
    }

    void MoveToward(Vector2 target, float speed)
    {
        Vector2 toTarget = target - rb.position;

        rb.velocity = Vector2.ClampMagnitude(
            toTarget * 3f, speed);

        if (Mathf.Abs(rb.velocity.x) > 0.1f && sr != null)
            sr.flipX = rb.velocity.x < 0f;
    }

    IEnumerator Fly(float duration)
    {
        CurrentState = State.Flying;

        float t = 0f;

        while (t < duration)
        {
            MoveToward(HoverPoint(), flySpeed);

            t += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.velocity = Vector2.zero;
    }

    IEnumerator Dive()
    {
        CurrentState = State.Diving;
        rb.velocity = Vector2.zero;

        if (sr != null)
            sr.color = Color.red;

        yield return new WaitForSeconds(telegraphTime);

        Vector2 dir =
            ((Vector2)player.position - rb.position).normalized;

        hitSolid = false;

        float t = 0f;

        while (!hitSolid && t < diveTimeout)
        {
            rb.velocity = dir * diveSpeed;

            t += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.velocity = Vector2.zero;

        if (sr != null)
            sr.color = Color.white;

        if (hitSolid)
            yield return GroundedPhase();

        yield return Recover();
    }

    IEnumerator GroundedPhase()
    {
        CurrentState = State.Grounded;

        if (sr != null)
            sr.color = new Color(1f, 0.85f, 0.4f);

        yield return new WaitForSeconds(groundedTime);

        if (sr != null)
            sr.color = Color.white;
    }

    IEnumerator Recover()
    {
        if (CurrentState == State.Dead)
            yield break;

        CurrentState = State.Recovering;

        float safety = 0f;

        while (Vector2.Distance(
            rb.position, HoverPoint()) > 0.5f
            && safety < 3f)
        {
            MoveToward(HoverPoint(), flySpeed);

            safety += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.velocity = Vector2.zero;
    }

    IEnumerator StormAttack()
    {
        CurrentState = State.Storm;
        rb.velocity = Vector2.zero;

        if (stormProjectilePrefab == null)
        {
            Debug.LogWarning(
                "StormBird: Assign stormProjectilePrefab!");

            yield break;
        }

        for (int w = 0; w < waves; w++)
        {
            for (int i = 0; i < projectilesPerWave; i++)
            {
                float f = projectilesPerWave > 1
                    ? (float)i / (projectilesPerWave - 1)
                    : 0.5f;

                float angle = -90f +
                    Mathf.Lerp(-fanSpread, fanSpread, f);

                Vector2 v = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad),
                    Mathf.Sin(angle * Mathf.Deg2Rad)
                ) * projectileSpeed;

                GameObject proj = Instantiate(
                    stormProjectilePrefab,
                    transform.position,
                    Quaternion.identity
                );

                Rigidbody2D prb =
                    proj.GetComponent<Rigidbody2D>();

                if (prb != null)
                    prb.velocity = v;
            }

            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    // Boss takes damage only while grounded
    public void TakeDamage(int amount)
    {
        if (CurrentState != State.Grounded)
            return;

        if (amount <= 0)
            return;

        health -= amount;
        health = Mathf.Clamp(health, 0, maxHealth);

        Debug.Log("StormBird Health: " + health);

        StartCoroutine(HitFlash());

        if (health <= 0)
            Die();
    }

    IEnumerator HitFlash()
    {
        if (sr == null)
            yield break;

        Color old = sr.color;
        sr.color = Color.white;

        yield return new WaitForSeconds(0.08f);

        if (CurrentState != State.Dead)
            sr.color = old;
    }

    void Die()
    {
        if (CurrentState == State.Dead)
            return;

        StopAllCoroutines();

        CurrentState = State.Dead;
        rb.velocity = Vector2.zero;
        rb.gravityScale = 1f;

        onDefeated?.Invoke();

        Destroy(gameObject, 1.5f);
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("Player"))
        {
            DamagePlayer(c.gameObject);
        }
        else if (CurrentState == State.Diving)
        {
            hitSolid = true;
        }
    }

    void OnCollisionStay2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("Player"))
            DamagePlayer(c.gameObject);
    }

    void DamagePlayer(GameObject p)
    {
        if (CurrentState == State.Dead ||
            Time.time < nextContactTime)
            return;

        nextContactTime = Time.time + contactCooldown;

        PlayerHealth ph = p.GetComponent<PlayerHealth>();

        if (ph != null)
        {
            ph.TakeDamage(contactDamage);
        }
        else
        {
            Debug.LogWarning(
                "PlayerHealth component is missing!");
        }
    }
}
