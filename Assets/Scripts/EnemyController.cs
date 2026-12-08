using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
 public float maxSpeed = 2;
public int damage = 1;
public SpriteRenderer sr;
public int maxHealth = 30;
private int currentHealth;
public Color hitFlashColor = Color.red;
public float hitFlashDuration = 0.08f;
    // Start is called before the first frame update
    void Start()
    {
            sr = GetComponent<SpriteRenderer>();
            currentHealth = maxHealth;

    }
public void Flip()
{
    if (sr != null)
        sr.flipX = !sr.flipX;
}
void OnTriggerEnter2D(Collider2D other)
{
    if (other.tag == "Player")
    {
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null)
            playerHealth.TakeDamage(damage);
        else
        {
            PlayerStats stats = other.GetComponent<PlayerStats>();
            if (stats != null)
                stats.TakeDamage(damage);
        }
        Flip();
    }
    else if (other.tag == "Wall")
    {
        Flip();
    }
}
    void Update()
    {
        
    }
    public void TakeDamage(int damageAmount)
{
    if (damageAmount <= 0)
        return;

    currentHealth -= damageAmount;

    Debug.Log("Enemy Health: " + currentHealth);

    if (sr != null)
        StartCoroutine(FlashEffect.Flash(sr, hitFlashColor, hitFlashDuration));

    if (currentHealth <= 0)
    {
        Destroy(gameObject);
    }
}
}
