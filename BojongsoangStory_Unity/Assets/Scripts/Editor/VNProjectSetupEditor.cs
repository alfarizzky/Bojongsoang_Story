#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BojongsoangStory.EditorTools
{
    public static class VNProjectSetupEditor
    {
        private const string MainScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("Bojongsoang Story/Rebuild Main Scene")]
        public static void RebuildMainScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            camGo.AddComponent<AudioListener>();

            GameObject rootGo = new GameObject("BojongsoangStory_Bootstrap");
            rootGo.AddComponent<VNGameBootstrap>();

            EditorSceneManager.SaveScene(scene, MainScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };

            AssetDatabase.Refresh();
            Debug.Log("[Bojongsoang Story] Main.unity berhasil dibangun ulang dan siap dimainkan!");
        }

        [MenuItem("Bojongsoang Story/Reimport All VN Images as Sprites")]
        public static void ReimportAllVnImages()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Images" });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            Debug.Log($"[Bojongsoang Story] Selesai reimport {guids.Length} gambar sebagai Sprite 2D.");
        }
    }
}
#endif
