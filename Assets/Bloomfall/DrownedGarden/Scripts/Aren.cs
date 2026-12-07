using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class Aren : MonoBehaviour
    {
        public SpriteRenderer art;
        public Transform shootingPoint;
        public Collider2D lift;
        public ArenaTideLift arenaLift;
        public Rigidbody2D bridge;

        private static readonly int AnimationState = Animator.StringToHash("State");
        private Animator animator;
        private Rigidbody2D body;
        private BoxCollider2D feet;
        private readonly RaycastHit2D[] groundHits = new RaycastHit2D[6];
        private float movement, jumpBuffer, coyote, strikeTime;
        private bool grounded;
        private Vector2 liftPosition;

        public event System.Action<bool> MotionSound;

        public int Facing { get; private set; } = 1;
        public Vector2 Position => body.position;
        public bool OnArenaLift { get; private set; }

        public bool ControlsEnabled { get; set; } = true;

        private void Awake()
        {
            animator = art.GetComponent<Animator>();
            body = GetComponent<Rigidbody2D>();
            feet = GetComponent<BoxCollider2D>();
            liftPosition = lift.transform.position;
        }

        private void Update()
        {
            movement = 0;
            if (ControlsEnabled && Time.timeScale > 0)
            {
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) movement--;
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) movement++;
                if (Input.GetKeyDown(KeyCode.Space)) jumpBuffer = .14f;
            }
            if (movement != 0) Facing = movement < 0 ? -1 : 1;
            art.flipX = Facing < 0;
            shootingPoint.localPosition = new Vector3(Facing * .51f, .11f, 0);
            strikeTime = Mathf.Max(0, strikeTime - Time.deltaTime);
            int state = strikeTime > 0 ? 3 : !grounded ? 2 : movement == 0 ? 0 : 1;
            animator.SetInteger(AnimationState, state);
        }

        private void FixedUpdate()
        {
            Vector2 nextLiftPosition = lift.transform.position;
            var filter = new ContactFilter2D { useTriggers = false };
            int count = feet.Cast(Vector2.down, filter, groundHits, .085f);
            bool wasGrounded = grounded;
            grounded = false;
            bool onLift = false;
            bool onBridge = false;
            Vector2 bridgeVelocity = Vector2.zero;
            OnArenaLift = false;
            for (int i = 0; i < count; i++)
            {
                if (groundHits[i].normal.y < .55f) continue;
                grounded = true;
                Rigidbody2D support = groundHits[i].rigidbody;
                if (body.velocity.y <= 0 && support &&
                    support.TryGetComponent(out FragileTrapdoor trapdoor))
                    trapdoor.Arm();
                onLift |= groundHits[i].collider == lift;
                if (bridge && groundHits[i].rigidbody == bridge)
                {
                    onBridge = true;
                    bridgeVelocity = bridge.GetPointVelocity(groundHits[i].point);
                }
                OnArenaLift |= arenaLift && groundHits[i].collider == arenaLift.deck;
            }
            if (grounded && !wasGrounded && body.velocity.y < -2f) MotionSound?.Invoke(false);
            if (onLift) body.position += nextLiftPosition - liftPosition;
            Vector2 platformVelocity = OnArenaLift ? arenaLift.StepDelta / Time.fixedDeltaTime : bridgeVelocity;
            liftPosition = nextLiftPosition;
            coyote = grounded ? .105f : coyote - Time.fixedDeltaTime;
            jumpBuffer -= Time.fixedDeltaTime;
            float vertical = OnArenaLift || onBridge ? platformVelocity.y : body.velocity.y;
            if (jumpBuffer > 0 && coyote > 0 && ControlsEnabled)
            {
                coyote = jumpBuffer = 0;
                grounded = false;
                vertical = 11.8f;
                MotionSound?.Invoke(true);
            }
            float horizontal = (ControlsEnabled ? movement * 6.35f : 0) + platformVelocity.x;
            body.velocity = new Vector2(horizontal, vertical);
        }

        public void Strike() => strikeTime = .30f;

        public void Teleport(Vector2 position)
        {
            body.position = position;
            body.velocity = Vector2.zero;
            coyote = jumpBuffer = 0;
            OnArenaLift = false;
        }
    }
}

