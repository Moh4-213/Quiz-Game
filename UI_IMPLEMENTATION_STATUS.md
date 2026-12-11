# Door Quiz — Suivi de l’interface Unity

Périmètre : Main Menu et Options Menu uniquement. Mise à jour : 2026-11-29.

## 1. État initial

### Architecture et Hierarchy

- Scène examinée : `Assets/MainMenu.unity`, seule scène activée dans les Build Settings.
- UI en uGUI : `Canvas` (Screen Space Overlay), `CanvasScaler`, `GraphicRaycaster`, `EventSystem` avec `InputSystemUIInputModule`.
- Le Canvas contient un fond, les décorations, puis `MainMenuPanel` et `OptionsPanel`, chacun piloté par un `CanvasGroup`. `MainMenuController` fait le fondu et gère la navigation.
- `OptionsMenuController` est sous l’Options Menu; il référence ses sliders, toggles et dropdown. Le bouton Retour appelle son `OnBackButton`.
- Pas de prefab de menu identifié; le générateur de scène est `Assets/Scripts/MainMenu/Editor/DoorQuizMainMenuBuilder.cs`.
- La Hierarchy générée contient `Canvas`, `Background`, des objets décoratifs, `MainMenuPanel` avec contenu, `OptionsPanel` avec trois cartes et contrôles, `EventSystem` et les contrôleurs.

### Canvas et typographie

- Canvas Screen Space Overlay; Canvas Scaler en `Scale With Screen Size`, référence 1920×1080, `Match Width Or Height = 0.5`.
- Les textes sont en TextMeshPro. Font Assets Lilita One et Quicksand sont présents.
- L’asset `Assets/UI/References/Door_Quiz_logo.svg` est fourni; le décor HTML contient aussi portes, sol en perspective, lueur et vignette.

### Problèmes constatés par comparaison avec les HTML

- Main Menu : générateur en anglais (`PLAY`, `CONTINUE`, `QUIT`) et quatre actions au lieu des trois actions `JOUER`, `OPTIONS`, `QUITTER`; titre de 92 px et boutons 370 px contre 156 px et 520 px dans la référence; sous-titre anglais et footer anglais.
- Décor : portes réalisées comme images rectangulaires simples; composition du sol, lueur, vignette et logo HTML absente du générateur initial.
- Options : titres `GAMEPLAY`, `DISPLAY`, contrôles et retour en anglais; carte initiale 1540×610 et panneaux 460×530 contre 1280×660 et 373×580 dans la maquette.
- Contrôles : sliders, toggles et dropdown fonctionnels dans la hiérarchie, mais tailles/étiquettes diffèrent; la maquette montre les statuts Activé/Désactivé sous les switches.
- Intégration audio : volume principal agit sur `AudioListener`; musique et effets publient des événements. Aucun abonné audio externe n’a été trouvé dans le périmètre inspecté.

## 2. Plan de correction

| Priorité | Modification | Fichiers / objets | Risque |
|---|---|---|---|
| 1 | Aligner libellés et composition Main Menu à 1920×1080 | Builder, Canvas/MainMenuPanel | Régénération de scène remplace les IDs des objets; références à recâbler par le builder. |
| 2 | Aligner dimensions, titres, cartes et contrôles Options | Builder, OptionsPanel et composants uGUI | Préserver les références du TMP_Dropdown et ses éléments. |
| 3 | Utiliser le logo existant et rapprocher les détails visuels | Builder, Image/Sprite de logo | Vérifier l’import SVG en Sprite dans Unity. |
| 4 | Vérifier compilation et comportements/résolutions | Scène et contrôleurs existants | Unity CLI absent; éditeur disponible, mais la Game View doit être réglée pour une comparaison fiable. |

## 3. Journal des modifications

### Audit initial

- Inspectés : `Assets/MainMenu.unity`, `ProjectSettings/EditorBuildSettings.asset`, les contrôleurs Main Menu et Options, `UIToggleSwitch`, `UIAnimationController`, le générateur, polices, SVG et HTML de référence.
- Créé `UI_IMPLEMENTATION_STATUS.md` après l’audit initial.
- Aucun gameplay, package, ProjectSettings, changement de branche, commit ou push effectué.

### Étape Main Menu

- Modifié `Assets/Scripts/MainMenu/Editor/DoorQuizMainMenuBuilder.cs` : texte français; géométrie de titre, sous-titre, actions et footer rapprochée des coordonnées de la maquette; bouton Continue non généré car absent du HTML, API optionnelle préservée; ajout d’une Image alimentée par le SVG existant lorsque Unity le charge comme Sprite.
- Raison : composition et copie anglaises divergeaient de la maquette.
- Régénéré `Assets/MainMenu.unity` par **Door Quiz → Rebuild Main Menu**.
- Unity a réimporté les deux TMP Font Assets et généré des `.meta` pour les HTML existants.

### Étape Options

- Modifié le même builder : carte 1280×660, cartes 373×580, headings agrandis, contrôles agrandis et libellés français (`AUDIO`, `JEU`, `AFFICHAGE`, `RETOUR` et libellés associés); caption de résolution utilise Lilita One.
- Modifié `Assets/Scripts/MainMenu/UIToggleSwitch.cs` : positions du bouton interne adaptées au switch 80×42.
- Raison : dimensions et libellés différaient de la maquette; les interactions existantes sont conservées.

## 4. État d’avancement

### Main Menu

- [x] Audit de la scène, hiérarchie et comparaison textuelle avec HTML.
- [x] Libellés français et trois boutons de la référence dans le builder.
- [x] Coordonnées/taille des éléments principaux ajustées dans le builder.
- [?] Logo SVG confirmé visuellement dans l’Image Unity.
- [?] Décor complet portes arquées, perspective du sol, lueur et vignette comparé à la référence.
- [?] Fidélité visuelle vérifiée en capture 1920×1080.

### Options Menu

- [x] Audit des composants et des références existantes.
- [x] Dimensions principales et libellés français ajustés dans le builder.
- [x] Slider, Toggle et TMP_Dropdown conservés comme composants interactifs.
- [!] Libellés de statut Activé/Désactivé sous les deux switches non ajoutés; cette présentation de la maquette reste à faire.
- [?] Vue complète de l’Options Menu comparée visuellement à la maquette.
- [?] Fonctionnement des sliders, toggles et résolutions vérifié en Play Mode.

## 5. Vérifications

- Compilation C# : l’éditeur Unity a exécuté ses callbacks de compilation puis a affiché le menu régénéré; le message `Door Quiz: Main Menu scene rebuilt successfully` est visible. Aucun relevé Console complet des erreurs n’a été effectué : statut `[?]`.
- Hiérarchie : après reconstruction, Unity montrait `Canvas`, `EventSystem` et `MainMenuController` sous la scène; reconstruction a signalé sa réussite.
- Visuel Main Menu : Game pane montrait JOUER, OPTIONS et QUITTER. Le format était `Free Aspect`, la vue petite et l’overlay disait `No cameras rendering`; ce n’est pas une capture valide de fidélité : statut `[!]`.
- Navigation Main → Options → Retour : `[?]` non exercée.
- Boutons, sliders, toggles, dropdown et persistance : `[?]` non exercés en Play Mode.
- Résolutions 1920×1080, 1600×900, 1280×720, 2560×1440 : `[?]` aucune testée.
- Unity CLI : commande `unity` absente du shell; l’éditeur Unity 6.6 a été ouvert et le menu de rebuild utilisé.

## 6. Travail restant

- Résoudre la Game View pour obtenir une comparaison exploitable. Dans Unity, sélectionner l’onglet Game et le ratio 16:9 / 1920×1080; vérifier si le texte `No cameras rendering` est simplement l’overlay Display 1 de l’éditeur. Le Canvas étant Screen Space Overlay, une caméra de scène ne devrait pas être requise pour afficher ses éléments.
- Reprendre avec **Door Quiz → Rebuild Main Menu** après toute modification du builder; le builder crée la scène par remplacement complet, donc vérifier que les seules références de menus restent raccordées.
- Capturer Main et Options à 1920×1080; examiner le logo (Sprite SVG), la taille réelle des titres, les marges et le décor; puis vérifier les trois autres ratios.
- Ajouter si nécessaire deux TMP status labels liés à `invertYToggle` et `fullscreenToggle`, en synchronisant état initial et changements, sans toucher aux systèmes gameplay externes.
- En Play Mode, cliquer Options puis Retour, déplacer chaque slider, activer/désactiver les deux toggles, choisir les résolutions disponibles et vérifier PlayerPrefs.
- Dépendance : aucun consommateur du projet pour `MusicVolumeChanged` et `SfxVolumeChanged` n’a été trouvé. L’équipe audio doit s’abonner à ces événements ou fournir ses références d’AudioMixer; `OptionsMenuController` expose déjà les événements et ne doit pas être dupliqué.
- Ne pas restaurer/supprimer les fichiers générés par Unity sans examiner leurs diffs : scène, Font Assets et sidecars `.meta` figurent actuellement comme modifiés/non suivis.
