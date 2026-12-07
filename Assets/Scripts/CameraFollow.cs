using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float CameraSpeed;

    public float minX;
    public float maxX;
    public float minY;
    public float maxY;

    private Vector2 shakeOffset;
    private Coroutine shakeRoutine;

    void FixedUpdate()
    {
        if (target != null)
        {
            Vector2 newPosition = Vector2.Lerp(
                transform.position,
                target.position,
                CameraSpeed * Time.fixedDeltaTime
            );

            float ClampX = Mathf.Clamp(newPosition.x, minX, maxX);
            float ClampY = Mathf.Clamp(newPosition.y, minY, maxY);

            transform.position = new Vector3(ClampX + shakeOffset.x, ClampY + shakeOffset.y, -10f);
        }
    }

    public void Shake(float duration, float magnitude)
    {
        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            shakeOffset = Random.insideUnitCircle * magnitude;
            elapsed += Time.deltaTime;
            yield return null;
        }
        shakeOffset = Vector2.zero;
        shakeRoutine = null;
    }
}