using UnityEngine;

public class FrozenStaffProjectile : MonoBehaviour
{
    public int damage = 1;
    public float speed = 5900f;
    public float lifetime = 0.9f;

    private Vector2 direction;
    private GameObject owner;
    private readonly RaycastHit2D[] hits = new RaycastHit2D[16];
    private bool launched;
    private bool hasConfirmedTarget;
    private GameObject confirmedTarget;
    private float remainingDistance;

    public void SetConfirmedTarget(GameObject target, float distance)
    {
        hasConfirmedTarget = true;
        confirmedTarget = target;
        remainingDistance = distance;
    }

    public void Launch(Vector2 heading)
    {
        Launch(heading, null, damage, speed);
    }

    public void Launch(Vector2 heading, GameObject source, int hitDamage, float travelSpeed)
    {
        direction = heading.normalized;
        owner = source;
        damage = hitDamage;
        speed = travelSpeed;
        launched = true;
        Destroy(gameObject, lifetime);
    }

    void FixedUpdate()
    {
        if (!launched) return;
        FrozenSanctuaryManager manager = FrozenSanctuaryManager.Instance;
        if (manager == null) return;
        Vector2 position = transform.position;
        float distance = speed * Time.fixedDeltaTime;
        if (hasConfirmedTarget)
        {
            float step = Mathf.Min(distance, remainingDistance);
            transform.position += (Vector3)(direction * step);
            remainingDistance -= step;
            if (remainingDistance > 0f) return;

            if (confirmedTarget != null) manager.HitEnemy(confirmedTarget, damage);
            Destroy(gameObject);
            return;
        }

        int count = Physics2D.CircleCastNonAlloc(position, 95f, direction, hits, distance);
        float nearest = float.PositiveInfinity;
        GameObject target = null;
        for (int i = 0; i < count; i++)
        {
            Collider2D hit = hits[i].collider;
            if (hit.isTrigger || hit.transform.IsChildOf(transform)) continue;
            GameObject candidate = hit.attachedRigidbody != null
                ? hit.attachedRigidbody.gameObject
                : hit.gameObject;
            if (candidate == owner || (owner == manager.guardian && manager.IsSnowling(candidate))) continue;
            if (hits[i].distance >= nearest) continue;
            nearest = hits[i].distance;
            target = candidate;
        }

        if (target != null)
        {
            if (owner == manager.guardian && target == manager.aren) manager.DamagePlayer(damage);
            if (owner != manager.guardian) manager.HitEnemy(target, damage);
            Destroy(gameObject);
            return;
        }

        transform.position += (Vector3)(direction * distance);
    }
}
