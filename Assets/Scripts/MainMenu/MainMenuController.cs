using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace DoorQuiz.UI
{
    /// <summary>
    /// Controls the Door Quiz Main Menu and Options Menu navigation.
    /// Exposes UnityEvents so teammates can wire gameplay systems without modifying this script.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private CanvasGroup mainMenuGroup;
        [SerializeField] private CanvasGroup optionsGroup;

        [Header("Buttons")]
        [SerializeField] private UnityEngine.UI.Button playButton;
        [SerializeField] private UnityEngine.UI.Button continueButton;
        [SerializeField] private UnityEngine.UI.Button optionsButton;
        [SerializeField] private UnityEngine.UI.Button quitButton;

        [Header("Integration Events — Wire in Inspector")]
        public UnityEvent OnPlayClicked;
        public UnityEvent OnContinueClicked;
        public UnityEvent OnQuitClicked;

        [Header("Transition")]
        [SerializeField] private float transitionDuration = 0.25f;

        private Coroutine transitionCoroutine;

        private void Awake()
        {
            if (playButton != null) playButton.onClick.AddListener(() => OnPlayClicked?.Invoke());
            if (continueButton != null) continueButton.onClick.AddListener(() => OnContinueClicked?.Invoke());
            if (optionsButton != null) optionsButton.onClick.AddListener(ShowOptions);
            if (quitButton != null) quitButton.onClick.AddListener(QuitGame);

            ShowMainMenu(true);
        }

        /// <summary>
        /// Teammates can call this to enable or disable the CONTINUE button
        /// based on their own save system.
        /// </summary>
        public void SetContinueInteractable(bool interactable)
        {
            if (continueButton != null)
                continueButton.interactable = interactable;
        }

        public void ShowMainMenu() => ShowMainMenu(false);

        public void ShowOptions()
        {
            if (transitionCoroutine != null) StopCoroutine(transitionCoroutine);
            transitionCoroutine = StartCoroutine(CrossFade(mainMenuGroup, optionsGroup));
        }

        private void ShowMainMenu(bool instant)
        {
            if (instant)
            {
                SetGroup(mainMenuGroup, true);
                SetGroup(optionsGroup, false);
                return;
            }

            if (transitionCoroutine != null) StopCoroutine(transitionCoroutine);
            transitionCoroutine = StartCoroutine(CrossFade(optionsGroup, mainMenuGroup));
        }

        private IEnumerator CrossFade(CanvasGroup from, CanvasGroup to)
        {
            float elapsed = 0f;
            SetGroupInteractable(from, false);
            SetGroupInteractable(to, false);
            to.gameObject.SetActive(true);
            to.alpha = 0f;

            while (elapsed < transitionDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / transitionDuration);
                from.alpha = 1f - t;
                to.alpha = t;
                yield return null;
            }

            SetGroup(from, false);
            SetGroup(to, true);
            transitionCoroutine = null;
        }

        private static void SetGroup(CanvasGroup group, bool visible)
        {
            if (group == null) return;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
            group.gameObject.SetActive(visible);
        }

        private static void SetGroupInteractable(CanvasGroup group, bool interactable)
        {
            if (group == null) return;
            group.interactable = interactable;
            group.blocksRaycasts = interactable;
        }

        private void QuitGame()
        {
            OnQuitClicked?.Invoke();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
