using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        public AudioSource musicSource;
        public AudioSource effectsSource;

        private void Awake()
        {
            if (Instance && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void PlayMusic(AudioClip clip)
        {
            if (!clip || !musicSource || musicSource.clip == clip) return;
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void PlayEffect(AudioClip clip)
        {
            if (clip && effectsSource) effectsSource.PlayOneShot(clip);
        }
    }
}
