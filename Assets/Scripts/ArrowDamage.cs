
using UnityEngine;

public class ArrowDamage : MonoBehaviour
{
    public int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Arrow hit: " + other.name);

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            Debug.Log("Enemy Found!");
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}


