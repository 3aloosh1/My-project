using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip overworldMusic;
    public AudioClip caveMusic;
    public AudioClip[] variousSFX;
    public bool musicOnlyInStartingScene;

    private string startingScene;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            if (musicSource != null) musicSource.Stop();
            Destroy(gameObject);
            return;
        }

        Instance = this;
        startingScene = gameObject.scene.path;
        if (musicOnlyInStartingScene)
            SceneManager.activeSceneChanged += OnSceneChanged;
        Bloomfall.Navigation.AudioSettingsManager.Bind(musicSource, sfxSource);
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (Instance == this)
            PlayMusic(overworldMusic);
    }

    public void PlayMusicSFX(AudioClip clip, float volumeScale = 1f)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip, volumeScale);
    }

    public void PlayRandomSFX(params AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;
        PlayMusicSFX(clips[Random.Range(0, clips.Length)]);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    void OnSceneChanged(Scene previous, Scene current)
    {
        if (current.path == startingScene)
        {
            PlayMusic(overworldMusic);
        }
        else
        {
            if (musicSource != null) musicSource.Stop();
            if (sfxSource != null) sfxSource.Stop();
        }
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.activeSceneChanged -= OnSceneChanged;
        Instance = null;
    }
}
