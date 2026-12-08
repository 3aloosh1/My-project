using UnityEngine;

public class SeedIconUI : MonoBehaviour
{
    public GameObject seedIcon;

    void Start()
    {
        if (seedIcon != null)
            seedIcon.SetActive(false);
    }

    public void ShowCollected()
    {
        if (seedIcon != null)
            seedIcon.SetActive(true);
    }
}
