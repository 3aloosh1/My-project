using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    public DialogueManager dialogueManager;

    [TextArea]
    public string[] dialogueLines;

    private bool hasTriggered;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (!hasTriggered && dialogueManager != null)
        {
            hasTriggered = true;
            dialogueManager.StartDialogue(dialogueLines);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            hasTriggered = false;
    }
}
