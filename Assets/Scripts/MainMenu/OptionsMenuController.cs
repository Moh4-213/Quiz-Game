using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace DoorQuiz.UI
{
    /// <summary>
    /// Owns persistent menu settings via PlayerPrefs.
    /// Gameplay and audio systems can subscribe to the public events
    /// or read the public properties without this menu depending on their concrete implementation.
    /// </summary>
    public sealed class OptionsMenuController : MonoBehaviour
    {
        // --- PlayerPrefs keys (public so teammates can read them directly) ---
        public const string MasterVolumeKey = "DoorQuiz.MasterVolume";
        public const string MusicVolumeKey = "DoorQuiz.MusicVolume";
        public const string SfxVolumeKey = "DoorQuiz.SfxVolume";
        public const string SensitivityKey = "DoorQuiz.MouseSensitivity";
        public const string InvertYKey = "DoorQuiz.InvertMouseY";
        public const string FullscreenKey = "DoorQuiz.Fullscreen";
        public const string ResWidthKey = "DoorQuiz.ResolutionWidth";
        public const string ResHeightKey = "DoorQuiz.ResolutionHeight";
        public GameObject options;
        // --- Static events for integration ---
        public static event Action<float> MasterVolumeChanged;
        public static event Action<float> MusicVolumeChanged;
        public static event Action<float> SfxVolumeChanged;
        public static event Action<float> SensitivityChanged;
        public static event Action<bool> InvertYChanged;

        // --- Static read-only properties ---
        public static float MasterVolume => PlayerPrefs.GetFloat(MasterVolumeKey, 0.8f);
        public static float MusicVolume => PlayerPrefs.GetFloat(MusicVolumeKey, 0.6f);
        public static float SfxVolume => PlayerPrefs.GetFloat(SfxVolumeKey, 1f);
        public static float MouseSensitivity => PlayerPrefs.GetFloat(SensitivityKey, 0.45f);
        public static bool InvertMouseY => PlayerPrefs.GetInt(InvertYKey, 0) == 1;

        // --- Serialized fields (wired by the builder) ---
        [Header("Audio")]
        [SerializeField] private UnityEngine.UI.Slider masterVolumeSlider;
        [SerializeField] private UnityEngine.UI.Slider musicVolumeSlider;
        [SerializeField] private UnityEngine.UI.Slider sfxVolumeSlider;
        [SerializeField] private TMP_Text masterVolumeValue;
        [SerializeField] private TMP_Text musicVolumeValue;
        [SerializeField] private TMP_Text sfxVolumeValue;

        [Header("Gameplay")]
        [SerializeField] private UnityEngine.UI.Slider mouseSensitivitySlider;
        [SerializeField] private UnityEngine.UI.Toggle invertYToggle;
        [SerializeField] private TMP_Text mouseSensitivityValue;
        [SerializeField] private TMP_Text invertYStatusLabel;

        [Header("Display")]
        [SerializeField] private UnityEngine.UI.Toggle fullscreenToggle;
        [SerializeField] private TMP_Dropdown resolutionDropdown;
        [SerializeField] private TMP_Text fullscreenStatusLabel;

        [Header("Navigation")]
        [SerializeField] private MainMenuController menuController;

        private readonly List<Resolution> resolutions = new();
        private bool isLoading;

        private void Awake()
        {
            PopulateResolutions();
            LoadSettings();
            RegisterListeners();
            LocalizationManager.LanguageChanged += OnLanguageChanged;
        }

        private void OnDestroy()
        {
            UnregisterListeners();
            LocalizationManager.LanguageChanged -= OnLanguageChanged;
        }

        private void OnLanguageChanged(string _) => RefreshStatusLabels();

        private void RefreshStatusLabels()
        {
            if (invertYStatusLabel != null && invertYToggle != null)
                invertYStatusLabel.text = LocalizationManager.Get(invertYToggle.isOn ? "status.enabled" : "status.disabled");
            if (fullscreenStatusLabel != null && fullscreenToggle != null)
                fullscreenStatusLabel.text = LocalizationManager.Get(fullscreenToggle.isOn ? "status.enabled" : "status.disabled");
        }

        // ----- Listeners -----
        private void RegisterListeners()
        {
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolume);
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolume);
            sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolume);
            mouseSensitivitySlider.onValueChanged.AddListener(OnSensitivity);
            invertYToggle.onValueChanged.AddListener(OnInvertY);
            fullscreenToggle.onValueChanged.AddListener(OnFullscreen);
            resolutionDropdown.onValueChanged.AddListener(OnResolution);
        }

        private void UnregisterListeners()
        {
            masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolume);
            musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolume);
            sfxVolumeSlider.onValueChanged.RemoveListener(OnSfxVolume);
            mouseSensitivitySlider.onValueChanged.RemoveListener(OnSensitivity);
            invertYToggle.onValueChanged.RemoveListener(OnInvertY);
            fullscreenToggle.onValueChanged.RemoveListener(OnFullscreen);
            resolutionDropdown.onValueChanged.RemoveListener(OnResolution);
        }

        // ----- Handlers -----
        private void OnMasterVolume(float v)
        {
            AudioListener.volume = v;
            SaveFloat(MasterVolumeKey, v);
            Pct(masterVolumeValue, v);
            MasterVolumeChanged?.Invoke(v);
        }

        private void OnMusicVolume(float v)
        {
            SaveFloat(MusicVolumeKey, v);
            Pct(musicVolumeValue, v);
            MusicVolumeChanged?.Invoke(v);
        }

        private void OnSfxVolume(float v)
        {
            SaveFloat(SfxVolumeKey, v);
            Pct(sfxVolumeValue, v);
            SfxVolumeChanged?.Invoke(v);
        }

        private void OnSensitivity(float v)
        {
            SaveFloat(SensitivityKey, v);
            mouseSensitivityValue.text = $"{Mathf.RoundToInt(v * 100f)}%";
            SensitivityChanged?.Invoke(v);
        }

        private void OnInvertY(bool v)
        {
            PlayerPrefs.SetInt(InvertYKey, v ? 1 : 0);
            PlayerPrefs.Save();
            RefreshStatusLabels();
            InvertYChanged?.Invoke(v);
        }

        private void OnFullscreen(bool v)
        {
            Screen.fullScreenMode = v ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            PlayerPrefs.SetInt(FullscreenKey, v ? 1 : 0);
            PlayerPrefs.Save();
            RefreshStatusLabels();
        }

        private void OnResolution(int idx)
        {
            if (isLoading || idx < 0 || idx >= resolutions.Count) return;
            Resolution r = resolutions[idx];
            Screen.SetResolution(r.width, r.height, Screen.fullScreenMode);
            PlayerPrefs.SetInt(ResWidthKey, r.width);
            PlayerPrefs.SetInt(ResHeightKey, r.height);
            PlayerPrefs.Save();
        }

        public void OnBackButton()
        {
            if (menuController != null) menuController.ShowMainMenu();
            options.SetActive(false);


        }

        // ----- Load / Populate -----
        private void LoadSettings()
        {
            isLoading = true;
            masterVolumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(MasterVolumeKey, 0.8f));
            musicVolumeSlider.SetValueWithoutNotify(MusicVolume);
            sfxVolumeSlider.SetValueWithoutNotify(SfxVolume);
            mouseSensitivitySlider.SetValueWithoutNotify(MouseSensitivity);
            invertYToggle.SetIsOnWithoutNotify(InvertMouseY);
            fullscreenToggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1);
            RefreshStatusLabels();

            AudioListener.volume = masterVolumeSlider.value;
            Pct(masterVolumeValue, masterVolumeSlider.value);
            Pct(musicVolumeValue, musicVolumeSlider.value);
            Pct(sfxVolumeValue, sfxVolumeSlider.value);
            mouseSensitivityValue.text = $"{Mathf.RoundToInt(mouseSensitivitySlider.value * 100f)}%";

            SelectSavedResolution();
            isLoading = false;
        }

        private void PopulateResolutions()
        {
            resolutions.Clear();
            resolutionDropdown.ClearOptions();
            var labels = new List<string>();
            var seen = new HashSet<string>();
            foreach (Resolution r in Screen.resolutions)
            {
                string key = $"{r.width}x{r.height}";
                if (!seen.Add(key)) continue;
                resolutions.Add(r);
                labels.Add($"{r.width} × {r.height}");
            }
            if (resolutions.Count == 0)
            {
                resolutions.Add(Screen.currentResolution);
                labels.Add($"{Screen.currentResolution.width} × {Screen.currentResolution.height}");
            }
            resolutionDropdown.AddOptions(labels);
        }

        private void SelectSavedResolution()
        {
            int w = PlayerPrefs.GetInt(ResWidthKey, Screen.currentResolution.width);
            int h = PlayerPrefs.GetInt(ResHeightKey, Screen.currentResolution.height);
            int idx = resolutions.FindIndex(r => r.width == w && r.height == h);
            resolutionDropdown.SetValueWithoutNotify(idx >= 0 ? idx : 0);
            resolutionDropdown.RefreshShownValue();
        }

        // ----- Helpers -----
        private static void Pct(TMP_Text label, float v) => label.text = $"{Mathf.RoundToInt(v * 100f)}%";

        private static void SaveFloat(string key, float v)
        {
            PlayerPrefs.SetFloat(key, v);
            PlayerPrefs.Save();
        }
    }
}
