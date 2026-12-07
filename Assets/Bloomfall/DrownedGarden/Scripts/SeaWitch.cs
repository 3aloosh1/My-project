using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    public sealed class SeaWitch : EnemyController
    {
        public SpriteRenderer art;
        public bool Active { get; private set; }
        public bool Vulnerable => Active && phase == Phase.Recover;

        private static readonly int AnimationState = Animator.StringToHash("State");
        private Animator animator;

        private enum Phase { Watch, Telegraph, Attack, Recover }
        private Phase phase;
        private float timer;
        private bool ranged, hitThisWindow;
        private int facing;

        private void Awake()
        {
            animator = art.GetComponent<Animator>();
            ResetFight();
        }

        public void Begin()
        {
            Active = true;
            art.enabled = true;
            phase = Phase.Watch;
            timer = .55f;
            ranged = false;
        }

        public void Step(GardenLevel level)
        {
            if (!Active || Defeated) return;
            timer -= Time.deltaTime;
            Vector2 difference = level.PlayerPosition - (Vector2)transform.position;
            if (timer <= 0)
            {
                switch (phase)
                {
                    case Phase.Watch:
                        facing = difference.x < 0 ? -1 : 1;
                        ranged = !ranged;
                        phase = Phase.Telegraph;
                        timer = ranged ? .84f : .74f;
                        level.PlayEffect(ranged ? "Witch_Water" : "Witch_Tentacles");
                        break;
                    case Phase.Telegraph:
                        phase = Phase.Attack;
                        timer = .40f;
                        if (ranged)
                        {
                            Vector2 origin = (Vector2)transform.position + new Vector2(facing * 1.05f, .48f);
                            level.Launch(origin, new Vector2(facing * 8.4f, 0), false);
                        }
                        break;
                    case Phase.Attack:
                        phase = Phase.Recover;
                        timer = 2.3f;
                        hitThisWindow = false;
                        break;
                    case Phase.Recover:
                        phase = Phase.Watch;
                        timer = .38f;
                        break;
                }
            }
            art.flipX = facing > 0;
            int state = phase == Phase.Recover ? 3 : phase == Phase.Attack ? (ranged ? 2 : 1) : 0;
            animator.SetInteger(AnimationState, state);
            art.color = phase == Phase.Telegraph ? new Color(1f, .55f, .83f) :
                phase == Phase.Recover ? new Color(.59f, .94f, 1f) : Color.white;
            if (phase == Phase.Attack && !ranged && Mathf.Abs(difference.x) < 3.65f &&
                difference.x * facing > -.45f && level.PlayerFeet < transform.position.y + .25f)
                level.Hurt();
        }

        public override bool Hit()
        {
            if (!Vulnerable || hitThisWindow || Defeated) return false;
            hitThisWindow = true;
            Health--;
            if (Defeated)
            {
                Active = false;
                animator.SetInteger(AnimationState, 3);
                art.color = new Color(.61f, .94f, 1f);
            }
            return true;
        }

        public void Restore()
        {
            Health = 0;
            Active = false;
            art.enabled = true;
            animator.SetInteger(AnimationState, 4);
            art.color = Color.white;
        }

        public void ResetFight()
        {
            Health = maxHealth;
            Active = false;
            phase = Phase.Watch;
            art.enabled = false;
            animator.SetInteger(AnimationState, 0);
            art.color = Color.white;
        }
    }
}
