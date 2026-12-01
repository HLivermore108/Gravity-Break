using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GravityBreak
{
    public class GravityGame : MonoBehaviour
    {
        public static GravityGame Instance { get; private set; }
        public GravityPlayer player;
        public int PowerCount { get; private set; }
        public bool Playing => !finished && !paused;
        bool finished, won, paused;
        Camera view;
        GUIStyle title, text, small;

        void Awake()
        {
            Instance = this;
            Time.timeScale = 1;
            if (!player) PrototypeLevel.Build(this);
            view = Camera.main;
            if (!view)
            {
                var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                cameraObject.tag = "MainCamera";
                view = cameraObject.GetComponent<Camera>();
            }
            view.orthographic = true;
            view.orthographicSize = 8;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(.025f, .045f, .075f);
            view.transform.rotation = Quaternion.identity;
            PositionCamera(true);
        }
        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.rKey.wasPressedThisFrame) Restart();
            if (keyboard.escapeKey.wasPressedThisFrame && !finished)
            {
                paused = !paused;
                Time.timeScale = paused ? 0 : 1;
            }
        }
        void LateUpdate() { PositionCamera(false); }
        void PositionCamera(bool snap)
        {
            if (!player || !view) return;
            float halfWidth = Mathf.Min(42, view.orthographicSize * view.aspect);
            Vector3 target = new Vector3(Mathf.Clamp(player.transform.position.x + 3, halfWidth, 84 - halfWidth), 6, -10);
            view.transform.position = snap ? target : Vector3.Lerp(view.transform.position, target, 1 - Mathf.Exp(-7 * Time.unscaledDeltaTime));
        }
        public void RestorePower() { PowerCount++; }
        public void Finish(bool success)
        {
            if (finished) return;
            finished = true;
            won = success;
            Time.timeScale = 0;
        }
        void Restart()
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        void OnDestroy()
        {
            Time.timeScale = 1;
            if (Instance == this) Instance = null;
        }
        void OnGUI()
        {
            if (!player) return;
            if (title == null)
            {
                title = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold };
                text = new GUIStyle(GUI.skin.label) { fontSize = 18 };
                small = new GUIStyle(GUI.skin.label) { fontSize = 15 };
            }
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Screen.width / 1280f, Screen.height / 720f, 1));
            GUI.Box(new Rect(16, 14, 1248, 103), GUIContent.none);
            GUI.Label(new Rect(32, 22, 380, 40), "GRAVITY BREAK", title);
            GUI.Label(new Rect(32, 64, 360, 35), $"HEALTH  {player.Health} / 5    •    POWER  {PowerCount} / 3", text);
            int room = Mathf.Clamp((int)(player.transform.position.x / 28) + 1, 1, 3);
            string objective = room == 1 ? "Cross the gap via the ceiling. Shoot the amber switch."
                : room == 2 ? "Destroy security robots. Restore the second power relay."
                : "Use both surfaces. Power the extraction lift and enter it.";
            GUI.Label(new Rect(470, 28, 770, 30), $"ROOM 0{room}   /   " + (room == 1 ? "GRAVITY LAB" : room == 2 ? "SECURITY BAY" : "EXTRACTION"), text);
            GUI.Label(new Rect(470, 64, 770, 30), objective, small);
            GUI.Box(new Rect(16, 648, 1248, 56), GUIContent.none);
            GUI.Label(new Rect(32, 662, 880, 30), "A/D or ←/→  MOVE     SPACE  JUMP     E/Q  FLIP     MOUSE  AIM + FIRE     ESC  PAUSE     R  RESTART", small);
            GUI.Label(new Rect(950, 662, 300, 30), player.Grounded ? "DEVICE READY • " + (player.Inverted ? "CEILING" : "FLOOR") : "DEVICE LOCKED • AIRBORNE", small);
            if (!finished && !paused) return;
            GUI.Box(new Rect(360, 235, 560, 240), GUIContent.none);
            GUI.Label(new Rect(395, 265, 510, 45), paused ? "PAUSED" : won ? "EXTRACTION COMPLETE" : "MISSION FAILED", title);
            GUI.Label(new Rect(395, 322, 510, 60), paused ? "Press Esc to resume." : won ? "Factory power restored. Soldier extracted." : "Your health reached zero. Try another route.", text);
            if (GUI.Button(new Rect(395, 405, 490, 42), "RESTART MISSION  [R]")) Restart();
        }
    }
}
