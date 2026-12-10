using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FrozenCrystalFlower : MonoBehaviour
{
    public string flowerName = "Crystal Flower";
    private SpriteRenderer art;

    void Awake()
    {
        art = GetComponent<SpriteRenderer>();
    }

    public void Collect(FrozenSanctuaryManager manager)
    {
        if (!gameObject.activeInHierarchy || manager.RunEnded) return;
        gameObject.SetActive(false);
        manager.CollectIceFlower(flowerName, art.sprite);
    }
}
