using System;
using System.Collections.Generic;
using UnityEngine;

namespace DoorQuiz
{
    /// <summary>
    /// Gestionnaire de localisation statique EN / FR sans dépendance externe.
    /// Langue persistée dans PlayerPrefs ("DoorQuiz.Language", défaut "en").
    /// </summary>
    public static class LocalizationManager
    {
        public const string LanguagePrefKey = "DoorQuiz.Language";
        public const string English = "en";
        public const string French = "fr";

        public static event Action<string> LanguageChanged;

        private static string currentLanguage;

        public static string CurrentLanguage
        {
            get
            {
                if (string.IsNullOrEmpty(currentLanguage))
                {
                    string saved = PlayerPrefs.GetString(LanguagePrefKey, English);
                    currentLanguage = Normalize(saved);
                }
                return currentLanguage;
            }
        }

        private static readonly Dictionary<string, string> EnTable = new Dictionary<string, string>
        {
            // Main Menu
            { "menu.subtitle", "Three doors. One correct answer." },
            { "menu.play", "PLAY" },
            { "menu.continue", "CONTINUE" },
            { "menu.options", "OPTIONS" },
            { "menu.quit", "QUIT" },
            { "menu.footer", "University project · Unity · v0.1" },

            // Options
            { "options.title", "OPTIONS" },
            { "options.subtitle", "CUSTOMIZE YOUR EXPERIENCE" },
            { "options.audio", "AUDIO" },
            { "options.master", "Master Volume" },
            { "options.music", "Music Volume" },
            { "options.sfx", "SFX Volume" },
            { "options.gameplay", "GAMEPLAY" },
            { "options.sensitivity", "Mouse Sensitivity" },
            { "options.sensitivity.sub", "In-game cursor speed" },
            { "options.inverty", "Invert Y Axis" },
            { "options.display", "DISPLAY" },
            { "options.fullscreen", "Fullscreen" },
            { "options.resolution", "Resolution" },
            { "options.language", "Language" },
            { "options.back", "BACK" },
            { "status.enabled", "Enabled" },
            { "status.disabled", "Disabled" },

            // Pause Menu
            { "pause.title", "PAUSE" },
            { "pause.resume", "RESUME" },
            { "pause.restart", "RESTART" },
            { "pause.options", "OPTIONS" },
            { "pause.quit", "QUIT" },
            { "pause.hint", "Resume game" },

            // Confirmations
            { "confirm.cancel", "CANCEL" },
            { "confirm.confirm", "CONFIRM" },
            { "confirm.restart.title", "RESTART?" },
            { "confirm.restart.body", "Your current progress will be lost and the game will start again from question one." },
            { "confirm.quit.title", "QUIT?" },
            { "confirm.quit.body", "You will go back to the main menu. Unsaved progress will be lost." },
        };

        private static readonly Dictionary<string, string> FrTable = new Dictionary<string, string>
        {
            // Main Menu
            { "menu.subtitle", "Trois portes. Une seule bonne réponse." },
            { "menu.play", "JOUER" },
            { "menu.continue", "CONTINUER" },
            { "menu.options", "OPTIONS" },
            { "menu.quit", "QUITTER" },
            { "menu.footer", "Projet universitaire · Unity · v0.1" },

            // Options
            { "options.title", "OPTIONS" },
            { "options.subtitle", "PERSONNALISEZ VOTRE EXPÉRIENCE" },
            { "options.audio", "AUDIO" },
            { "options.master", "Volume principal" },
            { "options.music", "Musique" },
            { "options.sfx", "Effets sonores" },
            { "options.gameplay", "JEU" },
            { "options.sensitivity", "Sensibilité de la souris" },
            { "options.sensitivity.sub", "Vitesse du curseur en jeu" },
            { "options.inverty", "Inverser l'axe Y" },
            { "options.display", "AFFICHAGE" },
            { "options.fullscreen", "Plein écran" },
            { "options.resolution", "Résolution" },
            { "options.language", "Langue" },
            { "options.back", "RETOUR" },
            { "status.enabled", "Activé" },
            { "status.disabled", "Désactivé" },

            // Pause Menu
            { "pause.title", "PAUSE" },
            { "pause.resume", "REPRENDRE" },
            { "pause.restart", "RECOMMENCER" },
            { "pause.options", "OPTIONS" },
            { "pause.quit", "QUITTER" },
            { "pause.hint", "Reprendre la partie" },

            // Confirmations
            { "confirm.cancel", "ANNULER" },
            { "confirm.confirm", "CONFIRMER" },
            { "confirm.restart.title", "RECOMMENCER ?" },
            { "confirm.restart.body", "Ta progression actuelle sera perdue et la partie repartira de la première question." },
            { "confirm.quit.title", "QUITTER ?" },
            { "confirm.quit.body", "Tu vas revenir au menu principal. Ta progression non sauvegardée sera perdue." },
        };

        public static void SetLanguage(string language)
        {
            string normalized = Normalize(language);
            if (CurrentLanguage == normalized && PlayerPrefs.HasKey(LanguagePrefKey))
                return;

            currentLanguage = normalized;
            PlayerPrefs.SetString(LanguagePrefKey, currentLanguage);
            PlayerPrefs.Save();
            LanguageChanged?.Invoke(currentLanguage);
        }

        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            var table = CurrentLanguage == French ? FrTable : EnTable;
            if (table.TryGetValue(key, out string val)) return val;
            if (EnTable.TryGetValue(key, out string fallback)) return fallback;
            return key;
        }

        private static string Normalize(string language)
        {
            return string.Equals(language, French, StringComparison.OrdinalIgnoreCase) ? French : English;
        }
    }
}
