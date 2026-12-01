using UnityEngine;

namespace GravityBreak
{
    // Geometry and behaviour are separate: replace this renderer with art later.
    [ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
    public class PrototypeShape : MonoBehaviour
    {
        static Sprite square;
        void OnEnable()
        {
            if (!square)
            {
                square = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f), 1);
                square.name = "Prototype square";
                square.hideFlags = HideFlags.HideAndDontSave;
            }
            GetComponent<SpriteRenderer>().sprite = square;
        }
    }
}
