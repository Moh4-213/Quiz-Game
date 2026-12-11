# README — Reprise du travail par un agent IA

> Fichier de **passation de main**. À lire en premier si tu reprends ce projet.
> Le README officiel du projet (présentation d'équipe, en anglais) est dans `README.md`.
> L'audit détaillé de l'interface est dans `UI_IMPLEMENTATION_STATUS.md`.

---

## 1. Objectif final

Livrable unique : **deux écrans UI parfaits visuellement**, conformes aux maquettes :

1. **Main Menu** — fond navy foncé avec 3 portes en arche (porte centrale dorée), titre `DOOR QUIZ`, sous-titre, 3 boutons (`JOUER` doré en primaire, `OPTIONS`, `QUITTER` en navy), footer.
2. **Options Menu** — titre `OPTIONS` centré avec icône porte, un grand panneau navy contenant **3 cartes côte à côte** (AUDIO / JEU / AFFICHAGE) avec sliders, toggles et dropdown, bouton `RETOUR` sous le panneau à gauche, footer.

**La fidélité visuelle est le critère d'acceptation n°1**, pas la compilation. Règles : pas de gameplay, pas de système de sauvegarde, pas de chargement de scène, tout en français (maquettes), palette et polices imposées.

## 2. Contexte projet

- **Unity 6.6000.6.11f1**, pipeline **URP**, Input System, color space Linear.
- Projet sur la branche **`feature/main-menu`** (ne pas changer de branche).
- Projet **non commité actuellement** : les modifs UI sont dans le working tree (état « WIP », commit `be24b71` = backup avant refactoring UI). Vérifier `git status` avant tout.
- Le projet est un fork du **template FPS Microgame** : le dossier `Assets/FPS` (ennemis, armes, IA) a été supprimé du disque puis restauré — **ne rien supprimer sans vérifier les références** (voir §7).
- **Pas de Unity CLI** dans le shell. L'éditeur est à `C:\Program Files\Unity\Hub\Editor\6000.6.11f1\Editor\Unity.exe` ; le rebuild de la scène se fait par le menu de l'éditeur.

## 3. Ce que contient le dossier

| Chemin | Rôle |
|---|---|
| `Assets/MainMenu.unity` | Scène unique des deux menus (seule scène des Build Settings). **Régénérée par le builder — ne pas éditer à la main.** |
| `Assets/Scripts/MainMenu/` | Scripts UI : `MainMenuController`, `OptionsMenuController`, `UIToggleSwitch`, `UIAnimationController`. |
| `Assets/Scripts/MainMenu/Editor/DoorQuizMainMenuBuilder.cs` | **Le générateur de scène** : crée toute la hiérarchie UI par code (menu éditeur *Door Quiz → Rebuild Main Menu*). C'est ici que se fait tout le layout. |
| `Assets/UI/References/` | **Maquettes source de vérité** : `Menu principal 1920×1080@1x.png`, `Options — 1920×1080.png`, `Door_Quiz_logo.svg`, + 3 fichiers HTML de référence (décor, états, options). |
| `Assets/UI/Fonts/` | Lilita One (titres/boutons) + Quicksand (texte secondaire), avec Font Assets TMP déjà générés. |
| `Assets/UI/Sprites/` | **Vide.** C'est une cause majeure des visuels cassés (portes/boutons = rectangles simples). À remplir ou contourner (voir §6). |
| `Screenshots/` | Captures actuelles (`main_menu.png`, `options_menu.png`) montrant les problèmes : portes en rectangles géants qui débordent, fond noir, texte pixellisé. |
| `UI_IMPLEMENTATION_STATUS.md` | Journal d'audit + checklist d'avancement, en français. À mettre à jour à chaque session. |
| `Assets/FPS/`, `Assets/ModAssets/`, `Assets/NavMeshComponents/` | Reliquats du template FPS. À nettoyer **uniquement** quand les menus sont validés. |
| `Assets/Rendering/` | Pipeline URP du projet (ne pas toucher). |

## 4. Architecture UI (déjà en place)

- `Canvas` en Screen Space Overlay, `CanvasScaler` = Scale With Screen Size, ref **1920×1080**, Match 0.5.
- `MainMenuPanel` et `OptionsPanel` sous `Canvas`, chacun avec un `CanvasGroup` ; `MainMenuController` fait la navigation par fondu (`ShowOptions` / `ShowMainMenu`).
- `OptionsMenuController` : sliders/toggles/dropdown fonctionnels, persistance PlayerPrefs, événements statiques d'intégration (`MasterVolumeChanged`, etc.).
- Points d'intégration pour les coéquipiers : `OnPlayClicked`, `OnContinueClicked`, `OnQuitClicked` (UnityEvents), `SetContinueInteractable(bool)`, événements statiques des options. **Ne pas implémenter de gameplay.**
- Palette imposée : navy `#141B2D` / `#232C49` / `#3A4570`, accent `#55638F`, or `#F2B84B` / `#FFD98A` / `#8A5A00`, blanc cassé `#F4F1E8`.

## 5. Où on en est

**Fait :**
- Audit complet de la scène, des scripts et des maquettes.
- Builder mis à jour : libellés français, 3 boutons de la maquette, géométrie principale (titre ~156 px, bouton primaire ~520 px, carte Options 1280×660, cartes internes 373×580) alignée sur les coordonnées des maquettes.
- `UIToggleSwitch` adapté au switch 80×42.
- Scène régénérée avec succès depuis le menu de l'éditeur.

**Pas fait / bloquant :**
- **[BLOQUANT] Aucune capture visuelle fiable.** La Game View était en Free Aspect avec overlay « No cameras rendering ». Régler Game sur 16:9 / 1920×1080 (le Canvas est en Overlay, aucune caméra n'est requise) et capturer les deux écrans.
- **[BLOQUANT] Visuels non corrigés.** Sans sprites (`Assets/UI/Sprites/` vide), portes/boutons/cartes restent des rectangles. Voir §6 pour les options.
- Libellés de statut « Activé / Désactivé » sous les deux toggles non ajoutés.
- Navigation Main → Options → Retour non testée en Play Mode.
- Sliders/toggles/dropdown non exercés en Play Mode ; PlayerPrefs non vérifié.
- Responsive non testé (1600×900, 1366×768).
- Cleanup FPS non terminé.

## 6. Plan recommandé pour la suite

1. **Regarder d'abord les maquettes** (`Assets/UI/References/*.png`) et les captures actuelles (`Screenshots/`). Le delta est énorme : portes arquées vs rectangles, proportions, hiérarchie visuelle.
2. **Décor** : le HTML de référence contient déjà le décor complet (portes arquées, sol en perspective, lueur, vignette). Soit le reproduire en sprites Unity générés (formes d'arche en PNG), soit baker le décor en une image de fond 1920×1080. Exiger que les portes restent proportionnées et **dans** le cadre.
3. **Rebuilder** via *Door Quiz → Rebuild Main Menu* après chaque modif du builder (il remplace la scène entièrement — vérifier les références après).
4. **Capturer** Main et Options en 1920×1080, comparer pixel à pixel avec les maquettes, corriger chaque écart (proportions des portes, titre, boutons, typographie, espacements, couleurs).
5. **Tester en Play Mode** : navigation, sliders, toggles, dropdown, persistance, puis les 3 résolutions.
6. **Ajouter** les statuts Activé/Désactivé sous les toggles (deux TMP labels synchronisés, sans toucher aux systèmes externes).
7. **Nettoyage final** : supprimer `Assets/FPS`, `Assets/ModAssets`, `Assets/NavMeshComponents` et les .csproj FPS **uniquement après** vérification qu'aucune scène/aucun script actif n'en dépend. Garder les packages Unity requis. Commit propre sur `feature/main-menu`.

## 7. Pièges à éviter

- **Ne pas éditer `Assets/MainMenu.unity` à la main** — le builder l'écrase ; toute modif passe par `DoorQuizMainMenuBuilder.cs`.
- **Ne pas restaurer/supprimer** les fichiers modifiés/non suivis sans lire leurs diffs (scène, Font Assets TMP, `.meta`).
- Le builder régénère les IDs d'objets : les références internes sont recâblées par lui, mais toute référence externe cassera.
- Aucun abonné à `MusicVolumeChanged` / `SfxVolumeChanged` n'existe encore : l'équipe audio devra s'y brancher, ne pas dupliquer `OptionsMenuController`.
- Règles d'or de la consigne : **fidélité visuelle > complexité technique**, pas de changement d'identité visuelle, pas d'extension de périmètre.
- Mettre à jour `UI_IMPLEMENTATION_STATUS.md` (et ce fichier) à la fin de chaque session.
