using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Bloomfall.DrownedGarden
{
    public sealed class JourneyCutscene : MonoBehaviour
    {
        public Image currentImage, incomingImage;
        public TextMeshProUGUI caption, actionLabel;
        public Sprite[] panels;
        public AudioSource music;
        public string nextScene = "FrozenSanctuary";
        public string returnScene = "DrownedGarden";

        private const float PanelSeconds = 2.1f;
        private const float FadeSeconds = .32f;
        private static readonly string[] Captions =
        {
            "Aren finds a powerful current.",
            "The current carries him upward.",
            "Aren reaches the Frozen Sanctuary."
        };

        private float elapsed;
        private bool atEnd, leaving;

        private void Start()
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            currentImage.sprite = panels[0];
            caption.text = Captions[0];
            SetAlpha(currentImage, 0);
            SetAlpha(incomingImage, 0);
            actionLabel.text = "Skip";
            music.clip = Resources.Load<AudioClip>("BloomfallDrownedAudio/BGM_Restoration");
            if (music.clip) music.Play();
        }

        private void Update()
        {
            if (leaving) return;
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.Escape))
            {
                Advance();
                return;
            }

            if (atEnd) return;
            elapsed += Time.unscaledDeltaTime;
            if (elapsed >= PanelSeconds * panels.Length)
            {
                FinishJourney();
                return;
            }

            int index = (int)(elapsed / PanelSeconds);
            float localTime = elapsed - index * PanelSeconds;
            bool fadingIn = index > 0 && localTime < FadeSeconds;
            currentImage.sprite = panels[fadingIn ? index - 1 : index];
            incomingImage.sprite = panels[index];
            SetAlpha(currentImage, index == 0 ? Mathf.Clamp01(elapsed / FadeSeconds) : 1);
            SetAlpha(incomingImage, fadingIn ? Mathf.Clamp01(localTime / FadeSeconds) : 0);
            caption.text = Captions[index];
        }

        public void Advance()
        {
            if (leaving) return;
            if (!atEnd)
            {
                FinishJourney();
                return;
            }

            int returnIndex = GardenLevel.FindBuildIndex(returnScene);
            if (returnIndex < 0) return;
            leaving = true;
            GardenLevel.ClearChapterProgress();
            SceneManager.LoadScene(returnIndex);
        }

        private void FinishJourney()
        {
            int nextIndex = GardenLevel.FindBuildIndex(nextScene);
            if (nextIndex >= 0)
            {
                leaving = true;
                SceneManager.LoadScene(nextIndex);
                return;
            }

            atEnd = true;
            currentImage.sprite = panels[panels.Length - 1];
            SetAlpha(currentImage, 1);
            SetAlpha(incomingImage, 0);
            caption.text = Captions[Captions.Length - 1];
            actionLabel.text = "Replay Drowned Garden";
            music.Stop();
        }

        private static void SetAlpha(Image image, float alpha)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }
}
