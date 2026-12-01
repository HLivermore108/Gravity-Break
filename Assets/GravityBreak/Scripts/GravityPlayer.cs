using UnityEngine;
using UnityEngine.InputSystem;

namespace GravityBreak
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class GravityPlayer : MonoBehaviour
    {
        public float moveSpeed = 7;
        public float jumpSpeed = 10;
        public float gravityStrength = 3;
        public float fireInterval = .18f;
        public Transform blaster;
        public int Health { get; private set; } = 5;
        public bool Grounded { get; private set; }
        public bool Inverted => body && body.gravityScale < 0;
        Rigidbody2D body;
        SpriteRenderer visual;
        readonly ContactPoint2D[] contacts = new ContactPoint2D[16];
        Vector2 aim = Vector2.right;
        float movement, nextShot, immunityUntil, contactLock;
        bool jumpRequested, flipRequested;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            visual = GetComponent<SpriteRenderer>();
            body.gravityScale = gravityStrength;
            body.freezeRotation = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        void Update()
        {
            if (!GravityGame.Instance || !GravityGame.Instance.Playing) return;
            var keyboard = Keyboard.current;
            movement = 0;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) movement--;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) movement++;
                jumpRequested |= keyboard.spaceKey.wasPressedThisFrame;
                flipRequested |= keyboard.eKey.wasPressedThisFrame || keyboard.qKey.wasPressedThisFrame;
            }
            if (Mouse.current != null && Camera.main)
            {
                Vector3 target = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                Vector2 delta = target - transform.position;
                if (delta.sqrMagnitude > .01f) aim = delta.normalized;
                if (Mouse.current.leftButton.isPressed && Time.time >= nextShot)
                {
                    nextShot = Time.time + fireInterval;
                    // Start inside our collider (ignored by the bolt), so a muzzle
                    // pressed against a thin gate cannot shoot through it.
                    BlasterBolt.Fire((Vector2)transform.position + aim * .35f, aim, true);
                }
            }
            if (blaster)
            {
                blaster.position = transform.position + (Vector3)(aim * .48f);
                blaster.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg);
            }
            if (visual) visual.color = Time.time < immunityUntil && Mathf.FloorToInt(Time.time * 14) % 2 == 0
                ? Color.white : new Color(.2f, .85f, 1);
            if (transform.position.y < -5 || transform.position.y > 17) Hurt(Health, true);
        }

        void FixedUpdate()
        {
            if (!GravityGame.Instance || !GravityGame.Instance.Playing) return;
            Grounded = false;
            int count = body.GetContacts(contacts);
            Vector2 supportNormal = Inverted ? Vector2.down : Vector2.up;
            if (Time.time >= contactLock)
                for (int i = 0; i < count; i++)
                    if (Vector2.Dot(contacts[i].normal, supportNormal) > .65f) Grounded = true;

            body.linearVelocity = new Vector2(movement * moveSpeed, Mathf.Clamp(body.linearVelocity.y, -22, 22));
            if (flipRequested && Grounded)
            {
                body.gravityScale = -body.gravityScale;
                body.linearVelocity = new Vector2(body.linearVelocity.x, 0);
                contactLock = Time.time + .15f;
                Grounded = false;
            }
            else if (jumpRequested && Grounded)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, Inverted ? -jumpSpeed : jumpSpeed);
                contactLock = Time.time + .15f;
                Grounded = false;
            }
            jumpRequested = flipRequested = false;
        }

        public void Hurt(int amount = 1, bool bypassImmunity = false)
        {
            if (!GravityGame.Instance.Playing || (!bypassImmunity && Time.time < immunityUntil)) return;
            Health = Mathf.Max(0, Health - amount);
            immunityUntil = Time.time + 1;
            if (Health == 0) GravityGame.Instance.Finish(false);
        }
    }
}
