using UnityEngine;

namespace GravityBreak
{
    public class BlasterBolt : MonoBehaviour
    {
        Vector2 direction;
        bool friendly;
        float life = 3;
        readonly RaycastHit2D[] hits = new RaycastHit2D[24];

        public static void Fire(Vector2 origin, Vector2 direction, bool friendly)
        {
            var go = PrototypeLevel.Shape(friendly ? "Player bolt" : "Robot bolt", origin,
                new Vector2(.28f, .12f), friendly ? new Color(.5f, 1, 1) : new Color(1, .35f, .2f));
            go.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            go.GetComponent<SpriteRenderer>().sortingOrder = 5;
            var bolt = go.AddComponent<BlasterBolt>();
            bolt.direction = direction.normalized;
            bolt.friendly = friendly;
        }

        void FixedUpdate()
        {
            if (!GravityGame.Instance || !GravityGame.Instance.Playing) return;
            float step = (friendly ? 25 : 9) * Time.fixedDeltaTime;
            // Sweep the entire step so a fast bolt cannot pass through a thin switch.
            int count = Physics2D.Raycast((Vector2)transform.position, direction,
                new ContactFilter2D { useTriggers = true }, hits, step);
            for (int i = 0; i < count; i++)
            {
                var hit = hits[i].collider;
                var player = hit.GetComponent<GravityPlayer>();
                var robot = hit.GetComponent<SecurityRobot>();
                var power = hit.GetComponent<PowerSwitch>();
                if (friendly && player || !friendly && robot) continue;
                if (power && friendly) power.Activate();
                else if (robot && friendly) robot.Hurt();
                else if (player && !friendly) player.Hurt();
                else if (hit.isTrigger) continue;
                Destroy(gameObject);
                return;
            }
            transform.position += (Vector3)(direction * step);
            life -= Time.fixedDeltaTime;
            if (life <= 0) Destroy(gameObject);
        }
    }
}
