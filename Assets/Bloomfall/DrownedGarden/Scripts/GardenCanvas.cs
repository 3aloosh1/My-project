using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Bloomfall.DrownedGarden
{
    public sealed class GardenCanvas : MonoBehaviour
    {
        public RectTransform canvasRect;
        public GameObject hud, bossHealth, dialoguePanel;
        public Image healthFill, bossHealthFill;
        public TextMeshProUGUI pearlCounter, playerStatus, objective, prompt, notice;
        private TextMeshProUGUI flowerCounter;
        public TextMeshProUGUI dialogueText, nextLabel;
        public GameObject pausePanel, resultsPanel;
        public TextMeshProUGUI finalScore;
        public Button nextButton, continueButton, replayButton;
        public Button resumeButton, checkpointButton, restartChapterButton;

        private GardenLevel level;
        private Coroutine typing;
        private static readonly WaitForSecondsRealtime LetterDelay = new WaitForSecondsRealtime(.02f);

        public void Bind(GardenLevel garden)
        {
            level = garden;
            CreateFlowerCounter();
            CenterButtonLabel(nextButton);
            CenterButtonLabel(continueButton);
            CenterButtonLabel(replayButton);
            CenterButtonLabel(resumeButton);
            CenterButtonLabel(checkpointButton);
            CenterButtonLabel(restartChapterButton);
            EnsureClick(nextButton, NextSentence);
            EnsureClick(continueButton, ContinueGame);
            EnsureClick(replayButton, RestartChapter);
            EnsureClick(resumeButton, ResumeGame);
            EnsureClick(checkpointButton, RetryCheckpoint);
            EnsureClick(restartChapterButton, RestartChapter);
        }

        private void CreateFlowerCounter()
        {
            var iconObject = new GameObject("Bloom Flower Counter", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            iconObject.transform.SetParent(canvasRect, false);
            var iconRect = iconObject.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0, 1);
            iconRect.anchorMax = new Vector2(0, 1);
            iconRect.pivot = new Vector2(.5f, .5f);
            iconRect.anchoredPosition = new Vector2(220, -34);
            iconRect.sizeDelta = new Vector2(28, 28);

            Image icon = iconObject.GetComponent<Image>();
            icon.sprite = Resources.Load<Sprite>("BloomfallFlowerIcon");
            icon.preserveAspect = true;
            icon.raycastTarget = false;

            var countObject = new GameObject("Flower Count", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            countObject.transform.SetParent(iconObject.transform, false);
            var countRect = countObject.GetComponent<RectTransform>();
            countRect.anchorMin = Vector2.zero;
            countRect.anchorMax = Vector2.one;
            countRect.offsetMin = new Vector2(32, -2);
            countRect.offsetMax = new Vector2(50, 2);
            TextMeshProUGUI count = countObject.GetComponent<TextMeshProUGUI>();
            count.text = "0";
            count.font = playerStatus.font;
            count.fontSize = playerStatus.fontSize;
            count.color = Color.white;
            count.alignment = TextAlignmentOptions.MidlineLeft;
            count.raycastTarget = false;
            flowerCounter = count;
        }

        private void EnsureClick(Button button, UnityAction action)
        {
            for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
            {
                if (button.onClick.GetPersistentTarget(i) == this &&
                    button.onClick.GetPersistentMethodName(i) == action.Method.Name &&
                    button.onClick.GetPersistentListenerState(i) != UnityEventCallState.Off) return;
            }
            button.onClick.AddListener(action);
        }

        private static void EnablePointer()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
        }

        public void RefreshHud(bool visible, int pearls, int flowers, int health, int lives,
            string currentObjective, bool bossActive, float bossFraction)
        {
            hud.SetActive(visible);
            if (!visible) return;
            pearlCounter.SetText("{0}", pearls);
            if (flowerCounter) flowerCounter.SetText("{0}", flowers);
            healthFill.fillAmount = health / 3f;
            playerStatus.SetText("{0} lives   {1} flowers", lives, flowers);
            objective.text = currentObjective;
            bossHealth.SetActive(bossActive);
            if (bossActive) bossHealthFill.fillAmount = bossFraction;
        }

        public void RefreshGuidance(string interaction, string message, Vector2 screenPoint)
        {
            notice.gameObject.SetActive(message.Length > 0);
            notice.text = message;
            prompt.gameObject.SetActive(interaction.Length > 0);
            if (interaction.Length == 0) return;

            prompt.text = "E  " + interaction;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, null, out Vector2 point);
            Rect bounds = canvasRect.rect;
            point.x = Mathf.Clamp(point.x, bounds.xMin + 185, bounds.xMax - 185);
            point.y = Mathf.Clamp(point.y, bounds.yMin + 52, bounds.yMax - 97);
            prompt.rectTransform.anchoredPosition = point;
        }

        private static void CenterButtonLabel(Button button)
        {
            if (!button) return;

            TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (!label && button.transform.parent)
            {
                string expected = NormalizeButtonLabelName(button.name);
                TextMeshProUGUI[] candidates = button.transform.parent.GetComponentsInChildren<TextMeshProUGUI>(true);
                foreach (TextMeshProUGUI candidate in candidates)
                {
                    if (!candidate) continue;
                    Button candidateButton = candidate.GetComponentInParent<Button>();
                    if (candidateButton && candidateButton != button) continue;
                    if (NormalizeButtonLabelName(candidate.gameObject.name) == expected)
                    {
                        label = candidate;
                        break;
                    }
                }
            }
            if (!label) return;

            RectTransform rect = label.rectTransform;
            if (rect.parent != button.transform) rect.SetParent(button.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            rect.offsetMin = new Vector2(8f, 2f);
            rect.offsetMax = new Vector2(-8f, -2f);
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;

            label.alignment = TextAlignmentOptions.Center;
            label.horizontalAlignment = HorizontalAlignmentOptions.Center;
            label.verticalAlignment = VerticalAlignmentOptions.Middle;
            label.enableAutoSizing = true;
            label.fontSize = 24f;
            label.fontSizeMin = 16f;
            label.fontSizeMax = 24f;
            label.enableWordWrapping = false;
            label.raycastTarget = false;
        }

        private static string NormalizeButtonLabelName(string value)
        {
            return value.Replace(" ", "").Replace("Button", "").Replace("button", "")
                .Replace("Label", "").Replace("label", "").ToLowerInvariant();
        }
        public void RefreshMenus(bool paused, bool finished, int pearls, int flowers, bool nextScene)
        {
            if ((paused && !pausePanel.activeSelf) || (finished && !resultsPanel.activeSelf))
                EnablePointer();
            pausePanel.SetActive(paused);
            resultsPanel.SetActive(finished);
            if (!finished) return;
            finalScore.SetText("{0} pearls, {1} bloom flowers", pearls, flowers);
            continueButton.gameObject.SetActive(nextScene);
            replayButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, nextScene ? -93 : -68);
            CenterButtonLabel(continueButton);
            CenterButtonLabel(replayButton);
        }

        public void ResumeGame() => level.Resume();
        public void RetryCheckpoint() => level.Restart(false);
        public void RestartChapter() => level.Restart(true);
        public void ContinueGame() => level.Continue();

        public void ShowDialogue(string sentence, bool last)
        {
            StopTyping();
            dialoguePanel.SetActive(true);
            EnablePointer();
            nextLabel.text = last ? "Take the Trident" : "Next";
            dialogueText.text = sentence;
            dialogueText.maxVisibleCharacters = 0;
            dialogueText.ForceMeshUpdate();
            typing = StartCoroutine(TypeSentence(dialogueText.textInfo.characterCount));
        }

        public void HideDialogue()
        {
            StopTyping();
            dialoguePanel.SetActive(false);
        }

        public void NextSentence()
        {
            if (!level || !dialoguePanel.activeSelf) return;
            StopTyping();
            level.AdvanceDialogue();
        }

        private IEnumerator TypeSentence(int count)
        {
            for (int i = 1; i <= count; i++)
            {
                dialogueText.maxVisibleCharacters = i;
                yield return LetterDelay;
            }
            typing = null;
        }

        private void StopTyping()
        {
            if (typing == null) return;
            StopCoroutine(typing);
            typing = null;
        }
    }
}

