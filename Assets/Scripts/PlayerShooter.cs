using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public KeyCode shootKey = KeyCode.UpArrow;
    public float fireRate = 0.25f;

    private float nextShotTime;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (firePoint == null)
        {
            firePoint = transform.Find("ShootingPoint");
            if (firePoint == null)
                firePoint = transform.Find("FirePoint");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(shootKey) && Time.time >= nextShotTime)
        {
            Shoot();
            nextShotTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
        {
            Debug.LogWarning("PlayerShooter needs a bullet prefab and a fire point.");
            return;
        }

        float direction = spriteRenderer != null && spriteRenderer.flipX ? -1f : 1f;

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
