using System.Collections;
using UnityEngine;

public class BreakableBlock : MonoBehaviour
{
    public float shakeDuration = 0.25f;
    public float shakeMagnitude = 0.08f;

    private Vector3 originalPosition;
    private bool broken;

    void Start()
    {
        originalPosition = transform.position;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!broken && collision.collider.CompareTag("Player"))
        {
            broken = true;
            StartCoroutine(Break());
        }
    }

    IEnumerator Break()
    {
        float timer = 0f;
        while (timer < shakeDuration)
        {
            transform.position = originalPosition + (Vector3)(Random.insideUnitCircle * shakeMagnitude);
            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}
