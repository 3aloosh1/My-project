using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class GameplaySmokeTests
{
    private List<GameObject> spawned;

    [SetUp]
    public void SetUp()
    {
        spawned = new List<GameObject>();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (GameObject go in spawned)
        {
            if (go != null)
                Object.DestroyImmediate(go);
        }

        foreach (ThornProjectile p in Object.FindObjectsOfType<ThornProjectile>())
        {
            Object.DestroyImmediate(p.gameObject);
        }
    }

    private GameObject Track(GameObject go)
    {
        spawned.Add(go);
        return go;
    }

    private PlayerStats CreatePlayer(int health, int lives)
    {
        GameObject go = Track(new GameObject("TestPlayer"));
        go.AddComponent<SpriteRenderer>();
        PlayerStats stats = go.AddComponent<PlayerStats>();
        stats.health = health;
        stats.lives = lives;
        return stats;
    }

    // Regression test: TakeDamage used to throw a NullReferenceException and
    // silently corrupt health/lives whenever HealthBar wasn't wired up in the Inspector.
    [UnityTest]
    public IEnumerator PlayerStats_TakeDamage_DoesNotThrow_WhenHealthBarUnassigned_AndReducesHealth()
    {
        PlayerStats stats = CreatePlayer(health: 3, lives: 3);
        yield return null; // let Start() run

        Assert.IsNull(stats.HealthBar, "Precondition: HealthBar must be unassigned for this regression test.");

        Assert.DoesNotThrow(() => stats.TakeDamage(1));
        Assert.AreEqual(2, stats.health);
        Assert.IsTrue(stats.isImmune);
    }

    [UnityTest]
    public IEnumerator PlayerStats_TakeDamage_ClampsHealthAtZero_WithoutGoingNegative()
    {
        // lives = 0 so the lethal-hit branch goes to the "Gameover" path (Destroy)
        // rather than RespawnPlayer(), which would need a LevelManager in the scene.
        PlayerStats stats = CreatePlayer(health: 1, lives: 0);
        yield return null;

        stats.TakeDamage(5);

        Assert.AreEqual(0, stats.health);
    }

    [UnityTest]
    public IEnumerator PlayerStats_TakeDamage_GrantsImmunity_BlocksImmediateSecondHit()
    {
        PlayerStats stats = CreatePlayer(health: 3, lives: 3);
        yield return null;

        stats.TakeDamage(1);
        Assert.AreEqual(2, stats.health);

        stats.TakeDamage(1);
        Assert.AreEqual(2, stats.health, "A second hit during the immunity window should not reduce health again.");
    }

    [UnityTest]
    public IEnumerator PlayerStats_TakeDamage_FlashesSpriteThenReverts()
    {
        PlayerStats stats = CreatePlayer(health: 3, lives: 3);
        stats.hitFlashDuration = 0.05f;
        SpriteRenderer sr = stats.GetComponent<SpriteRenderer>();
        yield return null;

        Color original = sr.color;
        stats.TakeDamage(1);

        Assert.AreEqual(stats.hitFlashColor, sr.color, "Sprite should flash immediately on hit.");

        yield return new WaitForSeconds(0.1f);

        Assert.AreEqual(original, sr.color, "Sprite colour should revert after the flash duration.");
    }

    // Regression test: SentinelMob.TakeDamage() used to call Destroy(gameObject) directly
    // instead of Die(), so death animation/collider-disable never ran.
    [UnityTest]
    public IEnumerator SentinelMob_TakeDamage_DisablesSelfAndColliders_WhenHealthReachesZero()
    {
        GameObject go = Track(new GameObject("TestSentinel"));
        go.AddComponent<SpriteRenderer>();
        go.AddComponent<Rigidbody2D>();
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        SentinelMob mob = go.AddComponent<SentinelMob>();
        mob.maxHealth = 10;
        yield return null; // let Start() run

        mob.TakeDamage(999);

        Assert.IsFalse(mob.enabled, "Die() should disable the SentinelMob script.");
        Assert.IsFalse(col.enabled, "Die() should disable colliders so the corpse doesn't keep blocking/hurting.");
    }

    // Regression test: ThornTurret.firePoint was left unassigned in the scene,
    // so Shoot() silently no-opped despite the attack animation playing.
    [UnityTest]
    public IEnumerator ThornTurret_Shoot_DoesNotInstantiateProjectile_WhenFirePointMissing()
    {
        GameObject targetGO = Track(new GameObject("TestTarget"));
        targetGO.transform.position = new Vector3(1f, 0f, 0f);

        GameObject projectilePrefab = Track(new GameObject("TestThorn"));
        projectilePrefab.AddComponent<ThornProjectile>();

        GameObject turretGO = Track(new GameObject("TestTurret"));
        turretGO.AddComponent<SpriteRenderer>();
        ThornTurret turret = turretGO.AddComponent<ThornTurret>();
        turret.player = targetGO.transform;
        turret.attackRange = 10f;
        turret.thornPrefab = projectilePrefab;
        turret.firePoint = null;

        yield return new WaitForSeconds(0.4f); // past Attack()'s 0.3s Invoke(Shoot)

        Assert.IsFalse(SpawnedProjectileExists(projectilePrefab), "No projectile should spawn without a firePoint.");
    }

    [UnityTest]
    public IEnumerator ThornTurret_Shoot_InstantiatesProjectile_WhenFullyConfigured()
    {
        GameObject targetGO = Track(new GameObject("TestTarget"));
        targetGO.transform.position = new Vector3(1f, 0f, 0f);

        GameObject firePointGO = Track(new GameObject("TestFirePoint"));

        GameObject projectilePrefab = Track(new GameObject("TestThorn"));
        projectilePrefab.AddComponent<ThornProjectile>();

        GameObject turretGO = Track(new GameObject("TestTurret"));
        turretGO.AddComponent<SpriteRenderer>();
        ThornTurret turret = turretGO.AddComponent<ThornTurret>();
        turret.player = targetGO.transform;
        turret.attackRange = 10f;
        turret.thornPrefab = projectilePrefab;
        turret.firePoint = firePointGO.transform;

        yield return new WaitForSeconds(0.4f);

        Assert.IsTrue(SpawnedProjectileExists(projectilePrefab), "A projectile should spawn when firePoint and thornPrefab are configured.");
    }

    private static bool SpawnedProjectileExists(GameObject templateToExclude)
    {
        foreach (ThornProjectile p in Object.FindObjectsOfType<ThornProjectile>())
        {
            if (p.gameObject != templateToExclude)
                return true;
        }
        return false;
    }

    [UnityTest]
    public IEnumerator CameraFollow_Shake_ReturnsToBasePosition_AfterDuration()
    {
        GameObject targetGO = Track(new GameObject("TestFollowTarget"));
        targetGO.transform.position = new Vector3(5f, 2f, 0f);

        GameObject camGO = Track(new GameObject("TestCamera"));
        CameraFollow cam = camGO.AddComponent<CameraFollow>();
        cam.target = targetGO.transform;
        cam.CameraSpeed = 100f;
        cam.minX = -100f; cam.maxX = 100f;
        cam.minY = -100f; cam.maxY = 100f;

        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        Vector3 settled = camGO.transform.position;

        cam.Shake(0.1f, 1f);
        yield return null; // one frame into the shake, offset should be applied
        Assert.AreNotEqual(settled, camGO.transform.position, "Camera should be offset while shaking.");

        yield return new WaitForSeconds(0.2f);

        Assert.AreEqual(settled.x, camGO.transform.position.x, 0.01f, "Camera X should return to base position after the shake ends.");
        Assert.AreEqual(settled.y, camGO.transform.position.y, 0.01f, "Camera Y should return to base position after the shake ends.");
    }
}
