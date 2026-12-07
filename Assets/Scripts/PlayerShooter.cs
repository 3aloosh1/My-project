using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    void Update()
    {
        if (Time.timeScale > 0 && Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
            return;

        float direction = transform.localScale.x >= 0 ? 1f : -1f;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        PlayerProjectile projectile = bullet.GetComponent<PlayerProjectile>();

        if (projectile != null)
            projectile.Launch(new Vector2(direction, 0f));
    }
}