using UnityEngine;

namespace GravityBreak
{
    public class PowerSwitch : MonoBehaviour
    {
        public GameObject door;
        public bool Powered { get; private set; }
        public void Activate()
        {
            if (Powered) return;
            Powered = true;
            GetComponent<SpriteRenderer>().color = new Color(.35f, 1, .55f);
            if (door) door.SetActive(false);
            GravityGame.Instance.RestorePower();
        }
    }
}
