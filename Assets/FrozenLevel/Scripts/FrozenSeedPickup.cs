using UnityEngine;

[RequireComponent(typeof(Animator), typeof(Collider2D))]
public class FrozenSeedPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        FrozenSanctuaryManager manager = FrozenSanctuaryManager.Instance;
        if (manager == null || !other.CompareTag("Player") || !manager.CollectSeed()) return;
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Animator>().SetTrigger("Collected");
    }

    // Called by the collection clip after the pulse finishes.
    void HideCollectedSeed()
    {
        gameObject.SetActive(false);
    }
}
