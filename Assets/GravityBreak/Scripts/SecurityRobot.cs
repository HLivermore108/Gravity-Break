using UnityEngine;

namespace GravityBreak
{
    public class SecurityRobot : MonoBehaviour
    {
        public int health = 3;
        public float detectionRange = 13;
        public float fireInterval = 1.8f;
        float nextShot;
        SpriteRenderer visual;
        void Awake() { visual = GetComponent<SpriteRenderer>(); nextShot = Time.time + 1.5f; }
        void Update()
        {
            var game = GravityGame.Instance;
            if (!game || !game.Playing || !game.player) return;
            Vector2 delta = game.player.transform.position - transform.position;
            if (delta.magnitude > detectionRange) return;
            Vector2 origin = (Vector2)transform.position + delta.normalized * .85f;
            var hit = Physics2D.Raycast(origin, delta.normalized, delta.magnitude);
            if (!hit.collider || !hit.collider.GetComponent<GravityPlayer>()) return;
            visual.color = Time.time > nextShot - .45f ? Color.yellow : new Color(1, .35f, .28f);
            if (Time.time < nextShot) return;
            BlasterBolt.Fire(origin, delta.normalized, false);
            nextShot = Time.time + fireInterval;
        }
        public void Hurt()
        {
            if (--health <= 0) Destroy(gameObject);
        }
        void OnCollisionStay2D(Collision2D collision)
        {
            var player = collision.gameObject.GetComponent<GravityPlayer>();
            if (player) player.Hurt();
        }
    }
}
