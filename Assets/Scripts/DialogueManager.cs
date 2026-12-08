using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public KeyCode advanceKey = KeyCode.E;

    private string[] lines;
    private int lineIndex;
    private bool active;

    void Update()
    {
        if (!active)
            return;

        if (Input.GetKeyDown(advanceKey))
            NextLine();
    }

    public void StartDialogue(string[] dialogueLines)
    {
        if (dialogueLines == null || dialogueLines.Length == 0)
            return;

        lines = dialogueLines;
        lineIndex = 0;
        active = true;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        ShowLine();
    }

    void ShowLine()
    {
        if (dialogueText != null)
            dialogueText.text = lines[lineIndex];
    }

    public void NextLine()
    {
        if (!active)
            return;

        lineIndex++;
        if (lineIndex >= lines.Length)
        {
            EndDialogue();
            return;
        }
        ShowLine();
    }

    public void SkipDialogue()
    {
        EndDialogue();
    }

    void EndDialogue()
    {
        active = false;
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    public bool IsActive
    {
        get { return active; }
    }
}
