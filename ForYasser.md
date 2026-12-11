# Checklist d'intégration UI — Pour Yasser

Guide rapide pour brancher le gameplay, la sauvegarde et les scènes sur les menus livrés (`Unity 6000.6.11f1`, namespace `DoorQuiz.UI` / `DoorQuiz`).

---

## 1. Build Settings (*File > Build Settings*)
- Ajouter **`Assets/MainMenu.unity`** (index `0`) et vos scènes de jeu.
- **Ne pas ajouter** `Assets/UI/PauseMenu/Test/PauseMenuTest.unity` (scène de test uniquement).

## 2. Menu Principal (`Assets/MainMenu.unity`)
Sélectionner le GameObject **`MainMenuController`** dans la hiérarchie :
- **Inspector (`UnityEvent`)** :
  - `OnPlayClicked` → charger la scène de niveau 1.
  - `OnContinueClicked` → charger la sauvegarde puis la scène correspondante.
  - `OnQuitClicked` → optionnel (l'application se ferme déjà automatiquement après l'événement).
- **Activer / griser le bouton `CONTINUE` depuis le code** :
  ```csharp
  FindAnyObjectByType<DoorQuiz.UI.MainMenuController>()?.SetContinueInteractable(hasSave);
  ```

## 3. Menu Options (`OptionsMenuController`)
Les réglages sont persistés automatiquement via `PlayerPrefs`. Lecture et abonnement depuis n'importe quel script :
- **Valeurs (`0..1` pour les sliders)** :
  - `OptionsMenuController.MasterVolume` *(applique déjà `AudioListener.volume`)*
  - `OptionsMenuController.MusicVolume`
  - `OptionsMenuController.SfxVolume`
  - `OptionsMenuController.MouseSensitivity`
  - `OptionsMenuController.InvertMouseY` (`bool`)
- **Événements statiques** : `MasterVolumeChanged`, `MusicVolumeChanged`, `SfxVolumeChanged`, `SensitivityChanged`, `InvertYChanged`.
- *(Plein écran et résolution appliquent déjà `Screen.fullScreenMode` et `Screen.SetResolution`.)*

## 4. Menu Pause (`Assets/UI/PauseMenu/PauseMenu.prefab`)
- Glisser **`PauseMenu.prefab`** dans chaque scène de jeu (`Canvas` avec `sortingOrder = 100`).
- **API `PauseMenuController`** :
  - Propriété : `pauseMenu.IsPaused` (`bool`) — à vérifier dans vos scripts joueur/caméra pour bloquer les mouvements en pause.
  - Événements C# : `Paused`, `Resumed`.
  - Méthodes publiques : `Pause()`, `Resume()`, `Toggle()`.
  - `UnityEvent`s (Inspector) : `OnResumeClicked`, `OnRestartConfirmed`, `OnOptionsClicked`, `OnQuitConfirmed`.
  - Scène chargée sur `CONFIRMER` (Quitter) : champ sérialisé `mainMenuSceneName` (défaut : `"MainMenu"`).

## 5. Langue EN / FR (`LocalizationManager`)
- Le sélecteur `EN | FR` dans Options change immédiatement la langue des menus et la sauvegarde dans `PlayerPrefs`.
- Pour vos textes gameplay (questions, HUD) :
  ```csharp
  string txt = DoorQuiz.LocalizationManager.Get("ma.cle"); // ou vérifier CurrentLanguage ("en" / "fr")
  DoorQuiz.LocalizationManager.LanguageChanged += lang => { /* rafraîchir le HUD */ };
  ```

## 6. Pièges à éviter
- **Un seul `EventSystem` par scène** : le prefab `PauseMenu.prefab` n'en contient pas (il affiche un avertissement console s'il en manque un).
- **`Time.timeScale`** : mis à `0` en pause et remis à `1` à la reprise, au redémarrage, au retour menu et dans `OnDisable`/`OnDestroy`. Utiliser `Time.unscaledDeltaTime` pour toute animation pendant la pause.
- **Curseur** : déverrouillé (`CursorLockMode.None`, visible) en pause ; l'état d'avant pause est restauré à la reprise si `restoreCursorLock` est coché.

## 7. Non vérifié lors de la validation automatisée
- Touche **Start** d'une manette physique (`<Gamepad>/start`).
- Chargement effectif de la scène `MainMenu` après clic sur **CONFIRMER** dans la fenêtre Quitter.
