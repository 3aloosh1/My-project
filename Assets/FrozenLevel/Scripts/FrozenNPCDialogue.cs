using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FrozenNPCDialogue : MonoBehaviour
{
    public FrozenDialogueManager dialogueManager;
    [TextArea(2, 4)] public string[] dialogue;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && dialogueManager.BeginDialogue(dialogue))
            GetComponent<Collider2D>().enabled = false;
    }
}
