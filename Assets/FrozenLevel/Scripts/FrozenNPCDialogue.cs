using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class FrozenNPCDialogue : MonoBehaviour
{
    public FrozenDialogueManager dialogueManager;
    [TextArea(2, 4)] public string[] dialogue;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || !dialogueManager.BeginDialogue(dialogue)) return;

        // The placed sprite already faces left. Flip the renderer only when
        // Aren approaches from the right, leaving the dialogue trigger in place.
        GetComponent<SpriteRenderer>().flipX = other.bounds.center.x > transform.position.x;
        GetComponent<Collider2D>().enabled = false;
    }
}
