using System.Collections;
using Bloomfall.Navigation;
using UnityEngine;

public class FrozenSanctuaryManager : MonoBehaviour
{
    public static FrozenSanctuaryManager Instance { get; private set; }

    public GameObject aren;
    public GameObject guardian;
    public GameObject[] snowlings;
    public FrozenSeedPickup seed;
    public FrozenHUDController hud;
    public Transform walkwayCheckpoint;
    public int guardianHealth = 3;
    public int GuardianMaxHealth { get; private set; }
    public int playerHealth = 3;
    public int playerLives = 3;
    public float fallDeathY = -2400f;
    public float respawnProtectionSeconds = 1.5f;
    public int snowflakeScoreValue = 10;
    public int flowerScoreValue = 100;

    [Header("Audio")]
    public AudioClip[] snowflakeSounds;
    public AudioClip flowerSound;
    public AudioClip seedSound;
    public AudioClip checkpointSound;
    public AudioClip hurtSound;

    public int snowflakeCount { get; private set; }
    public int iceFlowerCount { get; private set; }
    public int score { get; private set; }
    public bool guardianRestored { get; private set; }
    public bool seedCollected { get; private set; }
    public bool RunEnded => playerLives == 0 || seedCollected;

    private float previousTranslationSpeed;
    private Vector3 respawnPosition;
    private Rigidbody2D playerBody;
    private float damageProtectionUntil;
    private float spikeProtectionUntil;
    private int maxHealth;
    private Transform currentCheckpoint;

    void Awake()
    {
        Instance = this;
        previousTranslationSpeed = Physics2D.maxTranslationSpeed;
        // Frozen Sanctuary uses large world coordinates. Scope the cap to this level.
        Physics2D.maxTranslationSpeed = Mathf.Max(previousTranslationSpeed, 7000f);
        playerBody = aren.GetComponent<Rigidbody2D>();
        respawnPosition = aren.transform.position;
        maxHealth = playerHealth;
        GuardianMaxHealth = guardianHealth;
    }

    void Start()
    {
        MenuNavigation.RegisterCheckpoint(RestartFromMenu);
    }

    void Update()
    {
        if (RunEnded || Time.timeScale <= 0) return;
        if (walkwayCheckpoint != null && playerBody.position.x >= 24000f && playerBody.position.y >= 2200f)
            SetCheckpoint(walkwayCheckpoint);
        if (playerBody.position.y < fallDeathY) KillPlayerAtHazard();
    }

    public void HitEnemy(GameObject target, int damage)
    {
        if (RunEnded) return;
        if (target == guardian && !guardianRestored)
        {
            guardianHealth = Mathf.Max(0, guardianHealth - damage);
            if (guardianHealth == 0) RestoreGuardian();
        }
        else if (IsSnowling(target) && target.TryGetComponent(out FrozenSnowlingAnimatorDriver snowling))
        {
            if (!snowling.TakeStaffHit(damage)) return;
            snowling.enabled = false;
            StartCoroutine(PlaySnowlingDefeat(target));
        }
    }

    IEnumerator PlaySnowlingDefeat(GameObject enemy)
    {
        Rigidbody2D body = enemy.GetComponent<Rigidbody2D>();
        body.velocity = Vector2.zero;
        body.simulated = false;
        enemy.GetComponent<Animator>().SetTrigger("Defeated");
        yield return new WaitForSeconds(0.7f);
        Destroy(enemy);
    }

    void RestoreGuardian()
    {
        guardianRestored = true;
        guardian.GetComponent<FrozenGuardianAnimatorDriver>().enabled = false;
        foreach (Collider2D shape in guardian.GetComponents<Collider2D>()) shape.enabled = false;
        StartCoroutine(PlayGuardianDefeat());
    }

    IEnumerator PlayGuardianDefeat()
    {
        Animator animation = guardian.GetComponent<Animator>();
        animation.SetTrigger("Defeated");
        yield return new WaitForSeconds(0.65f);

  
        guardian.SetActive(false);
        foreach (GameObject enemy in snowlings)
            if (enemy != null && enemy.GetComponent<FrozenSnowlingAnimatorDriver>().enabled)
                enemy.GetComponent<FrozenSnowlingAnimatorDriver>().MakeHarmless();
        seed.gameObject.SetActive(true);
    }

    public void DamagePlayer(int damage)
    {
        if (RunEnded || Time.time < damageProtectionUntil) return;
        if (playerHealth <= damage)
        {
            KillPlayerAtHazard();
            return;
        }

        playerHealth -= damage;
        Bloomfall.Frozen.AudioManager.Instance?.PlayMusicSFX(hurtSound);
        damageProtectionUntil = Time.time + 0.85f;
    }

    public void KillPlayerAtHazard()
    {
        if (RunEnded || Time.time < spikeProtectionUntil) return;
        playerLives--;
        Bloomfall.Frozen.AudioManager.Instance?.PlayMusicSFX(hurtSound);
        if (playerLives == 0)
        {
            playerHealth = 0;
            aren.SetActive(false);
            hud.ShowEnding("Game over", true);
            return;
        }

        RespawnAtCheckpoint();
    }

    private void RestartFromMenu()
    {
        if (RunEnded) return;
        var player = aren.GetComponent<FrozenSanctuaryGameplay>();
        if (player.dialogueManager) player.dialogueManager.CloseDialogue();
        RespawnAtCheckpoint();
    }

    private void RespawnAtCheckpoint()
    {
        playerHealth = maxHealth;
        spikeProtectionUntil = Time.time + respawnProtectionSeconds;
        damageProtectionUntil = spikeProtectionUntil;
        playerBody.velocity = Vector2.zero;
        playerBody.position = respawnPosition;
        aren.transform.position = respawnPosition;
        aren.GetComponent<FrozenSanctuaryGameplay>().ResetAfterRespawn();
        Physics2D.SyncTransforms();
    }

    public void CollectSnowflake()
    {
        snowflakeCount++;
        score += snowflakeScoreValue;
        Bloomfall.Frozen.AudioManager.Instance?.PlayRandomSFX(snowflakeSounds);
    }

    public void CollectIceFlower(string flowerName = "Frost Flower", Sprite icon = null)
    {
        iceFlowerCount++;
        score += flowerScoreValue;
        Bloomfall.Frozen.AudioManager.Instance?.PlayMusicSFX(flowerSound);
        hud.ShowFlower(flowerName, icon);
    }

    public void SetCheckpoint(Transform point)
    {
        if (RunEnded || (currentCheckpoint != null && point.position.x <= currentCheckpoint.position.x)) return;
        currentCheckpoint = point;
        respawnPosition = point.position;
        Bloomfall.Frozen.AudioManager.Instance?.PlayMusicSFX(checkpointSound);
    }

    public bool CollectSeed()
    {
        if (RunEnded || !guardianRestored) return false;
        seedCollected = true;
        Bloomfall.Frozen.AudioManager.Instance?.PlayMusicSFX(seedSound);
        playerBody.velocity = Vector2.zero;
        FrozenSanctuaryGameplay player = aren.GetComponent<FrozenSanctuaryGameplay>();
        player.ResetAfterRespawn();
        player.enabled = false;
        playerBody.simulated = false;
        if (!MenuNavigation.ManagesGameplay)
            hud.ShowEnding("Ice Seed collected\nFrozen Sanctuary complete", false);
        return true;
    }

    public bool IsSnowling(GameObject candidate)
    {
        return candidate != null && candidate.TryGetComponent(out FrozenSnowlingAnimatorDriver _);
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Physics2D.maxTranslationSpeed = previousTranslationSpeed;
        Instance = null;
    }
}
