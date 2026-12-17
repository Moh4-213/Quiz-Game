using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DoorQuiz.UI
{
    /// <summary>
    /// Contrôle le menu Pause en jeu (Échap / Start manette), la capture floutée du fond,
    /// les fenêtres de confirmation (Recommencer / Quitter) et le sous-menu Options.
    /// </summary>
    public sealed class PauseMenuController : MonoBehaviour
    {
        public bool IsPaused { get; private set; }

        public event Action Paused;
        public event Action Resumed;

        [Header("Navigation & Scènes")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private bool restoreCursorLock = true;

        [Header("Panneaux & Voiles")]
        [SerializeField] private CanvasGroup rootGroup;
        [SerializeField] private CanvasGroup pausePanelGroup;
        [SerializeField] private CanvasGroup optionsPanelGroup;
        [SerializeField] private CanvasGroup confirmModalGroup;
        [SerializeField] private Image dimOverlay;
        [SerializeField] private float pauseDimAlpha = 0.58f;
        [SerializeField] private float optionsDimAlpha = 0.74f;
        [SerializeField] private float fadeDuration = 0.18f;

        [Header("Fond flouté")]
        [SerializeField] private RawImage blurredBackdrop;
        [SerializeField, Range(2, 16)] private int downsampleFactor = 6;

        [Header("Boutons Pause")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button quitButton;

        [Header("Options")]
        [SerializeField] private Button optionsBackButton;

        [Header("Fenêtre de confirmation")]
        [SerializeField] private TMP_Text confirmTitleText;
        [SerializeField] private TMP_Text confirmBodyText;
        [SerializeField] private Button confirmCancelButton;
        [SerializeField] private Button confirmOkButton;

        [Header("Événements d'intégration (Inspector)")]
        public UnityEvent OnResumeClicked;
        public UnityEvent OnRestartConfirmed;
        public UnityEvent OnOptionsClicked;
        public UnityEvent OnQuitConfirmed;

        private enum PendingAction { None, Restart, Quit }
        private enum SubView { None, Pause, Options }

        private InputAction toggleAction;
        private SubView currentView = SubView.None;
        private PendingAction pendingAction = PendingAction.None;

        private CursorLockMode prevLockMode;
        private bool prevCursorVisible;
        private bool savedCursorState;

        private RenderTexture fullScreenRT;
        private RenderTexture blurredRT;
        private Coroutine transitionCoroutine;
        private Coroutine captureCoroutine;

        private const string RestartTitle = "RECOMMENCER ?";
        private const string RestartBody = "Ta progression actuelle sera perdue et la partie repartira de la première question.";
        private const string QuitTitle = "QUITTER ?";
        private const string QuitBody = "Tu vas revenir au menu principal. Ta progression non sauvegardée sera perdue.";

        private void Awake()
        {
            if (EventSystem.current == null && FindAnyObjectByType<EventSystem>() == null)
            {
                Debug.LogWarning("Door Quiz PauseMenu : Aucun EventSystem trouvé dans la scène. Les boutons ne seront pas cliquables.", this);
            }

            toggleAction = new InputAction("PauseToggle", InputActionType.Button);
            toggleAction.AddBinding("<Keyboard>/escape");
            toggleAction.AddBinding("<Gamepad>/start");
            toggleAction.performed += OnToggleInput;

            if (resumeButton != null) resumeButton.onClick.AddListener(HandleResumeClicked);
            if (restartButton != null) restartButton.onClick.AddListener(() => OpenConfirm(PendingAction.Restart));
            if (optionsButton != null) optionsButton.onClick.AddListener(OpenOptions);
            if (quitButton != null) quitButton.onClick.AddListener(() => OpenConfirm(PendingAction.Quit));
            if (optionsBackButton != null) optionsBackButton.onClick.AddListener(ReturnFromOptions);
            if (confirmCancelButton != null) confirmCancelButton.onClick.AddListener(CloseConfirm);
            if (confirmOkButton != null) confirmOkButton.onClick.AddListener(ConfirmPendingAction);

            HideImmediate();
        }

        private void OnEnable()
        {
            toggleAction?.Enable();
        }

        private void OnDisable()
        {
            toggleAction?.Disable();
            if (IsPaused)
            {
                Time.timeScale = 1f;
                RestoreCursorIfNeeded();
                IsPaused = false;
            }
        }

        private void OnDestroy()
        {
            if (IsPaused)
            {
                Time.timeScale = 1f;
                RestoreCursorIfNeeded();
                IsPaused = false;
            }

            if (toggleAction != null)
            {
                toggleAction.performed -= OnToggleInput;
                toggleAction.Dispose();
                toggleAction = null;
            }

            ReleaseRenderTextures();
        }

        public void Toggle()
        {
            if (IsPaused) Resume();
            else Pause();
        }

        public void Pause()
        {
            if (IsPaused) return;

            IsPaused = true;
            currentView = SubView.Pause;
            pendingAction = PendingAction.None;

            prevLockMode = Cursor.lockState;
            prevCursorVisible = Cursor.visible;
            savedCursorState = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (captureCoroutine != null) StopCoroutine(captureCoroutine);
            captureCoroutine = StartCoroutine(CaptureAndShowPauseRoutine());

            Paused?.Invoke();
        }

        public void Resume()
        {
            if (!IsPaused) return;

            IsPaused = false;
            currentView = SubView.None;
            pendingAction = PendingAction.None;

            if (captureCoroutine != null)
            {
                StopCoroutine(captureCoroutine);
                captureCoroutine = null;
            }

            Time.timeScale = 1f;
            RestoreCursorIfNeeded();
            HideImmediate();

            Resumed?.Invoke();
        }

        private void HandleResumeClicked()
        {
            OnResumeClicked?.Invoke();
            Resume();
        }

        private void OnToggleInput(InputAction.CallbackContext ctx)
        {
            if (!IsPaused)
            {
                Pause();
                return;
            }

            if (pendingAction != PendingAction.None)
            {
                CloseConfirm();
                return;
            }

            if (currentView == SubView.Options)
            {
                ReturnFromOptions();
                return;
            }

            Resume();
        }

        private IEnumerator CaptureAndShowPauseRoutine()
        {
            // Capture avant de figer Time.timeScale et avant d'afficher l'overlay Pause
            if (blurredBackdrop != null) blurredBackdrop.enabled = false;
            yield return new WaitForEndOfFrame();

            TryCaptureBlurredBackground();

            Time.timeScale = 0f;
            ShowPauseOverlay();
            captureCoroutine = null;
        }

        private void TryCaptureBlurredBackground()
        {
            if (blurredBackdrop == null) return;

            int w = Mathf.Max(1, Screen.width);
            int h = Mathf.Max(1, Screen.height);
            int factor = Mathf.Max(2, downsampleFactor);
            int smallW = Mathf.Max(4, w / factor);
            int smallH = Mathf.Max(4, h / factor);

            try
            {
                EnsureRenderTexture(ref fullScreenRT, w, h, FilterMode.Bilinear);
                EnsureRenderTexture(ref blurredRT, smallW, smallH, FilterMode.Bilinear);

                ScreenCapture.CaptureScreenshotIntoRenderTexture(fullScreenRT);
                Graphics.Blit(fullScreenRT, blurredRT);

                blurredBackdrop.texture = blurredRT;
                // CaptureScreenshotIntoRenderTexture produit une texture orientée différemment selon la plateforme graphique
                blurredBackdrop.uvRect = SystemInfo.graphicsUVStartsAtTop
                    ? new Rect(0f, 1f, 1f, -1f)
                    : new Rect(0f, 0f, 1f, 1f);
                blurredBackdrop.color = Color.white;
                blurredBackdrop.enabled = true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Door Quiz PauseMenu : Capture d'écran impossible, affichage du voile seul ({ex.Message}).", this);
                blurredBackdrop.enabled = false;
            }
        }

        private static void EnsureRenderTexture(ref RenderTexture rt, int w, int h, FilterMode filter)
        {
            if (rt != null && (rt.width != w || rt.height != h))
            {
                rt.Release();
                Destroy(rt);
                rt = null;
            }

            if (rt == null)
            {
                rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32)
                {
                    filterMode = filter,
                    wrapMode = TextureWrapMode.Clamp
                };
                rt.Create();
            }
        }

        private void ReleaseRenderTextures()
        {
            if (fullScreenRT != null) { fullScreenRT.Release(); Destroy(fullScreenRT); fullScreenRT = null; }
            if (blurredRT != null) { blurredRT.Release(); Destroy(blurredRT); blurredRT = null; }
        }

        private void ShowPauseOverlay()
        {
            if (rootGroup != null)
            {
                rootGroup.gameObject.SetActive(true);
                rootGroup.alpha = 1f;
                rootGroup.interactable = true;
                rootGroup.blocksRaycasts = true;
            }

            SetGroup(confirmModalGroup, false);
            SetGroup(optionsPanelGroup, false);
            SetGroup(pausePanelGroup, true);
            SetDimAlpha(pauseDimAlpha);
        }

        private void HideImmediate()
        {
            if (transitionCoroutine != null)
            {
                StopCoroutine(transitionCoroutine);
                transitionCoroutine = null;
            }

            SetGroup(confirmModalGroup, false);
            SetGroup(optionsPanelGroup, false);
            SetGroup(pausePanelGroup, false);
            SetGroup(rootGroup, false);
            if (blurredBackdrop != null) blurredBackdrop.enabled = false;
        }

        private void OpenOptions()
        {
            if (!IsPaused || currentView == SubView.Options) return;

            currentView = SubView.Options;
            OnOptionsClicked?.Invoke();

            if (transitionCoroutine != null) StopCoroutine(transitionCoroutine);
            transitionCoroutine = StartCoroutine(TransitionPanels(pausePanelGroup, optionsPanelGroup, optionsDimAlpha));
        }

        private void ReturnFromOptions()
        {
            if (!IsPaused || currentView != SubView.Options) return;

            currentView = SubView.Pause;
            if (transitionCoroutine != null) StopCoroutine(transitionCoroutine);
            transitionCoroutine = StartCoroutine(TransitionPanels(optionsPanelGroup, pausePanelGroup, pauseDimAlpha));
        }

        private void OpenConfirm(PendingAction action)
        {
            if (!IsPaused) return;
            pendingAction = action;

            if (confirmTitleText != null)
                confirmTitleText.text = LocalizationManager.Get(action == PendingAction.Restart ? "confirm.restart.title" : "confirm.quit.title");
            if (confirmBodyText != null)
                confirmBodyText.text = LocalizationManager.Get(action == PendingAction.Restart ? "confirm.restart.body" : "confirm.quit.body");

            SetGroup(confirmModalGroup, true);
        }

        private void CloseConfirm()
        {
            pendingAction = PendingAction.None;
            SetGroup(confirmModalGroup, false);
        }

        private void ConfirmPendingAction()
        {
            PendingAction action = pendingAction;
            CloseConfirm();

            if (action == PendingAction.Restart)
            {
                IsPaused = false;
                Time.timeScale = 1f;
                RestoreCursorIfNeeded();
                OnRestartConfirmed?.Invoke();
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            else if (action == PendingAction.Quit)
            {
                IsPaused = false;
                Time.timeScale = 1f;
                RestoreCursorIfNeeded();
                OnQuitConfirmed?.Invoke();
                if (!string.IsNullOrWhiteSpace(mainMenuSceneName))
                    SceneManager.LoadScene(mainMenuSceneName);
            }
        }

        private IEnumerator TransitionPanels(CanvasGroup from, CanvasGroup to, float targetDimAlpha)
        {
            float elapsed = 0f;
            float startDim = dimOverlay != null ? dimOverlay.color.a : targetDimAlpha;

            if (from != null) { from.interactable = false; from.blocksRaycasts = false; }
            if (to != null)
            {
                to.gameObject.SetActive(true);
                to.alpha = 0f;
                to.interactable = false;
                to.blocksRaycasts = false;
            }

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, fadeDuration));
                if (from != null) from.alpha = 1f - t;
                if (to != null) to.alpha = t;
                SetDimAlpha(Mathf.Lerp(startDim, targetDimAlpha, t));
                yield return null;
            }

            SetGroup(from, false);
            SetGroup(to, true);
            SetDimAlpha(targetDimAlpha);
            transitionCoroutine = null;
        }

        private void SetDimAlpha(float alpha)
        {
            if (dimOverlay == null) return;
            Color c = dimOverlay.color;
            c.a = alpha;
            dimOverlay.color = c;
        }

        private void RestoreCursorIfNeeded()
        {
            if (!restoreCursorLock || !savedCursorState) return;
            Cursor.lockState = prevLockMode;
            Cursor.visible = prevCursorVisible;
            savedCursorState = false;
        }

        private static void SetGroup(CanvasGroup group, bool visible)
        {
            if (group == null) return;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
            group.gameObject.SetActive(visible);
        }
    }
}
