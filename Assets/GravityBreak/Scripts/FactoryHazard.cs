using UnityEngine;

namespace GravityBreak
{
    public class FactoryHazard : MonoBehaviour
    {
        public bool extraction;
        void OnTriggerEnter2D(Collider2D other) { Apply(other); }
        void OnTriggerStay2D(Collider2D other) { Apply(other); }
        void Apply(Collider2D other)
        {
            var player = other.GetComponent<GravityPlayer>();
            if (!player) return;
            if (extraction)
            {
                if (GravityGame.Instance.PowerCount >= 3) GravityGame.Instance.Finish(true);
            }
            else player.Hurt(player.Health, true);
        }
    }
}
