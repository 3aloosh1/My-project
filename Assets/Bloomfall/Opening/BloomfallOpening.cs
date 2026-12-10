using TMPro;
using Bloomfall.Navigation;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Bloomfall.Opening
{
    public sealed class BloomfallOpening : MonoBehaviour
    {
        [SerializeField] private Image currentImage;
        [SerializeField] private Image incomingImage;
        [SerializeField] private TextMeshProUGUI caption;
        [SerializeField] private TextMeshProUGUI actionLabel;
        [SerializeField] private Sprite[] panels;
        [SerializeField] private AudioSource music;
        [SerializeField] private string nextScene = "Assets/Scenes/Cave.unity";

        [SerializeField] private string[] captions;

        private const float FadeSeconds = 0.4f;
        private const float SecondsPerPanel = 3f;
        private static readonly string[] Captions =
        {
            "The Tree of Seasons sustains all seven regions.",
            "Aren lives in the Forgotten Garden, among wildflowers and woodland creatures.",
            "Corruption spreads through the Tree. Its light begins to fade.",
            "Plants wither and animals turn hostile. Aren sees the danger firsthand.",
            "Aren must recover the seven Seeds of Renewal from the corrupted guardians.",
            "His search begins in the Forgotten Garden."
        };

        private float elapsed;
        private bool finished;
        private bool leaving;
        private int lastAdvanceFrame = -1;

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            CenterActionLabel();
            ShowPanel(0);
            PlayMusic();
        }

        private void CenterActionLabel()
        {
            if (!actionLabel) return;

            Button actionButton = actionLabel.GetComponentInParent<Button>();
            if (!actionButton)
            {
                for (Transform scope = actionLabel.transform.parent; scope && !actionButton; scope = scope.parent)
                {
                    foreach (Button candidate in scope.GetComponentsInChildren<Button>(true))
                    {
                        string name = candidate.name.ToLowerInvariant();
                        if (name.Contains("skip") || name.Contains("replay"))
                        {
                            actionButton = candidate;
                            break;
                        }
                    }
                }
            }

            RectTransform rect = actionLabel.rectTransform;
            if (actionButton && rect.parent != actionButton.transform)
                rect.SetParent(actionButton.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            rect.offsetMin = new Vector2(6f, 2f);
            rect.offsetMax = new Vector2(-6f, -2f);
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;

            actionLabel.alignment = TextAlignmentOptions.Center;
            actionLabel.horizontalAlignment = HorizontalAlignmentOptions.Center;
            actionLabel.verticalAlignment = VerticalAlignmentOptions.Middle;
            actionLabel.enableAutoSizing = true;
            actionLabel.fontSize = 26f;
            actionLabel.fontSizeMin = 20f;
            actionLabel.fontSizeMax = 26f;
            actionLabel.enableWordWrapping = false;
            actionLabel.raycastTarget = false;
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

            if (finished) return;
            elapsed += Time.unscaledDeltaTime;
            if (elapsed >= SecondsPerPanel * panels.Length)
            {
                Advance();
                return;
            }

            int panel = (int)(elapsed / SecondsPerPanel);
            ShowPanel(panel);
        }

        public void Advance()
        {
            if (leaving || lastAdvanceFrame == Time.frameCount) return;
            lastAdvanceFrame = Time.frameCount;
            if (MenuNavigation.TryCompletePrologue())
            {
                leaving = true;
                return;
            }
            int buildIndex = string.IsNullOrEmpty(nextScene) ? -1 : SceneUtility.GetBuildIndexByScenePath(nextScene);
            if (buildIndex >= 0)
            {
                leaving = true;
                SceneManager.LoadScene(buildIndex);
                return;
            }

            if (finished)
            {
                finished = false;
                elapsed = 0f;
                actionLabel.text = "Skip";
                ShowPanel(0);
                PlayMusic();
                return;
            }

            finished = true;
            elapsed = SecondsPerPanel * panels.Length;
            ShowPanel(panels.Length - 1);
            actionLabel.text = "Replay";
            if (music != null) music.Stop();
        }

        private void PlayMusic()
        {
            if (music == null) return;

            // Use the same Resources fallback as Journey to Frozen Sanctuary.
            if (music.clip == null)
                music.clip = Resources.Load<AudioClip>("BloomfallDrownedAudio/BGM_Restoration");

            if (music.clip != null) music.Play();
            else Debug.LogWarning("Cutscene music could not be loaded.", this);
        }

        private void ShowPanel(int panel)
        {
            float blend = Mathf.Clamp01((elapsed - panel * SecondsPerPanel) / FadeSeconds);
            currentImage.sprite = panels[Mathf.Max(0, panel - 1)];
            incomingImage.sprite = panels[panel];
            SetAlpha(currentImage, panel == 0 ? 0f : 1f);
            SetAlpha(incomingImage, blend);
            caption.text = captions != null && panel < captions.Length ? captions[panel] : Captions[panel];
        }

        private static void SetAlpha(Image image, float alpha)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }
}

