
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public float invincibleTime = 1f;
    public float restartDelay = 1.5f;
    public float fallDeathY = -15f;

    public HealthBar healthBar;

    private int health;
    private bool dead;
    private float invincibleUntil;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector3 initialPosition;

    public int Health
    {
        get { return health; }
    }

    void Awake()
    {
        health = maxHealth;
        initialPosition = transform.position;

        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        UpdateHealthBar();
    }

    void Update()
    {
        if (!dead && transform.position.y < fallDeathY)
        {
            Die();
        }
    }

    public void TakeDamage(int amount)
    {
        Debug.Log("Player Took Damage!");

        if (dead || amount <= 0 || Time.time < invincibleUntil)
            return;

        health -= amount;
        health = Mathf.Clamp(health, 0, maxHealth);

        invincibleUntil = Time.time + invincibleTime;

        UpdateHealthBar();

        Debug.Log("Current Health = " + health);

        if (health <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(Blink());
        }
    }

    public void Kill()
    {
        if (dead)
            return;

        health = 0;
        Die();
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.UpdateHealth(health, maxHealth);
        }
        else
        {
            Debug.LogWarning("Health Bar is not assigned!");
        }
    }

    IEnumerator Blink()
    {
        float end = invincibleUntil;

        while (Time.time < end && !dead)
        {
            if (sr != null)
                sr.enabled = !sr.enabled;

            yield return new WaitForSeconds(0.1f);
        }

        if (sr != null)
            sr.enabled = true;
    }

    void Die()
    {
        if (dead) return;

        dead = true;
        health = 0;

        UpdateHealthBar();

        PlayerController pc = GetComponent<PlayerController>();

        if (pc != null)
            pc.enabled = false;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        if (sr != null)
            sr.enabled = true;

        if (anim != null && anim.isActiveAndEnabled)
            anim.SetTrigger("Die");

        PlayerStats stats = GetComponent<PlayerStats>();
        if (stats != null)
            stats.lives--;

        if (stats != null && stats.lives < 0)
            stats.lives = 0;

        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(restartDelay);

        PlayerStats stats = GetComponent<PlayerStats>();
        if (stats != null && stats.lives <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        transform.position = Checkpoint.HasCheckpoint
            ? Checkpoint.Position
            : initialPosition;

        health = maxHealth;
        if (stats != null)
            stats.health = stats.maxHealth;

        if (rb != null)
        {
            rb.simulated = true;
            rb.velocity = Vector2.zero;
        }

        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null)
            pc.enabled = true;

        dead = false;
        UpdateHealthBar();
    }
}
