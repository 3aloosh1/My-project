using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(Rigidbody2D), typeof(HingeJoint2D))]
    public sealed class SwingingBridge : MonoBehaviour
    {
        private const float TurnAngle = 29f;
        private const float SwingSpeed = 38f;

        private HingeJoint2D hinge;
        private Rigidbody2D body;
        private int direction = -1;
        private float wait;
        private bool canReverse = true;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            hinge = GetComponent<HingeJoint2D>();
            SetSpeed(direction * SwingSpeed);
        }

        private void FixedUpdate()
        {
            if (wait > 0)
            {
                wait -= Time.fixedDeltaTime;
                if (wait <= 0) SetSpeed(direction * SwingSpeed);
                return;
            }

            float angle = Mathf.Abs(Mathf.DeltaAngle(0, body.rotation));
            if (angle < TurnAngle - 8) canReverse = true;
            if (!canReverse || angle < TurnAngle) return;
            canReverse = false;
            direction = -direction;
            wait = .45f;
            SetSpeed(0);
        }

        private void SetSpeed(float speed)
        {
            JointMotor2D motor = hinge.motor;
            motor.motorSpeed = speed;
            hinge.motor = motor;
        }
    }
}

