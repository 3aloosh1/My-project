using System.Collections;
using UnityEngine;

public class CrumblingPlatform : MonoBehaviour
{
    public float shakeDuration = 0.5f;
    public float shakeMagnitude = 0.06f;
    public float fadeDuration = 0.4f;
    public float respawnDelay = 3f;

    private Vector3 originalPosition;
    private Color originalColor;
    private SpriteRenderer sr;
    private Collider2D col;
    private bool triggered;

    void Start()
    {
        originalPosition = transform.position;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        if (sr != null)
            originalColor = sr.color;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!triggered && collision.collider.CompareTag("Player"))
        {
            triggered = true;
            StartCoroutine(Crumble());
        }
    }

    IEnumerator Crumble()
    {
        float timer = 0f;
        while (timer < shakeDuration)
        {
            transform.position = originalPosition + (Vector3)(Random.insideUnitCircle * shakeMagnitude);
            timer += Time.deltaTime;
            yield return null;
        }
        transform.position = originalPosition;

        if (col != null)
            col.enabled = false;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            if (sr != null)
                sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, Mathf.Lerp(1f, 0f, t / fadeDuration));
            yield return null;
        }

        yield return new WaitForSeconds(respawnDelay);

        if (sr != null)
            sr.color = originalColor;
        if (col != null)
            col.enabled = true;

        triggered = false;
    }
}
