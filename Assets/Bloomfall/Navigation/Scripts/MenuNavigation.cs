using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Bloomfall.Navigation
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class MenuNavigation : MonoBehaviour
    {
        public const string OpeningScene = "Assets/Bloomfall/Navigation/Scenes/BloomfallOpening.unity";
        [SerializeField] private string prologueScenePath = "Assets/Bloomfall/Opening/BloomfallOpening.unity";
        [SerializeField] private string[] chapterScenePaths =
        {
            "Assets/Scenes/Cave.unity",
            "Assets/Bloomfall/DrownedGarden/Scenes/DrownedGarden.unity",
            "Assets/FrozenSanctuary.unity",
            "Assets/Scenes/woods.unity",
            "Assets/Scenes/SampleScene.unity",
            "Assets/Scenes/SKY GARDEN.unity",
        };

        [SerializeField] private AudioClip menuMusic = null;
        [SerializeField] private Texture2D frozenPreview = null;

        private static MenuNavigation instance;
        private readonly PauseMenuManager pause = new PauseMenuManager();
        private RectTransform canvasRoot;
        private AudioSource menuAudio;
        private AudioListener menuListener;
        private Action checkpointRestart;
        private bool fromPauseSubmenu;
        private bool results;
        private bool returnToMainMenu;
        private string freshScene;
        private int activeChapter = -1;
        private bool inPrologue;
        private CanvasGroup page;
        private Text notice;
        private bool busy;
        private bool InGameplay => inPrologue || activeChapter >= 0;

        public static bool ManagesGameplay => instance && instance.InGameplay;
        public static bool FreshChapterEntry => ManagesGameplay &&
            SceneManager.GetActiveScene().path == instance.freshScene;

        public static void RegisterCheckpoint(Action restart)
        {
            if (ManagesGameplay) instance.checkpointRestart = restart;
        }

        public static bool CompleteChapter(bool seed, bool restored, string nextSceneOverride = null)
        {
            if (!ManagesGameplay || instance.activeChapter < 0) return false;
            return instance.ShowResults(seed, restored, nextSceneOverride);
        }

        public static void CompletePrologue() => TryCompletePrologue();

        public static bool TryCompletePrologue()
        {
            if (!ManagesGameplay || !instance.inPrologue || instance.busy || instance.chapterScenePaths.Length == 0) return false;
            GameProgressManager.CompletePrologue();
            instance.Load(instance.chapterScenePaths[0], "The first level is unavailable in this build.", true);
            return true;
        }

        private void Awake()
        {
            if (instance && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
            Array.Resize(ref chapterScenePaths, GameProgressManager.Count);
            if (menuMusic)
            {
                menuAudio = gameObject.AddComponent<AudioSource>();
                menuAudio.clip = menuMusic;
                menuAudio.loop = true;
                menuAudio.volume = .6f;
                menuListener = gameObject.AddComponent<AudioListener>();
                menuListener.enabled = false;
                AudioSettingsManager.Bind(menuAudio, null);
            }
            EnsureOpeningCamera();
            SceneManager.sceneLoaded += SceneLoaded;
            var canvas = MenuUI.Rect(transform, "Bloomfall Canvas", 0, 0, 1, 1);
            var overlay = canvas.gameObject.AddComponent<Canvas>();
            overlay.renderMode = RenderMode.ScreenSpaceOverlay;
            overlay.sortingOrder = 20000;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = .5f;
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            canvasRoot = canvas;
            var activeScene = SceneManager.GetActiveScene();
            if (activeScene.path == OpeningScene)
                SceneLoaded(activeScene, LoadSceneMode.Single);
        }

        private static void EnsureOpeningCamera()
        {
            if (FindObjectOfType<Camera>()) return;

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = MenuUI.Ink;
        }

        private void Start()
        {
            if (instance != this) return;
            SettingsManager.ApplySavedDisplay();
        }

        private void OnDestroy()
        {
            if (instance != this) return;
            SceneManager.sceneLoaded -= SceneLoaded;
            pause.Reset();
            instance = null;
        }

        private void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single) return;
            bool opening = scene.path == OpeningScene;
            activeChapter = string.IsNullOrEmpty(scene.path) ? -1 : Array.IndexOf(chapterScenePaths, scene.path);
            inPrologue = !string.IsNullOrEmpty(prologueScenePath) && scene.path == prologueScenePath;
            if (scene.path != freshScene) freshScene = null;
            checkpointRestart = null;
            fromPauseSubmenu = false;
            results = false;
            pause.Reset();
            if (menuAudio)
            {
                menuListener.enabled = opening && !FindOtherAudioListener();
                if (opening) menuAudio.Play();
                else menuAudio.Stop();
            }
            if ((opening || InGameplay) && !FindObjectOfType<EventSystem>())
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            if (opening)
            {
                BuildOpening(!returnToMainMenu);
                returnToMainMenu = false;
            }
            else
            {
                ClearPage();
            }
        }

        private bool FindOtherAudioListener()
        {
            foreach (var listener in FindObjectsOfType<AudioListener>())
                if (listener != menuListener && listener.isActiveAndEnabled) return true;
            return false;
        }

        private void Update()
        {
            if (!InGameplay || busy || results || !Input.GetKeyDown(KeyCode.Escape)) return;
            if (!pause.IsPaused)
            {
                if (Time.timeScale <= 0) return;
                pause.Pause();
                BuildPause();
            }
            else if (fromPauseSubmenu)
            {
                BuildPause();
            }
            else
            {
                Resume();
            }
        }

        private void BuildPause()
        {
            fromPauseSubmenu = false;
            pause.Build(Interior("Paused", true), Resume, checkpointRestart == null ? null : (Action)RestartCheckpoint,
                OpenOptions, OpenControls, ReturnToMainMenu);
            notice = MenuUI.Label(MenuUI.Rect(page.transform, "Status", .30f, .07f, .40f, .07f),
                checkpointRestart == null ? "No checkpoint is available in this scene." : "", 18);
            SelectFirstButton();
        }

        private void Resume()
        {
            pause.Resume();
            ClearPage();
        }

        private void RestartCheckpoint()
        {
            if (checkpointRestart == null) return;
            checkpointRestart.Invoke();
            Resume();
        }

        private void ReturnToMainMenu()
        {
            if (busy) return;
            returnToMainMenu = true;
            Load(OpeningScene, "Bloomfall Opening is unavailable in this build.");
        }

        private bool ShowResults(bool seed, bool restored, string nextSceneOverride = null)
        {
            if (results) return true;
            if (busy) return false;
            results = true;
            int chapter = activeChapter;
            GameProgressManager.RecordCompletion(chapter, seed, restored);
            pause.Pause();
            if (string.IsNullOrWhiteSpace(nextSceneOverride))
            {
                if (chapter == 4)
                    nextSceneOverride = "Assets/Bloomfall/CityToSky/JourneyToSkyGarden.unity";
                else if (chapter == 5)
                    nextSceneOverride = "Assets/Bloomfall/Finale/BloomfallRestored.unity";
            }

            int next = chapter + 1;
            string nextPath = !string.IsNullOrWhiteSpace(nextSceneOverride)
                ? nextSceneOverride
                : next < chapterScenePaths.Length ? chapterScenePaths[next] : "";
            bool nextChapterUnlocked = next >= chapterScenePaths.Length || GameProgressManager.Unlocked(next);
            bool nextReady = nextChapterUnlocked && GameProgressManager.BuildIndex(nextPath) >= 0;
            ResultsManager.Build(Interior("Results"), chapter, seed, restored, nextReady,
                () => { if (nextReady) Load(nextPath, "The next story scene is unavailable.", true); },
                () => Load(chapterScenePaths[chapter], "This chapter is unavailable.", true), ReturnToMainMenu);
            SelectFirstButton();
            return true;
        }

        public void OpenMainMenu() => ChangePage(() => BuildOpening(false));

        public void StartGame()
        {
            if (GameProgressManager.BuildIndex(prologueScenePath) >= 0)
            {
                Load(prologueScenePath, "Forgotten Garden prologue is unavailable in this build.");
                return;
            }

            // The Forgotten Garden scene is not in this project yet. Start at the
            // first playable chapter so the Start Game button remains usable.
            if (chapterScenePaths.Length > 0 &&
                GameProgressManager.BuildIndex(chapterScenePaths[0]) >= 0)
            {
                GameProgressManager.CompletePrologue();
                Load(chapterScenePaths[0], "Underground Roots is unavailable in this build.");
                return;
            }

            ShowNotice("No playable starting scene is available in this build.");
        }

        public void OpenChapters() => ChangePage(() =>
        {
            var root = Interior("Chapter Select");
            ChapterSelectionManager.Build(root, chapterScenePaths, frozenPreview, OpenChapter);
            MenuUI.Button(MenuUI.Rect(root, "Back", .055f, .055f, .16f, .065f), "Back", OpenMainMenu);
        });

        public void OpenOptions() => ChangePage(() =>
        {
            fromPauseSubmenu = pause.IsPaused;
            SettingsManager.Build(Interior("Settings"), BackFromSecondaryPage);
        });

        private void BackFromSecondaryPage()
        {
            if (pause.IsPaused) ChangePage(BuildPause);
            else OpenMainMenu();
        }

        public void OpenControls() => ChangePage(() =>
        {
            fromPauseSubmenu = pause.IsPaused;
            MainMenuManager.BuildControls(Interior("Controls"), BackFromSecondaryPage);
        });

        private void OpenChapter(int chapter)
        {
            if (GameProgressManager.Unlocked(chapter))
                Load(chapterScenePaths[chapter], "This chapter is unavailable in this build.");
        }

        private RectTransform Interior(string title, bool translucent = false)
        {
            var root = NewPage(title);
            MenuUI.Surface(root, translucent ? new Color32(18, 34, 26, 233) : MenuUI.Ink, true);
            MenuUI.Label(MenuUI.Rect(root, "Heading", .055f, .83f, .89f, .11f), title, 52).color = MenuUI.Gold;
            return root;
        }
        public void QuitGame() => Application.Quit();

        private void BuildOpening(bool title)
        {
            var root = NewPage(title ? "Title Screen" : "Main Menu");
            notice = MainMenuManager.BuildOpening(root, title, OpenMainMenu, StartGame, OpenChapters,
                OpenOptions, OpenControls, QuitGame);
            SelectFirstButton();
        }

        private void ClearPage()
        {
            if (page)
            {
                page.gameObject.SetActive(false);
                Destroy(page.gameObject);
            }
            page = null;
            notice = null;
        }

        private RectTransform NewPage(string name)
        {
            ClearPage();
            var root = MenuUI.Rect(canvasRoot, name, 0, 0, 1, 1);
            page = root.gameObject.AddComponent<CanvasGroup>();
            notice = null;
            return root;
        }

        private void ShowNotice(string message)
        {
            if (notice) notice.text = message;
            else Debug.LogWarning(message, this);
        }

        private void ChangePage(Action build)
        {
            if (!busy) StartCoroutine(SwapPage(build));
        }

        private IEnumerator SwapPage(Action build)
        {
            busy = true;
            if (page) yield return Fade(page, 0);
            build();
            if (page)
            {
                page.alpha = 0;
                yield return Fade(page, 1);
            }
            busy = false;
            SelectFirstButton();
        }

        private void SelectFirstButton()
        {
            if (!page || !EventSystem.current) return;
            foreach (var button in page.GetComponentsInChildren<Button>())
            {
                if (!button.interactable) continue;
                EventSystem.current.SetSelectedGameObject(button.gameObject);
                break;
            }
        }

        private static IEnumerator Fade(CanvasGroup group, float target)
        {
            group.interactable = false;
            float start = group.alpha;
            for (float elapsed = 0; elapsed < .16f; elapsed += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(start, target, elapsed / .16f);
                yield return null;
            }
            group.alpha = target;
            group.interactable = target > 0;
        }

        private void Load(string path, string unavailable, bool fresh = false)
        {
            if (busy) return;
            int index = GameProgressManager.BuildIndex(path);
            if (index < 0)
            {
                ShowNotice(unavailable);
                return;
            }
            freshScene = fresh ? path : null;
            StartCoroutine(LoadScene(index));
        }

        private IEnumerator LoadScene(int index)
        {
            busy = true;
            if (page) yield return Fade(page, 0);
            var operation = SceneManager.LoadSceneAsync(index, LoadSceneMode.Single);
            if (operation != null)
            {
                yield return operation;
            }
            else
            {
                if (page) yield return Fade(page, 1);
                returnToMainMenu = false;
                freshScene = null;
                ShowNotice("The scene could not be loaded.");
            }
            busy = false;
        }
    }
}
