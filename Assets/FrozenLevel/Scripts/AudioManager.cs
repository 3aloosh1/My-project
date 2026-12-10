using UnityEngine;

namespace Bloomfall.Frozen
{
    [DisallowMultipleComponent]
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        public AudioSource musicSource;
        public AudioSource sfxSource;
        public AudioClip overworldMusic;
        public AudioClip caveMusic;
        public AudioClip[] variousSFX;
        public bool musicOnlyInStartingScene;

        private void Awake()
        {
            if (Instance && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            if (!musicSource || !overworldMusic) return;
            musicSource.loop = true;
            if (musicSource.clip != overworldMusic) musicSource.clip = overworldMusic;
            if (!musicSource.isPlaying) musicSource.Play();
        }

        public void PlayMusicSFX(AudioClip clip)
        {
            if (clip && sfxSource) sfxSource.PlayOneShot(clip);
        }

        public void PlayRandomSFX(params AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0) return;
            int start = Random.Range(0, clips.Length);
            for (int i = 0; i < clips.Length; i++)
            {
                AudioClip clip = clips[(start + i) % clips.Length];
                if (!clip) continue;
                PlayMusicSFX(clip);
                return;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}