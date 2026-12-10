using UnityEngine;

public class FrozenCollectible : MonoBehaviour
{
    public bool isIceFlower;
    public string flowerName = "Frost Flower";

    public void Reveal()
    {
        gameObject.SetActive(true);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        FrozenSanctuaryManager manager = FrozenSanctuaryManager.Instance;
        if (manager == null || manager.RunEnded || !other.CompareTag("Player")) return;
        gameObject.SetActive(false);
        if (isIceFlower) manager.CollectIceFlower(flowerName, GetComponent<SpriteRenderer>().sprite);
        else manager.CollectSnowflake();
    }
}
