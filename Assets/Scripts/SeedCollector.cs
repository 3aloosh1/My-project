using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Bloomfall.Navigation;
using TMPro;

public class SeedCollector : MonoBehaviour
{
    public static int Count = 0;

    [Header("Goal")]
    public int seedsRequired = 1;

    [Header("UI")]
    public TextMeshProUGUI seedUI;
    public string uiFormat = "Seeds: {0}/{1}";

    [Header("Scene Progression")]
    public bool advanceToNextBuildScene;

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
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Seed"))
        {
            Count++;
            UpdateUI();
            if (seedUI != null)
                StartCoroutine(FlashSeedCounter());

            onSeedCollected?.Invoke();

            if (!allCollected && Count >= seedsRequired)
            {
                allCollected = true;
                onAllSeedsCollected?.Invoke();
                if (advanceToNextBuildScene)
                {
                    string nextScene = null;
                    string activePath = SceneManager.GetActiveScene().path;
                    if (activePath == "Assets/Scenes/SampleScene.unity")
                        nextScene = "Assets/Bloomfall/CityToSky/JourneyToSkyGarden.unity";
                    else if (activePath == "Assets/Scenes/SKY GARDEN.unity")
                        nextScene = "Assets/Bloomfall/Finale/BloomfallRestored.unity";

                    if (!MenuNavigation.CompleteChapter(true, true, nextScene))
                        AdvanceToNextBuildScene();
                }
            }

            Destroy(other.gameObject);
        }
    }

    private void AdvanceToNextBuildScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        if (currentIndex >= 0 && nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            Debug.LogError("No next enabled scene is registered after " + SceneManager.GetActiveScene().name, this);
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
        // Some scenes update their seed icon through onSeedCollected instead of a TMP counter.
        if (seedUI == null) return;
        seedUI.text = string.Format(uiFormat, Count, seedsRequired);
    }
}