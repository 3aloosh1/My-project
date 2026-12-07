using UnityEngine;
using System.Collections;

public class PlayerDeath : MonoBehaviour
{
    public Transform startPosition;
    public float respawnDelay = 1f;

    private bool isDead = false;
    private Rigidbody2D rb;
    private Collider2D[] colliders;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        colliders = GetComponents<Collider2D>();
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        foreach (Collider2D col in colliders)
            col.enabled = false;

        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay);

        if (Checkpoint.HasCheckpoint)
        {
            transform.position = Checkpoint.Position;
        }
        else if (startPosition != null)
        {
            transform.position = startPosition.position;
        }

        if (rb != null)
        {
            rb.simulated = true;
            rb.velocity = Vector2.zero;
        }

        foreach (Collider2D col in colliders)
            col.enabled = true;

        isDead = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") ||
            other.CompareTag("DeadZone"))
        {
            PlayerHealth playerHealth = GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.Kill();
            else
                Die();
        }
    }
}
