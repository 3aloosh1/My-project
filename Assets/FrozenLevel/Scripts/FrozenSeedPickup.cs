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

   
    void HideCollectedSeed()
    {
        gameObject.SetActive(false);
        var manager = FrozenSanctuaryManager.Instance;
        if (manager) Bloomfall.Navigation.MenuNavigation.CompleteChapter(manager.seedCollected, manager.guardianRestored);
    }
}
