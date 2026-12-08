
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
    public static bool Seed = false;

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

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        if (Camera.main != null)
            cameraFollow = Camera.main.GetComponent<CameraFollow>();

        if (HealthBar != null)
            HealthBar.fillAmount = (float)health / maxHealth;
    }

    void Update()
    {
        if (isImmune == true)
        {
            SpriteFlicker();
            immunityTime += Time.deltaTime;

            if (immunityTime >= immunityDuration)
            {
                isImmune = false;

                if (sr != null)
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
        if (sr == null)
            return;

        if (flickerTime < flickerDuration)
        {
            flickerTime += Time.deltaTime;
        }
        else
        {
            sr.enabled = !sr.enabled;
            flickerTime = 0f;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isImmune)
            return;

        health -= damage;

        if (health < 0)
            health = 0;

        if (HealthBar != null && maxHealth > 0)
            HealthBar.fillAmount = (float)health / maxHealth;

        if (sr != null)
            StartCoroutine(FlashEffect.Flash(sr, hitFlashColor, hitFlashDuration));

        if (cameraFollow != null)
            cameraFollow.Shake(hitShakeDuration, hitShakeMagnitude);

        if (health == 0)
        {
            if (lives > 0)
            {
                LevelManager levelManager = FindObjectOfType<LevelManager>();

                if (levelManager != null)
                    levelManager.RespawnPlayer();
                else
                    Debug.LogWarning("LevelManager was not found!");

                health = maxHealth;

                if (HealthBar != null && maxHealth > 0)
                    HealthBar.fillAmount = (float)health / maxHealth;

                lives--;
            }
            else
            {
                Debug.Log("Gameover");
                Destroy(gameObject);
            }
        }

        Debug.Log("Player Health: " + health);
        Debug.Log("Player lives: " + lives);

        isImmune = true;
        immunityTime = 0f;
    }
}
