using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class BrickBreak : MonoBehaviour
    {
        public Sprite explodedBlock;
        public SpriteRenderer pearl;
        public GardenLevel level;
        private bool broken;

        private void Awake() => pearl.enabled = false;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (broken || !collision.gameObject.CompareTag("Player") ||
                collision.transform.position.y >= transform.position.y - .35f) return;

            broken = true;
            GetComponent<BoxCollider2D>().enabled = false;
            GetComponent<SpriteRenderer>().sprite = explodedBlock;
            level.RevealPearl(pearl, transform.position);
            level.PlayEffect("Coral_Break");
            Destroy(gameObject, .24f);
        }
    }
}
