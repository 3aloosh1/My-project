
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class SeedCollector : MonoBehaviour
{
    public static int Count = 0;

    [Header("Goal")]
    public int seedsRequired = 1;

    [Header("UI")]
    public TextMeshProUGUI seedUI;
    public string uiFormat = "Seeds: {0}/{1}";

    [Header("Events")]
    public UnityEvent onSeedCollected;
    public UnityEvent onAllSeedsCollected;

    private bool allCollected = false;
    private Color defaultSeedUIColor = Color.white;

    void Start()
    {
        if (!CompareTag("Seed"))
            Count = 0;

        if (seedUI != null)
            defaultSeedUIColor = seedUI.color;

        UpdateUI();
        Debug.Log("SeedCollector Started. Count = " + Count);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Seed"))
        {
            Count++;

            Debug.Log("Seed Collected! Count = " + Count);

            UpdateUI();
            if (seedUI != null)
                StartCoroutine(FlashSeedCounter());

            onSeedCollected?.Invoke();

            if (!allCollected && Count >= seedsRequired)
            {
                allCollected = true;

                Debug.Log("All Seeds Collected!");

                onAllSeedsCollected?.Invoke();
            }

            Destroy(other.gameObject);
        }
    }

    IEnumerator FlashSeedCounter()
    {
        seedUI.color = new Color(1f, 0.82f, 0.25f, 1f);
        yield return new WaitForSeconds(0.25f);

        if (seedUI != null)
            seedUI.color = defaultSeedUIColor;
    }

    void UpdateUI()
    {
        if (seedUI != null)
        {
            seedUI.text = string.Format(uiFormat, Count, seedsRequired);
        }
        else
        {
            Debug.LogWarning("Seed UI is NOT assigned in Inspector!");
        }
    }
}
