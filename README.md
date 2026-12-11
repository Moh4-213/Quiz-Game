# Door Quiz — Main Menu & Options Menu (UI Handoff & Progression)

> **Statut actuel : Menus UI terminés et validés visuellement en Play Mode (Unity 6 `6000.6.11f1`, 0 erreur console).**
> Ce document sert de point de repère pour **l'équipe gameplay** (liaison des boutons et paramètres) et pour **toute autre IA** qui prendra la relève.

---

## 1. Où nous en sommes dans la progression

### Ce qui est TERMINÉ
- **Scène principale des menus** : [`Assets/MainMenu.unity`](Assets/MainMenu.unity) (enregistrée dans `EditorBuildSettings`).
- **Canvas interactif complet** (`DoorQuizCanvas`, `ScaleWithScreenSize` 1920×1080, `InputSystemUIInputModule`) :
  - **Main Menu (`MainMenuPanel`)** :
    - Décor fidèle à la direction artistique (fond `#141B2D`, halo radial, grille de perspective, faisceau lumineux au sol, 3 portes voûtées avec la porte centrale dorée `#F2B84B`).
    - Titre `DOOR QUIZ` (Lilita One), sous-titre `Three doors. One correct answer.` (Quicksand), séparateur doré.
    - **4 boutons interactifs** en anglais : `PLAY`, `CONTINUE`, `OPTIONS`, `QUIT`.
    - Animations au survol et au clic (`UIAnimationController`).
  - **Options Menu (`OptionsPanel`)** :
    - En-tête avec icône 3 portes + `OPTIONS` + `CUSTOMIZE YOUR EXPERIENCE`.
    - Carte principale arrondie avec **3 panneaux voûtés** :
      - **AUDIO** : `MASTER VOLUME`, `MUSIC VOLUME`, `SFX VOLUME` (sliders avec affichage `%`).
      - **GAMEPLAY** (bordure dorée) : `MOUSE SENSITIVITY` (slider `%`) + `INVERT Y AXIS` (toggle animé `Enabled` / `Disabled`).
      - **DISPLAY** : `FULLSCREEN` (toggle animé `Enabled` / `Disabled`) + `RESOLUTION` (`TMP_Dropdown`).
    - Bouton `BACK` avec transition en fondu croisé (`CanvasGroup`) vers le Menu Principal.
- **Sprites UI haute définition** générés dans [`Assets/UI/Sprites/`](Assets/UI/Sprites/) (arches, boutons asymétriques, pilules, cercles, halo radial, faisceau au sol).
- **Nettoyage du projet** : les anciens scripts de test/gameplay hors périmètre (`Assets/Scripts/Gameplay/`, `Assets/Scenes/`, `SaveSystem.cs`, `Antigravity-x64.exe`) ont été supprimés.
- **Vérification Play Mode** : captures d'écran validées (`Screenshots/main_menu.png`, `Screenshots/options_menu.png`) et **0 erreur console**.

### Ce qui RESTE À FAIRE (par l'équipe Gameplay / prochaine IA)
1. **Connecter les boutons du Main Menu** aux scènes et systèmes de jeu (`PLAY`, `CONTINUE`, `QUIT` si logique personnalisée avant de quitter).
2. **Connecter l'état de `CONTINUE`** au système de sauvegarde de l'équipe via `MainMenuController.SetContinueInteractable(bool)`.
3. **Brancher les systèmes Audio / Gameplay** aux événements ou propriétés statiques de `OptionsMenuController`.
4. **Vérifier `Assets/NavMeshComponents/`** : dossier conservé par sécurité au cas où l'équipe gameplay l'utilise ; à supprimer uniquement si l'équipe confirme ne pas en avoir besoin.
5. *(Optionnel)* Supprimer le dossier temporaire `Screenshots/` avant le rendu final.

---

## 2. Architecture des fichiers UI

| Fichier | Rôle |
|---|---|
| [`Assets/MainMenu.unity`](Assets/MainMenu.unity) | Scène autonome contenant la caméra, l'EventSystem et `DoorQuizCanvas`. |
| [`Assets/Scripts/MainMenu/MainMenuController.cs`](Assets/Scripts/MainMenu/MainMenuController.cs) | Navigation `MainMenuPanel` ↔ `OptionsPanel` et exposition des `UnityEvent`s pour l'équipe. |
| [`Assets/Scripts/MainMenu/OptionsMenuController.cs`](Assets/Scripts/MainMenu/OptionsMenuController.cs) | Gestion des contrôles Options, sauvegarde `PlayerPrefs`, et exposition d'événements/propriétés statiques. |
| [`Assets/Scripts/MainMenu/UIAnimationController.cs`](Assets/Scripts/MainMenu/UIAnimationController.cs) | Animation fluide de mise à l'échelle au survol et au clic (`Time.unscaledDeltaTime`). |
| [`Assets/Scripts/MainMenu/UIToggleSwitch.cs`](Assets/Scripts/MainMenu/UIToggleSwitch.cs) | Animation du bouton interrupteur (glissement du rond + transition de couleur). |
| [`Assets/Scripts/MainMenu/Editor/DoorQuizMainMenuBuilder.cs`](Assets/Scripts/MainMenu/Editor/DoorQuizMainMenuBuilder.cs) | Script Éditeur (`Door Quiz > Rebuild Main Menu`) permettant de régénérer la scène proprement si besoin. |
| [`Assets/Scripts/MainMenu/Editor/DoorQuizSpriteGenerator.cs`](Assets/Scripts/MainMenu/Editor/DoorQuizSpriteGenerator.cs) | Générateur de sprites PNG anti-aliasés dans `Assets/UI/Sprites/`. |

---

## 3. Guide d'intégration pour l'équipe Gameplay

### A. Connecter `PLAY`, `CONTINUE` et `QUIT` (sans modifier le code UI)
Dans la scène [`Assets/MainMenu.unity`](Assets/MainMenu.unity), sélectionnez le GameObject **`MainMenuController`** dans la Hiérarchie :
- **`OnPlayClicked` (`UnityEvent`)** : cliquez sur `+` dans l'Inspector et glissez votre GameManager / SceneLoader (ex. `LoadScene("Level1")`).
- **`OnContinueClicked` (`UnityEvent`)** : cliquez sur `+` dans l'Inspector et glissez votre fonction de chargement de sauvegarde.
- **`OnQuitClicked` (`UnityEvent`)** : optionnel (ex. sauvegarder avant de quitter) — `MainMenuController` ferme déjà l'application automatiquement (`EditorApplication.isPlaying = false` dans l'Éditeur, `Application.Quit()` en build).
- **`OPTIONS`** et **`BACK`** sont déjà connectés en interne.

> **Alternative directe sur les boutons :** vous pouvez aussi ajouter vos listeners directement sur `PlayButton/Face`, `ContinueButton/Face`, `QuitButton/Face` (composant `Button > OnClick()`).

### B. Activer / désactiver `CONTINUE` selon l'existence d'une sauvegarde
Depuis n'importe quel script d'initialisation de l'équipe :
```csharp
var menu = FindAnyObjectByType<DoorQuiz.UI.MainMenuController>();
menu.SetContinueInteractable(mySaveSystem.HasSave());
```

### C. Lire ou écouter les paramètres Options dans les scènes de jeu
`OptionsMenuController` sauvegarde automatiquement toutes les préférences via `PlayerPrefs` et expose des **propriétés statiques** et **événements statiques** utilisables depuis n'importe quelle scène :

```csharp
using DoorQuiz.UI;

// Lecture directe des valeurs actuelles
float master      = OptionsMenuController.MasterVolume;     // 0..1 (défaut 0.8)
float music       = OptionsMenuController.MusicVolume;      // 0..1 (défaut 0.6)
float sfx         = OptionsMenuController.SfxVolume;        // 0..1 (défaut 1.0)
float sensitivity = OptionsMenuController.MouseSensitivity; // 0..1 (défaut 0.45)
bool  invertY     = OptionsMenuController.InvertMouseY;     // bool (défaut false)

// Abonnement aux changements en temps réel
OptionsMenuController.MusicVolumeChanged  += OnMusicVolumeChanged;
OptionsMenuController.SfxVolumeChanged    += OnSfxVolumeChanged;
OptionsMenuController.SensitivityChanged  += OnSensitivityChanged;
OptionsMenuController.InvertYChanged      += OnInvertYChanged;
```
*(Note : `MasterVolume` applique déjà directement `AudioListener.volume`, et `Fullscreen` / `Resolution` appliquent déjà `Screen.fullScreenMode` et `Screen.SetResolution`.)*

<!-- UI-INTEGRATION:START -->
## Menu pause

1. **Intégration dans une scène de jeu** : glisser [`Assets/UI/PauseMenu/PauseMenu.prefab`](Assets/UI/PauseMenu/PauseMenu.prefab) dans la hiérarchie de la scène. Le prefab inclut son propre `Canvas` (`sortingOrder = 100`) et ne contient pas d'`EventSystem` (un avertissement est affiché en console si la scène n'en possède pas).
2. **Build Settings** : s'assurer que la scène du menu principal (`MainMenu` par défaut, configurable via `mainMenuSceneName`) et les scènes de jeu sont ajoutées dans *File > Build Settings* (pour que `RECOMMENCER` et `QUITTER` fonctionnent). `Assets/UI/PauseMenu/Test/PauseMenuTest.unity` est réservée aux tests et ne doit pas être ajoutée aux Build Settings.
3. **Utilisation dans les scripts gameplay** :
   - Vérifier `pauseMenu.IsPaused` avant de lire les entrées joueur ou la rotation caméra.
   - S'abonner aux événements `Paused` / `Resumed` ou aux `UnityEvent`s (`OnResumeClicked`, `OnRestartConfirmed`, `OnOptionsClicked`, `OnQuitConfirmed`) dans l'Inspector.
   - Appeler `Pause()`, `Resume()` ou `Toggle()` si besoin (Échap et Start manette sont déjà gérés via l'Input System).
4. **Limites connues** :
   - Le flou d'arrière-plan utilise `ScreenCapture.CaptureScreenshotIntoRenderTexture` réduit par sous-échantillonnage (`downsampleFactor`), sans shader de flou multipasse ; en cas d'échec de capture, le voile sombre `#141B2D` reste affiché seul.
   - Les sous-libellés d'état des toggles dans `OptionsMenuController` affichent `Enabled` / `Disabled` (composant partagé avec le menu principal).
<!-- UI-INTEGRATION:END -->

---

## 4. Notes pour la prochaine IA qui reprend le projet

- **Version Unity** : `6000.6.11f1` (URP + Input System `1.20.1` + TextMeshPro).
- **Ne pas réécrire les menus manuellement** si seule une retouche de layout est demandée : modifiez [`DoorQuizMainMenuBuilder.cs`](Assets/Scripts/MainMenu/Editor/DoorQuizMainMenuBuilder.cs) et exécutez **`Door Quiz > Rebuild Main Menu`** dans Unity.
- **Ne pas toucher à `MainMenuController` / `OptionsMenuController` pour y mettre du code gameplay** : gardez la séparation stricte entre l'UI des menus et la logique de jeu de l'équipe.
- **Polices officielles** : `LilitaOne-Regular SDF` et `Quicksand-Regular SDF` dans `Assets/UI/Fonts/`.
- **Références visuelles originales** : conservées dans `Assets/UI/References/`.
