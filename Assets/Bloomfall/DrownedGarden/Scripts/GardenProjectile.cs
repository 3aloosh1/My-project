using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class GardenProjectile : MonoBehaviour
    {
        public SpriteRenderer art;
        private GardenLevel level;
        private bool arrow, expired;

        public void Launch(GardenLevel garden, Vector2 velocity, bool isArrow)
        {
            level = garden;
            arrow = isArrow;
            GetComponent<Rigidbody2D>().velocity = velocity;
            GetComponent<BoxCollider2D>().size = arrow ? new Vector2(.52f, .22f) : new Vector2(.86f, .86f);
            art.transform.localScale = arrow ? new Vector3(2.9f, .85f, 1) : new Vector3(3.1f, 3.1f, 1);
            art.color = arrow ? new Color(1, .89f, .52f) : new Color(.94f, .31f, 1);
            Destroy(gameObject, arrow ? .7f : 2.4f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (expired) return;
            if (other.CompareTag("Player"))
            {
                if (arrow) return;
                Despawn();
                level.Hurt();
            }
            else if ((arrow && level.HitWithArrow(other)) || !other.isTrigger) Despawn();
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
