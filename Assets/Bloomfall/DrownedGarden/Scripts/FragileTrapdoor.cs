using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(HingeJoint2D))]
    public sealed class FragileTrapdoor : MonoBehaviour
    {
        public GardenLevel level;
        private HingeJoint2D hinge;
        private Rigidbody2D deck;
        private SpriteRenderer art;
        private Vector2 closedPosition;
        private float remaining;
        private bool armed, open;

        private void Awake()
        {
            hinge = GetComponent<HingeJoint2D>();
            deck = GetComponent<Rigidbody2D>();
            art = GetComponent<SpriteRenderer>();
            closedPosition = deck.position;
            deck.freezeRotation = false;
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player") &&
                collision.transform.position.y > deck.position.y + .42f)
                Arm();
        }

        public void Arm()
        {
            if (armed || open) return;
            armed = true;
            remaining = .38f;
            art.color = new Color(1f, .68f, .72f);
        }

        private void FixedUpdate()
        {
            if (!armed || open) return;
            remaining -= Time.fixedDeltaTime;
            if (remaining > 0) return;

            open = true;
            hinge.limits = new JointAngleLimits2D { min = -86, max = 86 };
            hinge.useMotor = false;
            deck.angularVelocity = -65;
            deck.WakeUp();
            level.PlayEffect("Coral_Break");
        }

        public void ResetDoor()
        {
            armed = open = false;
            hinge.limits = new JointAngleLimits2D { min = 0, max = 0 };
            deck.position = closedPosition;
            deck.rotation = 0;
            deck.velocity = Vector2.zero;
            deck.angularVelocity = 0;
            art.color = Color.white;
        }
    }
}
