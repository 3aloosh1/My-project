using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator), typeof(Collider2D))]
public class FrozenIceBarrier : MonoBehaviour
{
    public float meltDuration = 0.72f;
    public bool IsMelting { get; private set; }

    public void Melt()
    {
        if (IsMelting) return;
        IsMelting = true;
        GetComponent<Animator>().SetTrigger("Melt");
        StartCoroutine(RemoveAfterMelt());
    }

    IEnumerator RemoveAfterMelt()
    {
        yield return new WaitForSeconds(meltDuration);
        gameObject.SetActive(false);
    }
}
