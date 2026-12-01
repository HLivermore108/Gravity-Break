using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GravityBreak.Editor
{
    public static class PrototypeSceneBuilder
    {
        [MenuItem("Gravity Break/Create Editable Prototype Scene")]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Gravity Break").AddComponent<GravityGame>();
            PrototypeLevel.Build(root);
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(14, 6, -10);
            camera.GetComponent<Camera>().orthographic = true;
            camera.GetComponent<Camera>().orthographicSize = 8;
            const string path = "Assets/Scenes/GravityBreak.unity";
            EditorSceneManager.SaveScene(scene, path);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
            Selection.activeGameObject = root.gameObject;
        }
    }
}
