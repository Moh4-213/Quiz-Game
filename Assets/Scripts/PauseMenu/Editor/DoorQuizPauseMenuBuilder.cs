using System.IO;
using DoorQuiz.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DoorQuiz.Editor
{
    /// <summary>
    /// Construit le prefab Assets/UI/PauseMenu/PauseMenu.prefab et la scène de test
    /// Assets/UI/PauseMenu/Test/PauseMenuTest.unity à partir des sprites et polices existants.
    /// Menu : Door Quiz / Rebuild Pause Menu
    /// </summary>
    public static class DoorQuizPauseMenuBuilder
    {
        private const string PrefabPath        = "Assets/UI/PauseMenu/PauseMenu.prefab";
        private const string TestScenePath     = "Assets/UI/PauseMenu/Test/PauseMenuTest.unity";
        private const string SpritesDir        = "Assets/UI/Sprites";
        private const string LilitaSdfPath     = "Assets/UI/Fonts/LilitaOne-Regular SDF.asset";
        private const string QuicksandSdfPath  = "Assets/UI/Fonts/Quicksand-Regular SDF.asset";

        static readonly Color BgNavy     = H("141B2D");
        static readonly Color DkBlue     = H("232C49");
        static readonly Color MutedBlue  = H("3A4570");
        static readonly Color BlueBorder = H("55638F");
        static readonly Color Gold       = H("F2B84B");
        static readonly Color LightGold  = H("FFD98A");
        static readonly Color DarkGold   = H("8A5A00");
        static readonly Color OffWhite   = H("F4F1E8");

        static TMP_FontAsset lilita;
        static TMP_FontAsset quicksand;

        static Sprite spArchDoorFill, spArchDoorOutline;
        static Sprite spArchPanelFill, spArchPanelOutline;
        static Sprite spBtnFill, spBtnOutline;
        static Sprite spRectFill, spRectOutline;
        static Sprite spPill, spCircle;

        [MenuItem("Door Quiz/Rebuild Pause Menu")]
        public static void Build()
        {
            EnsureDir("Assets/UI/PauseMenu");
            EnsureDir("Assets/UI/PauseMenu/Test");

            LoadAssets();

            GameObject rootGo = BuildPauseCanvasHierarchy();
            PrefabUtility.SaveAsPrefabAsset(rootGo, PrefabPath);
            Object.DestroyImmediate(rootGo);

            BuildTestScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Door Quiz : PauseMenu.prefab et PauseMenuTest.unity reconstruits.");
        }

        static void LoadAssets()
        {
            lilita    = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(LilitaSdfPath);
            quicksand = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(QuicksandSdfPath);
            if (lilita == null || quicksand == null)
                throw new System.InvalidOperationException("Polices SDF introuvables dans Assets/UI/Fonts/.");

            spArchDoorFill     = LoadSprite("ArchDoorFill.png");
            spArchDoorOutline  = LoadSprite("ArchDoorOutline.png");
            spArchPanelFill    = LoadSprite("ArchPanelFill.png");
            spArchPanelOutline = LoadSprite("ArchPanelOutline.png");
            spBtnFill          = LoadSprite("MenuButtonFill.png");
            spBtnOutline       = LoadSprite("MenuButtonOutline.png");
            spRectFill         = LoadSprite("RoundedRectFill.png");
            spRectOutline      = LoadSprite("RoundedRectOutline.png");
            spPill             = LoadSprite("Pill.png");
            spCircle           = LoadSprite("Circle.png");
        }

        static GameObject BuildPauseCanvasHierarchy()
        {
            var canvasGo = new GameObject("PauseMenu",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster),
                typeof(PauseMenuController));

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var rootRt = canvasGo.GetComponent<RectTransform>();
            var ctrl = canvasGo.GetComponent<PauseMenuController>();

            // Overlay racine (activé/désactivé par PauseMenuController)
            var overlayRt = StretchPanel("PauseOverlay", rootRt, true);
            var rootGroup = overlayRt.GetComponent<CanvasGroup>();

            // Fond capturé flouté
            var rawGo = new GameObject("BlurredBackdrop", typeof(RectTransform), typeof(RawImage));
            var rawRt = rawGo.GetComponent<RectTransform>();
            rawRt.SetParent(overlayRt, false);
            Stretch(rawRt, 0f);
            var rawImg = rawGo.GetComponent<RawImage>();
            rawImg.raycastTarget = false;
            rawImg.enabled = false;

            // Voile sombre #141B2D (58 % en pause, 74 % en options)
            var dimRt = Img("DimOverlay", overlayRt, new Color(BgNavy.r, BgNavy.g, BgNavy.b, 0.58f), null, Image.Type.Simple, true);
            Stretch(dimRt, 0f);

            // Panneaux
            var pausePanelGroup = BuildPausePanel(overlayRt, out Button resumeBtn, out Button restartBtn, out Button optBtn, out Button quitBtn);
            var optionsPanelGroup = BuildOptionsPanel(overlayRt, out Button optBackBtn);
            var confirmModalGroup = BuildConfirmModal(overlayRt, out TMP_Text confirmTitle, out TMP_Text confirmBody, out Button cancelBtn, out Button okBtn);

            // Câblage PauseMenuController
            Ref(ctrl, "rootGroup",           rootGroup);
            Ref(ctrl, "pausePanelGroup",     pausePanelGroup);
            Ref(ctrl, "optionsPanelGroup",   optionsPanelGroup);
            Ref(ctrl, "confirmModalGroup",   confirmModalGroup);
            Ref(ctrl, "dimOverlay",          dimRt.GetComponent<Image>());
            Ref(ctrl, "blurredBackdrop",     rawImg);
            Ref(ctrl, "resumeButton",        resumeBtn);
            Ref(ctrl, "restartButton",       restartBtn);
            Ref(ctrl, "optionsButton",       optBtn);
            Ref(ctrl, "quitButton",          quitBtn);
            Ref(ctrl, "optionsBackButton",   optBackBtn);
            Ref(ctrl, "confirmTitleText",    confirmTitle);
            Ref(ctrl, "confirmBodyText",     confirmBody);
            Ref(ctrl, "confirmCancelButton", cancelBtn);
            Ref(ctrl, "confirmOkButton",     okBtn);

            return canvasGo;
        }

        // ========== PANNEAU PAUSE ==========
        static CanvasGroup BuildPausePanel(RectTransform parent,
            out Button resumeBtn, out Button restartBtn, out Button optBtn, out Button quitBtn)
        {
            var layer = StretchPanel("PausePanel", parent, true);
            var cg = layer.GetComponent<CanvasGroup>();

            float panelW = 640f, panelH = 710f;
            float ppu = 256f / panelW;

            var card = Img("PauseCard", layer, new Color(BgNavy.r, BgNavy.g, BgNavy.b, 0.84f), spArchPanelFill, Image.Type.Sliced, true);
            card.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
            Rect(card, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), Vector2.zero, V(panelW, panelH));
            AddShadow(card, new Color(0f, 0f, 0f, 0.45f), V(0f, -18f));

            var outline = Img("Outline", card, BlueBorder, spArchPanelOutline, Image.Type.Sliced);
            outline.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
            Stretch(outline, 0f);

            // En-tête : icône 3 portes + titre PAUSE
            BuildMiniDoorsIcon(card, V(0f, 260f), 84f, 72f);

            var title = Txt("Title", card, "PAUSE", lilita, 88f, OffWhite, TextAlignmentOptions.Center);
            Rect(title.rectTransform, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), V(0f, 168f), V(480f, 128f));
            AddShadow(title.gameObject, DarkGold, V(0f, -6f));

            // 4 boutons
            float btnW = 480f, btnH = 72f, startY = 66f, stepY = 88f;
            resumeBtn  = MakeButton("ResumeButton",  card, "REPRENDRE",   V(0f, startY),             V(btnW, btnH), true,  "pause.resume");
            restartBtn = MakeButton("RestartButton", card, "RECOMMENCER", V(0f, startY - stepY),     V(btnW, btnH), false, "pause.restart");
            optBtn     = MakeButton("OptionsButton", card, "OPTIONS",     V(0f, startY - stepY * 2), V(btnW, btnH), false, "pause.options");
            quitBtn    = MakeButton("QuitButton",    card, "QUITTER",     V(0f, startY - stepY * 3), V(btnW, btnH), false, "pause.quit");

            // Indice ESC en bas
            var hintRow = new GameObject("EscHint", typeof(RectTransform)).GetComponent<RectTransform>();
            hintRow.SetParent(card, false);
            Rect(hintRow, V(0.5f, 0f), V(0.5f, 0f), V(0.5f, 0f), V(0f, 34f), V(360f, 36f));

            var kbdBg = Img("Kbd", hintRow, DkBlue, spRectFill, Image.Type.Sliced);
            kbdBg.GetComponent<Image>().pixelsPerUnitMultiplier = 2.5f;
            Rect(kbdBg, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), V(-96f, 0f), V(62f, 32f));
            var kbdOutline = Img("Outline", kbdBg, BlueBorder, spRectOutline, Image.Type.Sliced);
            kbdOutline.GetComponent<Image>().pixelsPerUnitMultiplier = 2.5f;
            Stretch(kbdOutline, 0f);
            var kbdTxt = Txt("KbdText", kbdBg, "ESC", quicksand, 15f, OffWhite, TextAlignmentOptions.Center);
            kbdTxt.fontStyle = FontStyles.Bold;
            Stretch(kbdTxt.rectTransform, 0f);

            var hintTxt = Txt("HintText", hintRow, "Reprendre la partie", quicksand, 18f, new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.75f), TextAlignmentOptions.Left);
            hintTxt.fontStyle = FontStyles.Bold;
            Rect(hintTxt.rectTransform, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0f, 0.5f), V(-52f, 0f), V(220f, 30f));
            Localize(hintTxt, "pause.hint");

            return cg;
        }

        // ========== PANNEAU OPTIONS (réutilise OptionsMenuController) ==========
        static CanvasGroup BuildOptionsPanel(RectTransform parent, out Button backBtn)
        {
            var layer = StretchPanel("OptionsPanel", parent, true);
            var cg = layer.GetComponent<CanvasGroup>();

            // En-tête centré
            var header = new GameObject("Header", typeof(RectTransform)).GetComponent<RectTransform>();
            header.SetParent(layer, false);
            Rect(header, V(0.5f, 1f), V(0.5f, 1f), V(0.5f, 1f), V(0f, -44f), V(620f, 120f));

            BuildMiniDoorsIcon(header, V(-210f, 0f), 112f, 96f);

            var title = Txt("Title", header, "OPTIONS", lilita, 96f, OffWhite, TextAlignmentOptions.Left);
            Rect(title.rectTransform, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0f, 0.5f), V(-120f, 0f), V(440f, 140f));
            AddShadow(title.gameObject, DarkGold, V(0f, -6f));

            // Carte principale 1280x660
            var card = Img("OptionsCard", layer, new Color(DkBlue.r, DkBlue.g, DkBlue.b, 0.90f), spRectFill, Image.Type.Sliced, true);
            card.GetComponent<Image>().pixelsPerUnitMultiplier = 0.8f;
            Rect(card, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), V(0f, 14f), V(1280f, 660f));
            AddShadow(card, new Color(0f, 0f, 0f, 0.38f), V(0f, -14f));
            var cardOutline = Img("Outline", card, BlueBorder, spRectOutline, Image.Type.Sliced);
            cardOutline.GetComponent<Image>().pixelsPerUnitMultiplier = 0.8f;
            Stretch(cardOutline, 0f);

            float pW = 373f, pH = 580f, spacing = 413f;
            var audioPanel   = MakeArchedPanel("AudioPanel",    card, "AUDIO",     V(-spacing, 0f), V(pW, pH), false, "options.audio");
            var gamePanel    = MakeArchedPanel("GameplayPanel", card, "JEU",       V(0f, 0f),       V(pW, pH), true,  "options.gameplay");
            var displayPanel = MakeArchedPanel("DisplayPanel",  card, "AFFICHAGE", V(spacing, 0f),  V(pW, pH), false, "options.display");

            var masterSlider = MakeSlider("MasterVolume", audioPanel, "Volume principal", 0.8f, V(0f, 88f), null, out TMP_Text masterVal, "options.master");
            var musicSlider  = MakeSlider("MusicVolume",  audioPanel, "Musique",          0.6f, V(0f, -18f), null, out TMP_Text musicVal,  "options.music");
            var sfxSlider    = MakeSlider("SfxVolume",    audioPanel, "Effets sonores",   1.0f, V(0f, -124f), null, out TMP_Text sfxVal,    "options.sfx");

            var sensSlider   = MakeSlider("Sensitivity",  gamePanel, "Sensibilité de la souris", 0.45f, V(0f, 88f), "Vitesse du curseur en jeu", out TMP_Text sensVal, "options.sensitivity", "options.sensitivity.sub");
            var invertToggle = MakeToggle("InvertY",      gamePanel, "Inverser l'axe Y",         false, V(0f, -38f), out TMP_Text invertStatus, "options.inverty");

            var fsToggle = MakeToggle("Fullscreen", displayPanel, "Plein écran", true, V(0f, 96f), out TMP_Text fsStatus, "options.fullscreen");
            var resDd    = MakeDropdown("Resolution", displayPanel, "Résolution", V(0f, -12f), "options.resolution");
            MakeLanguageSelector(displayPanel, V(0f, -126f));

            var optCtrl = layer.gameObject.AddComponent<OptionsMenuController>();
            Ref(optCtrl, "masterVolumeSlider",     masterSlider);
            Ref(optCtrl, "musicVolumeSlider",      musicSlider);
            Ref(optCtrl, "sfxVolumeSlider",        sfxSlider);
            Ref(optCtrl, "masterVolumeValue",      masterVal);
            Ref(optCtrl, "musicVolumeValue",       musicVal);
            Ref(optCtrl, "sfxVolumeValue",         sfxVal);
            Ref(optCtrl, "mouseSensitivitySlider", sensSlider);
            Ref(optCtrl, "invertYToggle",          invertToggle);
            Ref(optCtrl, "mouseSensitivityValue",  sensVal);
            Ref(optCtrl, "invertYStatusLabel",     invertStatus);
            Ref(optCtrl, "fullscreenToggle",       fsToggle);
            Ref(optCtrl, "resolutionDropdown",     resDd);
            Ref(optCtrl, "fullscreenStatusLabel",  fsStatus);

            backBtn = MakeButton("BackButton", layer, "RETOUR", V(-460f, -396f), V(360f, 72f), false, "options.back");

            layer.gameObject.SetActive(false);
            return cg;
        }

        // ========== FENÊTRE DE CONFIRMATION ==========
        static CanvasGroup BuildConfirmModal(RectTransform parent,
            out TMP_Text titleText, out TMP_Text bodyText, out Button cancelBtn, out Button okBtn)
        {
            var modal = StretchPanel("ConfirmModal", parent, true);
            var cg = modal.GetComponent<CanvasGroup>();

            // Voile 50 % derrière la confirmation (bloque les clics)
            var modalDim = Img("ModalDim", modal, new Color(BgNavy.r, BgNavy.g, BgNavy.b, 0.50f), null, Image.Type.Simple, true);
            Stretch(modalDim, 0f);

            float mW = 680f, mH = 490f;
            float ppu = 256f / mW;
            var card = Img("ModalCard", modal, new Color(BgNavy.r, BgNavy.g, BgNavy.b, 0.99f), spArchPanelFill, Image.Type.Sliced, true);
            card.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
            Rect(card, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), Vector2.zero, V(mW, mH));
            AddShadow(card, new Color(0f, 0f, 0f, 0.50f), V(0f, -18f));

            var outline = Img("Outline", card, Gold, spArchPanelOutline, Image.Type.Sliced);
            outline.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
            Stretch(outline, 0f);

            BuildMiniDoorsIcon(card, V(0f, 152f), 72f, 62f);

            titleText = Txt("ModalTitle", card, "RECOMMENCER ?", lilita, 54f, Gold, TextAlignmentOptions.Center);
            Rect(titleText.rectTransform, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), V(0f, 72f), V(560f, 64f));

            bodyText = Txt("ModalBody", card, "Ta progression actuelle sera perdue.", quicksand, 22f,
                new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.88f), TextAlignmentOptions.Center);
            bodyText.textWrappingMode = TextWrappingModes.Normal;
            Rect(bodyText.rectTransform, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), V(0f, -8f), V(520f, 92f));

            cancelBtn = MakeButton("CancelButton",  card, "ANNULER",   V(-142f, -138f), V(260f, 68f), false, "confirm.cancel");
            okBtn     = MakeButton("ConfirmButton", card, "CONFIRMER", V(142f, -138f),  V(260f, 68f), true,  "confirm.confirm");

            modal.gameObject.SetActive(false);
            return cg;
        }

        // ========== SCÈNE DE TEST (non ajoutée aux Build Settings) ==========
        static void BuildTestScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 1.8f, -6f);
            camGo.transform.LookAt(new Vector3(0f, 1f, 0f));
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = H("2B3D5E");

            var lightGo = new GameObject("Directional Light", typeof(Light));
            lightGo.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            lightGo.GetComponent<Light>().type = LightType.Directional;

            // Quelques formes 3D colorées pour vérifier le flou du fond
            CreateTestBlock("Floor",   new Vector3(0f, -0.5f, 0f),  new Vector3(12f, 1f, 12f),  H("4A7C59"));
            CreateTestBlock("LeftDoorProp",  new Vector3(-2.5f, 1.2f, 0f), new Vector3(1.4f, 2.4f, 0.4f), H("232C49"));
            CreateTestBlock("GoldDoorProp",  new Vector3(0f, 1.5f, 0f),    new Vector3(1.8f, 3.0f, 0.4f), Gold);
            CreateTestBlock("RightDoorProp", new Vector3(2.5f, 1.2f, 0f),  new Vector3(1.4f, 2.4f, 0.4f), H("E05A4F"));

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            PrefabUtility.InstantiatePrefab(prefab, scene);

            EditorSceneManager.SaveScene(scene, TestScenePath);
        }

        static void CreateTestBlock(string name, Vector3 pos, Vector3 scale, Color color)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.position = pos;
            cube.transform.localScale = scale;
            var renderer = cube.GetComponent<Renderer>();
            if (renderer != null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                var mat = new Material(shader) { color = color };
                renderer.sharedMaterial = mat;
            }
        }

        // ========== COMPOSANTS UI RÉUTILISABLES ==========
        static void BuildMiniDoorsIcon(RectTransform parent, Vector2 pos, float w, float h)
        {
            var icon = new GameObject("MiniDoorsIcon", typeof(RectTransform)).GetComponent<RectTransform>();
            icon.SetParent(parent, false);
            Rect(icon, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, V(w, h));

            float sideW = w * 0.40f, sideH = h * 0.72f;
            float midW  = w * 0.46f, midH  = h * 0.94f;

            CreateSimpleDoor("MiniLeft",   icon, V(0.22f, 0f), V(sideW, sideH), DkBlue, BlueBorder);
            CreateSimpleDoor("MiniRight",  icon, V(0.78f, 0f), V(sideW, sideH), DkBlue, BlueBorder);
            var center = CreateSimpleDoor("MiniCenter", icon, V(0.5f, 0f), V(midW, midH), Gold, LightGold);

            var dot = Img("Handle", center, DarkGold, spCircle);
            Rect(dot, V(0.78f, 0.35f), V(0.78f, 0.35f), V(0.5f, 0.5f), Vector2.zero, V(w * 0.07f, w * 0.07f));
        }

        static RectTransform CreateSimpleDoor(string name, RectTransform parent, Vector2 anchor, Vector2 size, Color fill, Color outlineCol)
        {
            var door = Img(name, parent, fill, spArchDoorFill, Image.Type.Simple);
            Rect(door, anchor, anchor, V(0.5f, 0f), Vector2.zero, size);
            var outline = Img("Outline", door, outlineCol, spArchDoorOutline, Image.Type.Simple);
            Stretch(outline, 0f);
            return door;
        }

        static RectTransform MakeArchedPanel(string name, RectTransform parent, string heading, Vector2 pos, Vector2 size, bool goldBorder, string locKey = null)
        {
            float ppu = 256f / Mathf.Max(1f, size.x);
            var panel = Img(name, parent, new Color(BgNavy.r, BgNavy.g, BgNavy.b, 0.86f), spArchPanelFill, Image.Type.Sliced, true);
            panel.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
            Rect(panel, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, size);

            var outline = Img("Outline", panel, goldBorder ? Gold : MutedBlue, spArchPanelOutline, Image.Type.Sliced);
            outline.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
            Stretch(outline, 0f);

            var hd = Txt("Heading", panel, heading, lilita, 34f, Gold, TextAlignmentOptions.Center);
            Rect(hd.rectTransform, V(0.5f, 1f), V(0.5f, 1f), V(0.5f, 1f), V(0f, -104f), V(300f, 44f));
            if (!string.IsNullOrEmpty(locKey)) Localize(hd, locKey);

            return panel;
        }

        static Button MakeButton(string name, RectTransform parent, string label, Vector2 pos, Vector2 size, bool isPrimary, string locKey = null)
        {
            Color borderCol = isPrimary ? LightGold : BlueBorder;
            Color faceCol   = isPrimary ? Gold      : DkBlue;
            Color textCol   = isPrimary ? BgNavy    : OffWhite;
            float fontSize  = size.x < 300f ? 28f : 34f;

            var root = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(parent, false);
            Rect(root, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, size);

            var face = Img("Face", root, faceCol, spBtnFill, Image.Type.Sliced, true);
            Stretch(face, 0f);
            AddShadow(face, new Color(0f, 0f, 0f, 0.35f), V(0f, -5f));

            var outline = Img("Outline", face, borderCol, spBtnOutline, Image.Type.Sliced);
            Stretch(outline, 0f);

            var btn = face.gameObject.AddComponent<Button>();
            btn.targetGraphic = face.GetComponent<Image>();

            var colors = btn.colors;
            colors.normalColor      = Color.white;
            colors.highlightedColor = isPrimary ? new Color(1f, 0.95f, 0.78f) : new Color(1.18f, 1.22f, 1.35f);
            colors.pressedColor     = isPrimary ? new Color(0.85f, 0.66f, 0.24f) : new Color(0.75f, 0.80f, 0.95f);
            colors.selectedColor    = colors.highlightedColor;
            colors.disabledColor    = new Color(0.5f, 0.5f, 0.55f, 0.55f);
            colors.fadeDuration     = 0.12f;
            btn.colors = colors;

            face.gameObject.AddComponent<UIAnimationController>();

            var txt = Txt("Label", face, label, lilita, fontSize, textCol, TextAlignmentOptions.Left);
            Rect(txt.rectTransform, V(0f, 0f), V(1f, 1f), V(0.5f, 0.5f), V(-10f, 0f), V(-88f, 0f));
            if (!string.IsNullOrEmpty(locKey)) Localize(txt, locKey);

            var dot = Img("Dot", face, isPrimary ? DarkGold : Gold, spCircle);
            Rect(dot, V(1f, 0.5f), V(1f, 0.5f), V(1f, 0.5f), V(-32f, 0f), V(12f, 12f));

            return btn;
        }

        static Slider MakeSlider(string name, RectTransform parent, string label, float defaultVal,
            Vector2 pos, string subLabel, out TMP_Text valueLabel, string locKey = null, string subLocKey = null)
        {
            var row = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, V(296f, 76f));

            var lbl = Txt("Label", row, label, quicksand, 18f, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0f, 1f), V(1f, 1f), V(0f, 1f), V(0f, -2f), V(-68f, 24f));
            if (!string.IsNullOrEmpty(locKey)) Localize(lbl, locKey);

            valueLabel = Txt("Value", row, $"{Mathf.RoundToInt(defaultVal * 100)}%", lilita, 22f, Gold, TextAlignmentOptions.Right);
            Rect(valueLabel.rectTransform, V(1f, 1f), V(1f, 1f), V(1f, 1f), V(0f, -2f), V(68f, 26f));

            var sliderRoot = Img("Slider", row, Color.clear, null, Image.Type.Simple, true);
            Rect(sliderRoot, V(0f, 0.5f), V(1f, 0.5f), V(0.5f, 0.5f), V(0f, -2f), V(0f, 28f));
            var slider = sliderRoot.gameObject.AddComponent<Slider>();
            slider.minValue = 0f; slider.maxValue = 1f; slider.value = defaultVal;

            var track = Img("Background", sliderRoot, MutedBlue, spPill, Image.Type.Sliced);
            track.GetComponent<Image>().pixelsPerUnitMultiplier = 6f;
            Rect(track, V(0f, 0.5f), V(1f, 0.5f), V(0.5f, 0.5f), Vector2.zero, V(0f, 12f));

            var fillArea = new GameObject("FillArea", typeof(RectTransform)).GetComponent<RectTransform>();
            fillArea.SetParent(sliderRoot, false);
            fillArea.anchorMin = new Vector2(0f, 0.5f); fillArea.anchorMax = new Vector2(1f, 0.5f);
            fillArea.sizeDelta = new Vector2(-16f, 12f);
            var fill = Img("Fill", fillArea, Gold, spPill, Image.Type.Sliced);
            fill.GetComponent<Image>().pixelsPerUnitMultiplier = 6f;
            Stretch(fill, 0f);

            var handleArea = new GameObject("HandleSlideArea", typeof(RectTransform)).GetComponent<RectTransform>();
            handleArea.SetParent(sliderRoot, false);
            handleArea.anchorMin = new Vector2(0f, 0.5f); handleArea.anchorMax = new Vector2(1f, 0.5f);
            handleArea.sizeDelta = new Vector2(-26f, 0f);

            var handle = Img("Handle", handleArea, LightGold, spCircle, Image.Type.Simple, true);
            Rect(handle, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), Vector2.zero, V(26f, 26f));
            AddShadow(handle, DarkGold, V(0f, -3f));

            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.direction = Slider.Direction.LeftToRight;
            sliderRoot.gameObject.AddComponent<UIAnimationController>();

            if (!string.IsNullOrEmpty(subLabel))
            {
                var sub = Txt("SubLabel", row, subLabel, quicksand, 14f, new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.65f), TextAlignmentOptions.Left);
                Rect(sub.rectTransform, V(0f, 0f), V(1f, 0f), V(0f, 0f), V(0f, -6f), V(0f, 20f));
                if (!string.IsNullOrEmpty(subLocKey)) Localize(sub, subLocKey);
            }

            return slider;
        }

        static Toggle MakeToggle(string name, RectTransform parent, string label, bool defaultOn,
            Vector2 pos, out TMP_Text statusLabel, string locKey = null)
        {
            var row = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, V(296f, 58f));

            var lbl = Txt("Label", row, label, quicksand, 18f, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0f, 1f), V(1f, 1f), V(0f, 1f), V(0f, -4f), V(-90f, 24f));
            if (!string.IsNullOrEmpty(locKey)) Localize(lbl, locKey);

            statusLabel = Txt("Status", row, defaultOn ? "Activé" : "Désactivé", quicksand, 14f,
                new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.65f), TextAlignmentOptions.Left);
            Rect(statusLabel.rectTransform, V(0f, 0f), V(1f, 0f), V(0f, 0f), V(0f, 4f), V(-90f, 20f));

            var pill = Img("ToggleBg", row, defaultOn ? Gold : MutedBlue, spPill, Image.Type.Sliced, true);
            pill.GetComponent<Image>().pixelsPerUnitMultiplier = 1.8f;
            Rect(pill, V(1f, 0.5f), V(1f, 0.5f), V(1f, 0.5f), Vector2.zero, V(72f, 36f));
            var toggle = pill.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = pill.GetComponent<Image>();
            toggle.isOn = defaultOn;

            var knob = Img("Knob", pill, OffWhite, spCircle, Image.Type.Simple, true);
            Rect(knob, V(0f, 0.5f), V(0f, 0.5f), V(0.5f, 0.5f), V(defaultOn ? 52f : 20f, 0f), V(26f, 26f));
            AddShadow(knob, new Color(0f, 0f, 0f, 0.25f), V(0f, -2f));

            var check = Img("Checkmark", pill, Color.clear);
            Stretch(check, 0f);
            toggle.graphic = check.GetComponent<Image>();

            var sw = pill.gameObject.AddComponent<UIToggleSwitch>();
            var so = new SerializedObject(sw);
            so.FindProperty("knob").objectReferenceValue = knob;
            so.FindProperty("background").objectReferenceValue = pill.GetComponent<Image>();
            so.FindProperty("onX").floatValue = 52f;
            so.FindProperty("offX").floatValue = 20f;
            so.ApplyModifiedPropertiesWithoutUndo();

            pill.gameObject.AddComponent<UIAnimationController>();
            return toggle;
        }

        static TMP_Dropdown MakeDropdown(string name, RectTransform parent, string label, Vector2 pos, string locKey = null)
        {
            var row = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, V(296f, 94f));

            var lbl = Txt("Label", row, label, quicksand, 18f, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0f, 1f), V(1f, 1f), V(0f, 1f), V(0f, -2f), V(0f, 24f));
            if (!string.IsNullOrEmpty(locKey)) Localize(lbl, locKey);

            var ddBg = Img("Dropdown", row, DkBlue, spRectFill, Image.Type.Sliced, true);
            Rect(ddBg, V(0f, 0f), V(1f, 0f), V(0.5f, 0f), V(0f, 4f), V(0f, 48f));
            var ddOutline = Img("Outline", ddBg, BlueBorder, spRectOutline, Image.Type.Sliced);
            Stretch(ddOutline, 0f);

            var dd = ddBg.gameObject.AddComponent<TMP_Dropdown>();

            var caption = Txt("Label", ddBg, "1920 × 1080", lilita, 22f, OffWhite, TextAlignmentOptions.Left);
            Rect(caption.rectTransform, V(0f, 0f), V(1f, 1f), V(0.5f, 0.5f), V(16f, 0f), V(-56f, 0f));

            var arrow = Txt("Arrow", ddBg, "v", quicksand, 18f, Gold, TextAlignmentOptions.Center);
            arrow.fontStyle = FontStyles.Bold;
            Rect(arrow.rectTransform, V(1f, 0.5f), V(1f, 0.5f), V(0.5f, 0.5f), V(-22f, 0f), V(24f, 24f));

            var template = Img("Template", ddBg, DkBlue, spRectFill, Image.Type.Sliced, true);
            Rect(template, V(0f, 0f), V(1f, 0f), V(0.5f, 1f), V(0f, -6f), V(0f, 172f));
            var scroll = template.gameObject.AddComponent<ScrollRect>();

            var viewport = Img("Viewport", template, DkBlue, spRectFill, Image.Type.Sliced, true);
            Stretch(viewport, 2f);
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = true;

            var content = new GameObject("Content", typeof(RectTransform),
                typeof(VerticalLayoutGroup),
                typeof(ContentSizeFitter)).GetComponent<RectTransform>();
            content.SetParent(viewport, false);
            Rect(content, V(0f, 1f), V(1f, 1f), V(0.5f, 1f), Vector2.zero, V(0f, 42f));
            var layout = content.GetComponent<VerticalLayoutGroup>();
            layout.childControlWidth = true; layout.childControlHeight = true;
            layout.childForceExpandWidth = true; layout.childForceExpandHeight = false;
            layout.spacing = 2f;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var item = Img("Item", content, new Color(DkBlue.r, DkBlue.g, DkBlue.b, 0.98f), null, Image.Type.Simple, true);
            item.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;
            var itemToggle = item.gameObject.AddComponent<Toggle>();
            itemToggle.targetGraphic = item.GetComponent<Image>();
            var itemCheck = Img("Item Checkmark", item, Gold, spCircle);
            Rect(itemCheck, V(0f, 0.5f), V(0f, 0.5f), V(0.5f, 0.5f), V(14f, 0f), V(8f, 8f));
            itemToggle.graphic = itemCheck.GetComponent<Image>();
            var itemLabel = Txt("Item Label", item, "Option", quicksand, 16f, OffWhite, TextAlignmentOptions.Left);
            Rect(itemLabel.rectTransform, V(0f, 0f), V(1f, 1f), V(0.5f, 0.5f), V(30f, 0f), V(-40f, 0f));

            scroll.viewport = viewport; scroll.content = content;
            scroll.horizontal = false; scroll.vertical = true;
            dd.template = template; dd.captionText = caption;
            dd.itemText = itemLabel;
            dd.targetGraphic = ddBg.GetComponent<Image>();
            ddBg.gameObject.AddComponent<UIAnimationController>();
            template.gameObject.SetActive(false);
            return dd;
        }

        static void MakeLanguageSelector(RectTransform parent, Vector2 pos)
        {
            var row = new GameObject("LanguageRow", typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, V(296f, 58f));

            var lbl = Txt("Label", row, "Langue", quicksand, 18f, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0f, 0.5f), V(1f, 0.5f), V(0f, 0.5f), Vector2.zero, V(-138f, 26f));
            Localize(lbl, "options.language");

            var selector = row.gameObject.AddComponent<LanguageSelectorUI>();

            var enBtn = MakeLangPill("EnPill", row, "EN", V(-62f, 0f), true, out Image enBg, out TMP_Text enTxt);
            var frBtn = MakeLangPill("FrPill", row, "FR", V(0f, 0f),   false, out Image frBg, out TMP_Text frTxt);

            Ref(selector, "enButton", enBtn);
            Ref(selector, "frButton", frBtn);
            Ref(selector, "enBackground", enBg);
            Ref(selector, "frBackground", frBg);
            Ref(selector, "enLabel", enTxt);
            Ref(selector, "frLabel", frTxt);
        }

        static Button MakeLangPill(string name, RectTransform parent, string text, Vector2 rightOffset, bool active,
            out Image bgImg, out TMP_Text txt)
        {
            var pill = Img(name, parent, active ? Gold : MutedBlue, spPill, Image.Type.Sliced, true);
            bgImg = pill.GetComponent<Image>();
            bgImg.pixelsPerUnitMultiplier = 1.8f;
            Rect(pill, V(1f, 0.5f), V(1f, 0.5f), V(1f, 0.5f), rightOffset, V(56f, 36f));

            var btn = pill.gameObject.AddComponent<Button>();
            btn.targetGraphic = bgImg;
            pill.gameObject.AddComponent<UIAnimationController>();

            txt = Txt("Text", pill, text, lilita, 18f, active ? BgNavy : OffWhite, TextAlignmentOptions.Center);
            Stretch(txt.rectTransform, 0f);
            return btn;
        }

        static void Localize(TMP_Text target, string key)
        {
            var loc = target.gameObject.AddComponent<LocalizedText>();
            var so = new SerializedObject(loc);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ========== UTILITAIRES ==========
        static Sprite LoadSprite(string fileName) => AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/{fileName}");

        static void EnsureDir(string path)
        {
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }

        static RectTransform Img(string name, RectTransform parent, Color col,
            Sprite sprite = null, Image.Type type = Image.Type.Simple, bool raycast = false)
        {
            var rt = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            var img = rt.GetComponent<Image>();
            img.color = col; img.sprite = sprite; img.type = type; img.raycastTarget = raycast;
            return rt;
        }

        static TMP_Text Txt(string name, RectTransform parent, string text, TMP_FontAsset font,
            float size, Color col, TextAlignmentOptions align)
        {
            var rt = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            var t = rt.GetComponent<TMP_Text>();
            t.font = font; t.text = text; t.fontSize = size;
            t.color = col; t.alignment = align;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Ellipsis;
            return t;
        }

        static RectTransform StretchPanel(string name, RectTransform parent, bool addCanvasGroup)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            Stretch(rt, 0f);
            if (addCanvasGroup) rt.gameObject.AddComponent<CanvasGroup>();
            return rt;
        }

        static void Rect(RectTransform rt, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = aMin; rt.anchorMax = aMax;
            rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = size;
        }

        static void Stretch(RectTransform rt, float inset)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.pivot = V(0.5f, 0.5f);
            rt.offsetMin = Vector2.one * inset; rt.offsetMax = Vector2.one * -inset;
        }

        static void AddShadow(RectTransform target, Color col, Vector2 dist)
        {
            var s = target.gameObject.AddComponent<Shadow>();
            s.effectColor = col; s.effectDistance = dist;
        }

        static void AddShadow(GameObject target, Color col, Vector2 dist)
        {
            var s = target.AddComponent<Shadow>();
            s.effectColor = col; s.effectDistance = dist;
        }

        static void Ref(Object target, string prop, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(prop).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static Color H(string hex) { ColorUtility.TryParseHtmlString($"#{hex}", out Color c); return c; }
        static Vector2 V(float x, float y) => new Vector2(x, y);
    }
}
