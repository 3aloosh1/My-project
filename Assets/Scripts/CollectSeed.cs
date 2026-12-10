using UnityEngine;
using UnityEngine.SceneManagement;
using Bloomfall.Navigation;

public class CollectSeed : MonoBehaviour
{
    public AudioClip heartSound;
    public bool advanceToNextBuildScene;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;
        collected = true;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
            stats.lives++;

        PlayerStats.Seed = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusicSFX(heartSound);

        if (advanceToNextBuildScene && !MenuNavigation.CompleteChapter(true, true))
        {
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            int nextIndex = currentIndex + 1;
            if (currentIndex >= 0 && nextIndex < SceneManager.sceneCountInBuildSettings)
                SceneManager.LoadScene(nextIndex);
            else
                Debug.LogError("No next enabled scene is registered after " + SceneManager.GetActiveScene().name, this);
        }

        Destroy(gameObject);
    }
}