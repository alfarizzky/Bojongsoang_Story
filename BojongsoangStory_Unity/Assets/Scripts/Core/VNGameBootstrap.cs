using UnityEngine;

namespace BojongsoangStory
{
    public class VNGameBootstrap : MonoBehaviour
    {
        private static VNGameBootstrap instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrapExists()
        {
            if (instance != null) return;
            VNGameBootstrap existing = FindAnyObjectByType<VNGameBootstrap>();
            if (existing != null) return;

            GameObject go = new GameObject("BojongsoangStory_Bootstrap");
            go.AddComponent<VNGameBootstrap>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeGame();
        }

        private void InitializeGame()
        {
            EnsureCamera();
            EnsureEventSystem();

            GameSettingsData settings = VNSaveManager.LoadSettings();
            GameState state = new GameState();

            // Audio Manager
            VNAudioManager audioMgr = CreateChildComponent<VNAudioManager>("AudioManager");
            audioMgr.Initialize(settings);

            // Root 1920x1080 Responsive Visual Novel Canvas
            GameObject canvasGo = new GameObject("VN_Canvas");
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;

            UnityEngine.UI.CanvasScaler scaler = canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            // Layer 1: Background & Character Stage + FX
            VNStageController stage = CreateChildComponent<VNStageController>("StageController");
            stage.Initialize(canvasGo.transform);

            // Layer 2: Dialogue Box, Phone Chat Overlay, & Choices
            VNDialogueUI dialogue = CreateChildComponent<VNDialogueUI>("DialogueUI");
            dialogue.Initialize(canvasGo.transform, audioMgr, settings);
            dialogue.BindStageController(stage);

            // Layer 3: HUD, Activity Selector, Main Menu, Save/Load, Backlog, Settings, Endings
            VNScreensUI screens = CreateChildComponent<VNScreensUI>("ScreensUI");
            screens.Initialize(canvasGo.transform, audioMgr, settings, state, dialogue);

            // Story Engine
            VNStoryRunner runner = CreateChildComponent<VNStoryRunner>("StoryRunner");
            runner.Initialize(state, stage, dialogue, screens, audioMgr);

            // Wire callbacks between Dialogue toolbar, Screens, and StoryRunner
            dialogue.OnOpenLog = () => screens.OpenBacklogModal();
            dialogue.OnOpenSave = () => screens.OpenSaveLoadModal(true);
            dialogue.OnOpenLoad = () => screens.OpenSaveLoadModal(false);
            dialogue.OnOpenSettings = () => screens.OpenSettingsModal();

            screens.OnStartNewGame = () => runner.StartNewGame();
            screens.OnLoadGameState = loaded => runner.LoadSavedGame(loaded);
            screens.OnRestartScene = () => runner.RestartCurrentScene();
            screens.OnReturnToMainMenu = () => runner.StopToMainMenu();
        }

        private T CreateChildComponent<T>(string childName) where T : Component
        {
            GameObject go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }

        private void EnsureCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                cam = FindAnyObjectByType<Camera>();
            }
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                cam.orthographic = true;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                camGo.AddComponent<AudioListener>();
            }
            else
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                if (FindAnyObjectByType<AudioListener>() == null)
                {
                    cam.gameObject.AddComponent<AudioListener>();
                }
            }
        }

        private void EnsureEventSystem()
        {
            UnityEngine.EventSystems.EventSystem es = FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>();
            if (es == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                es = esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
            }

#if ENABLE_INPUT_SYSTEM
            if (es.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>() == null)
            {
                UnityEngine.EventSystems.StandaloneInputModule oldMod = es.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
                if (oldMod != null) Destroy(oldMod);
                es.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }
#else
            if (es.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>() == null)
            {
                es.gameObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
#endif
        }
    }
}
