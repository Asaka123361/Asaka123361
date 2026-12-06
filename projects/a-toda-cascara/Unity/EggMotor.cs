// Adapted from A Toda Cáscara V10, Assets/Scripts/MovimientoHuevo.cs.
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ATodaCascara.MovementSample
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public sealed class EggMotor : MonoBehaviour
    {
        private const float RunSpeed = 8f, RollSpeed = 14f;
        private const float RunAcceleration = 55f, RollAcceleration = 50f, RollBraking = 8f;
        private const float JumpSpeed = 10f, FallLimit = -4f;

        private Rigidbody2D body;
        private CapsuleCollider2D capsule;
        private ContactFilter2D floor;
        private Vector2 spawn;
        private float direction;
        private bool shift, jumpQueued, resetQueued;

        public bool Grounded { get; private set; }
        public float Speed => body.linearVelocity.x;
        public float Distance => body.position.x - spawn.x;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            capsule = GetComponent<CapsuleCollider2D>();
            spawn = body.position;
            // A flat floor has a 90-degree normal. Vertical walls must not enable a jump.
            floor.SetNormalAngle(45f, 135f);
            floor.useTriggers = false;
        }

        private void ClearInput()
        {
            direction = 0f;
            shift = jumpQueued = resetQueued = false;
        }

        private void OnDisable() => ClearInput();

        private void Update()
        {
            if (Time.timeScale <= 0f)
            {
                ClearInput();
                return;
            }

#if ENABLE_INPUT_SYSTEM
            Keyboard keys = Keyboard.current;
            if (keys == null)
            {
                ClearInput();
                return;
            }
            bool left = keys.aKey.isPressed || keys.leftArrowKey.isPressed;
            bool right = keys.dKey.isPressed || keys.rightArrowKey.isPressed;
            shift = keys.shiftKey.isPressed;
            jumpQueued |= keys.spaceKey.wasPressedThisFrame;
            resetQueued |= keys.rKey.wasPressedThisFrame;
#else
            bool left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
            bool right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
            shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            jumpQueued |= Input.GetKeyDown(KeyCode.Space);
            resetQueued |= Input.GetKeyDown(KeyCode.R);
#endif
            direction = (right ? 1f : 0f) - (left ? 1f : 0f);
        }

        public static float NextSpeed(float current, float axis, bool rollHeld, float seconds)
        {
            bool rolling = rollHeld && (axis != 0f || Mathf.Abs(current) > 0.05f);
            float target = axis * (rolling ? RollSpeed : RunSpeed);
            float rate = RunAcceleration;
            if (rolling) rate = axis == 0f ? RollBraking : RollAcceleration;
            return Mathf.MoveTowards(current, target, rate * seconds);
        }

        private void FixedUpdate()
        {
            if (resetQueued || body.position.y <= FallLimit)
            {
                body.position = spawn;
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
                Grounded = false;
                ClearInput();
                return;
            }

            Grounded = capsule.IsTouching(floor);
            Vector2 velocity = body.linearVelocity;
            velocity.x = NextSpeed(velocity.x, direction, shift, Time.fixedDeltaTime);
            if (jumpQueued && Grounded) velocity.y = JumpSpeed;
            // Consume each press once, whether or not the player could jump.
            jumpQueued = false;
            body.linearVelocity = velocity;
        }
    }
}
