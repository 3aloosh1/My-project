using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    public enum ProjectileKind
    {
        Water,
        Witch
    }

    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class GardenProjectile : MonoBehaviour
    {
        public SpriteRenderer art;
        private GardenLevel level;
        private ProjectileKind kind;
        private bool expired;

        public void Launch(GardenLevel garden, Vector2 velocity, ProjectileKind projectileKind)
        {
            level = garden;
            kind = projectileKind;
            GetComponent<Rigidbody2D>().velocity = velocity;
            if (kind == ProjectileKind.Witch)
            {
                GetComponent<BoxCollider2D>().size = new Vector2(.86f, .86f);
                art.transform.localScale = new Vector3(3.1f, 3.1f, 1);
                art.color = new Color(.94f, .31f, 1);
            }
            Destroy(gameObject, kind == ProjectileKind.Witch ? 2.4f : 1f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (expired) return;
            if (other.CompareTag("Player"))
            {
                if (kind != ProjectileKind.Witch) return;
                Despawn();
                level.Hurt();
            }
            else if ((kind == ProjectileKind.Water && level.HitWithWaterShot(other)) || !other.isTrigger) Despawn();
        }

        public void Despawn()
        {
            if (expired) return;
            expired = true;
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (level) level.UntrackProjectile(this);
        }
    }
}
