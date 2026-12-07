using System.Collections;
using UnityEngine;

public static class FlashEffect
{
    public static IEnumerator Flash(SpriteRenderer sr, Color flashColor, float duration)
    {
        if (sr == null)
            yield break;

        Color original = sr.color;
        sr.color = flashColor;
        yield return new WaitForSeconds(duration);
        sr.color = original;
    }
}
