using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FrozenDialogueManager : MonoBehaviour
{
    public TMP_Text textDisplay;
    public GameObject dialogueBox;
    public Button continueButton;
    public Rigidbody2D playerRB;
    public Animator npcAnimator;
    public float typingSpeed = 0.003f;
    public bool IsOpen { get; private set; }

    private string[] sentences;
    private int index;
    private RigidbodyConstraints2D playerConstraints;

    void Start()
    {
        dialogueBox.SetActive(false);
    }

    public bool BeginDialogue(string[] lines)
    {
        if (IsOpen || lines == null || lines.Length == 0) return false;
        sentences = lines;
        index = 0;
        IsOpen = true;
        playerConstraints = playerRB.constraints;
        playerRB.velocity = Vector2.zero;
        playerRB.constraints = RigidbodyConstraints2D.FreezeAll;
        dialogueBox.SetActive(true);
        npcAnimator.SetBool("Talking", true);
        StartCoroutine(TypeDialogue());
        return true;
    }

    IEnumerator TypeDialogue()
    {
        continueButton.gameObject.SetActive(false);
        textDisplay.text = sentences[index];
        textDisplay.maxVisibleCharacters = 0;
        textDisplay.ForceMeshUpdate();
        int count = textDisplay.textInfo.characterCount;
        float start = Time.unscaledTime;
        while (textDisplay.maxVisibleCharacters < count)
        {
            textDisplay.maxVisibleCharacters = Mathf.Min(count, 4 + Mathf.FloorToInt(
                (Time.unscaledTime - start) / Mathf.Max(0.001f, typingSpeed)));
            yield return null;
        }
        continueButton.gameObject.SetActive(true);
    }

    public void NextSentence()
    {
        if (!IsOpen || !continueButton.gameObject.activeSelf) return;
        index++;
        if (index < sentences.Length)
        {
            StartCoroutine(TypeDialogue());
            return;
        }

        CloseDialogue();
    }

    public void CloseDialogue()
    {
        if (!IsOpen) return;
        StopAllCoroutines();
        IsOpen = false;
        dialogueBox.SetActive(false);
        playerRB.constraints = playerConstraints;
        npcAnimator.SetBool("Talking", false);
    }
}
