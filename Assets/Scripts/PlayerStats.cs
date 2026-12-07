using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
public int health = 3;
public int maxHealth = 3;
public int lives = 3;
public static int score = 0;
public static bool Seed = false ;
public TextMeshProUGUI scoreUI;
public Image HealthBar;
private float flickerTime = 0f;
public float flickerDuration = 0.1f;

private SpriteRenderer sr;
private CameraFollow cameraFollow;

public bool isImmune = false;
private float immunityTime = 0f;
public float immunityDuration = 1.5f;

[Header("Damage Feedback")]
public Color hitFlashColor = Color.red;
public float hitFlashDuration = 0.08f;
public float hitShakeDuration = 0.15f;
public float hitShakeMagnitude = 0.15f;

    // Start is called before the first frame update
    void Start()
    {


    sr = GetComponent<SpriteRenderer>();
    if (Camera.main != null)
        cameraFollow = Camera.main.GetComponent<CameraFollow>();

    }

    // Update is called once per frame
    void Update()
    {
        if (isImmune == true)
    {
        SpriteFlicker();
        immunityTime = immunityTime + Time.deltaTime;

        if (immunityTime >= immunityDuration)
        {
            isImmune = false;
            sr.enabled = true;
        }
    }
    if (scoreUI != null)
{
    scoreUI.text = " " + score;
}
    }
    void SpriteFlicker()
{
    if (flickerTime < flickerDuration)
    {
        flickerTime = flickerTime + Time.deltaTime;
    }
    else if (flickerTime >= flickerDuration)
    {
        sr.enabled = !(sr.enabled);
        flickerTime = 0;
    }
}
public void TakeDamage(int damage)
{
    if (isImmune == false)
    {
        health = health - damage;
        if (health < 0)
            health = 0;
        if (HealthBar != null)
            HealthBar.fillAmount = this.health/3f;

        if (sr != null)
            StartCoroutine(FlashEffect.Flash(sr, hitFlashColor, hitFlashDuration));
        if (cameraFollow != null)
            cameraFollow.Shake(hitShakeDuration, hitShakeMagnitude);

        if (lives > 0 && health == 0)
        {
            FindObjectOfType<LevelManager>().RespawnPlayer();
            health = 3;
            if (HealthBar != null)
                HealthBar.fillAmount = this.health/3f;
            lives--;
        }
        else if (lives == 0 && health == 0)
        {
            Debug.Log("Gameover");
            Destroy(this.gameObject);
        }

        Debug.Log("Player Health:" + health.ToString());
        Debug.Log("Player lives: " + lives.ToString());
    }

    isImmune = true;
    immunityTime = 0f;
}
}
