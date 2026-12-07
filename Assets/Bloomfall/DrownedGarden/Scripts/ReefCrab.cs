using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    public class ReefCrab : EnemyController
    {
        public SpriteRenderer art;
        protected virtual bool FollowsPlayer => false;
        public float patrolRadius = 1.1f;

        private static readonly int AnimationState = Animator.StringToHash("State");
        private Animator animator;
        private Vector2 home;
        private float timer;
        private int direction = 1;
        private enum Phase { Patrol, Windup, Lunge, Recover }
        private Phase phase;
        public bool Peaceful => Defeated;

        protected virtual void Awake()
        {
            home = transform.position;
            Health = maxHealth;
            animator = art.GetComponent<Animator>();
        }

        public bool InEncounter(Vector2 player) =>
            !Peaceful && Mathf.Abs(player.x - transform.position.x) < 3.5f &&
            Mathf.Abs(player.y - transform.position.y) < 1.5f;

        public bool Step(Vector2 player)
        {
            if (Peaceful) return false;
            Vector2 position = transform.position;
            Vector2 offset = player - position;
            timer -= Time.deltaTime;
            switch (phase)
            {
                case Phase.Patrol:
                    if (Mathf.Abs(offset.x) < (FollowsPlayer ? 1.34f : 2.45f) && Mathf.Abs(offset.y) < 1.25f)
                    {
                        direction = offset.x < 0 ? -1 : 1;
                        phase = Phase.Windup;
                        timer = .55f;
                    }
                    else if (FollowsPlayer && InEncounter(player))
                    {
                        direction = offset.x < 0 ? -1 : 1;
                        Move(direction * 2.1f);
                    }
                    else
                    {
                        if (Mathf.Abs(position.x - home.x) >= patrolRadius) direction = position.x < home.x ? 1 : -1;
                        Move(direction * .75f);
                    }
                    break;
                case Phase.Windup:
                    if (timer <= 0) { phase = Phase.Lunge; timer = .36f; }
                    break;
                case Phase.Lunge:
                    Move(direction * 4.9f);
                    if (timer <= 0) { phase = Phase.Recover; timer = 1.25f; }
                    break;
                case Phase.Recover:
                    if (timer <= 0) phase = Phase.Patrol;
                    break;
            }
            art.flipX = direction > 0;
            int state = phase == Phase.Patrol
                ? (FollowsPlayer && InEncounter(player) ? 1 : 0)
                : (int)phase + 1;
            animator.SetInteger(AnimationState, state);
            art.color = phase == Phase.Windup ? new Color(1f, .66f, .77f) :
                phase == Phase.Recover ? new Color(.62f, 1f, 1f) : Color.white;
            offset = player - (Vector2)transform.position;
            return Mathf.Abs(offset.x) < (phase == Phase.Lunge ? 1.12f : .65f) && Mathf.Abs(offset.y) < .73f;
        }

        private void Move(float speed)
        {
            Vector3 position = transform.position;
            position.x = Mathf.Clamp(position.x + speed * Time.deltaTime, home.x - patrolRadius, home.x + patrolRadius);
            transform.position = position;
        }

        public override bool Hit()
        {
            if (Peaceful || phase != Phase.Recover) return false;
            Health--;
            if (Peaceful) Soothe();
            return true;
        }

        public void Soothe()
        {
            Health = 0;
            animator.SetInteger(AnimationState, 5);
            art.color = Color.white;
        }

        public void ResetCrab()
        {
            transform.position = home;
            phase = Phase.Patrol;
            Health = maxHealth;
            animator.SetInteger(AnimationState, 0);
            art.color = Color.white;
        }
    }
}
