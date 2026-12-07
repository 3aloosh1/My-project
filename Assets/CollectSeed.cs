using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;

public class CollectSeed : MonoBehaviour
{
    public AudioClip heartSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            PlayerStats.lives++;
            PlayerStats.Seed = true ;
            AudioManager.Instance.PlayMusicSFX(heartSound);
            Destroy(gameObject);
        }
    }
}
