using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [DefaultExecutionOrder(-5)]
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class ArenaTideLift : MonoBehaviour
    {
        public BoxCollider2D deck;
        public Vector2 rise = new Vector2(-1.2f, 2.75f);
        public float speed = 6.3f;

        private Rigidbody2D body;
        private Vector2 lowerPosition;

        public bool Raised { get; private set; }
        public Vector2 StepDelta { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            lowerPosition = body.position;
        }

        private void FixedUpdate()
        {
            Vector2 target = Raised ? lowerPosition + rise : lowerPosition;
            Vector2 next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
            StepDelta = next - body.position;
            if (StepDelta != Vector2.zero) body.MovePosition(next);
        }

        public void Toggle() => Raised = !Raised;

        public void ResetToFloor()
        {
            Raised = false;
            StepDelta = Vector2.zero;
            body.position = lowerPosition;
        }
    }
}
