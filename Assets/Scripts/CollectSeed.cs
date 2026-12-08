using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CollectSeed : MonoBehaviour
{
    public AudioClip heartSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            PlayerStats stats = other.GetComponent<PlayerStats>();
            if (stats != null)
                stats.lives++;

            PlayerStats.Seed = true;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayMusicSFX(heartSound);

            Destroy(gameObject);
        }
    }
}
