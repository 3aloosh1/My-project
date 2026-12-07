using UnityEngine;

public class FrozenSanctuaryCheckpoint : MonoBehaviour
{
    private FrozenSanctuaryManager manager;

    public void Initialize(FrozenSanctuaryManager owner) { manager = owner; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (manager == null) manager = FrozenSanctuaryManager.Instance;
        if (manager == null || manager.aren == null) return;
        if (other.gameObject == manager.aren || other.transform.root.gameObject == manager.aren)
            manager.SetCheckpoint(transform);
    }
}
