using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DoorQuiz.UI
{
    /// <summary>
    /// Sélecteur de langue EN | FR à deux pastilles pour le panneau Options.
    /// </summary>
    public sealed class LanguageSelectorUI : MonoBehaviour
    {
        [SerializeField] private Button enButton;
        [SerializeField] private Button frButton;
        [SerializeField] private Image enBackground;
        [SerializeField] private Image frBackground;
        [SerializeField] private TMP_Text enLabel;
        [SerializeField] private TMP_Text frLabel;

        private static readonly Color ActiveBg     = new Color(0.949f, 0.722f, 0.294f, 1f); // Gold #F2B84B
        private static readonly Color InactiveBg   = new Color(0.227f, 0.271f, 0.439f, 1f); // MutedBlue #3A4570
        private static readonly Color ActiveText   = new Color(0.078f, 0.106f, 0.176f, 1f); // Navy #141B2D
        private static readonly Color InactiveText = new Color(0.957f, 0.945f, 0.910f, 1f); // OffWhite #F4F1E8

        private void Awake()
        {
            if (enButton != null) enButton.onClick.AddListener(() => LocalizationManager.SetLanguage(LocalizationManager.English));
            if (frButton != null) frButton.onClick.AddListener(() => LocalizationManager.SetLanguage(LocalizationManager.French));
        }

        private void OnEnable()
        {
            LocalizationManager.LanguageChanged += OnLanguageChanged;
            RefreshVisuals();
        }

        private void OnDisable()
        {
            LocalizationManager.LanguageChanged -= OnLanguageChanged;
        }

        private void OnLanguageChanged(string _) => RefreshVisuals();

        private void RefreshVisuals()
        {
            bool isFr = LocalizationManager.CurrentLanguage == LocalizationManager.French;
            ApplyPill(enBackground, enLabel, !isFr);
            ApplyPill(frBackground, frLabel, isFr);
        }

        private static void ApplyPill(Image bg, TMP_Text lbl, bool active)
        {
            if (bg != null) bg.color = active ? ActiveBg : InactiveBg;
            if (lbl != null) lbl.color = active ? ActiveText : InactiveText;
        }
    }
}
