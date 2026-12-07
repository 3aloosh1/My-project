using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CollectSeed : MonoBehaviour
{
    public AudioClip heartSound;
    [SerializeField] private Bloomfall.Navigation.BloomfallLevelEvents levelEvents = null;

    private void OnTriggerEnter2D(Collider2D other)
    {
        var pickup = GetComponent<Collider2D>();
        if (!other.CompareTag("Player") || !pickup.enabled) return;
        if (!other.TryGetComponent(out PlayerStats stats))
            stats = other.GetComponentInParent<PlayerStats>();
        if (!stats) return;

        pickup.enabled = false;
        stats.lives++;
      
        if (levelEvents) levelEvents.RecordSeedCollected();
        if (AudioManager.Instance) AudioManager.Instance.PlayMusicSFX(heartSound);
        Destroy(gameObject);
    }
}
