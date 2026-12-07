
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 1;

    public void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log("Enemy Health: " + health);

        if (health <= 0)
        {
            Debug.Log("Enemy Died!");
            Destroy(gameObject);
        }
    }
}
