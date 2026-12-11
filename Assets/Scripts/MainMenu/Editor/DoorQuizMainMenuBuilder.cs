using System.Collections.Generic;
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
    /// Rebuilds the Door Quiz Main Menu scene (MainMenu.unity) as an interactive Canvas.
    /// All text is in ENGLISH. Layout matches the approved visual references:
    ///   - Main Menu: Left-aligned title, subtitle & 4 buttons; 3 arched doors on the right.
    ///   - Options Menu: Centered mini-doors + title, rounded container card, 3 arched panels, BACK button.
    /// Menu: Door Quiz / Rebuild Main Menu
    /// </summary>
    public static class DoorQuizMenuBuilder
    {
        private const string ScenePath         = "Assets/MainMenu.unity";
        private const string LilitaFontPath    = "Assets/UI/Fonts/LilitaOne-Regular.ttf";
        private const string QuicksandFontPath = "Assets/UI/Fonts/Quicksand-Regular.ttf";
        private const string LilitaSdfPath     = "Assets/UI/Fonts/LilitaOne-Regular SDF.asset";
        private const string QuicksandSdfPath  = "Assets/UI/Fonts/Quicksand-Regular SDF.asset";

        // --- Color palette ---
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
        static Sprite spPill, spCircle, spGlow, spBeam;

        [MenuItem("Door Quiz/Rebuild Main Menu")]
        public static void Build()
        {
            DoorQuizSpriteGenerator.GenerateAll();
            LoadSprites();

            lilita    = LoadFont(LilitaSdfPath, LilitaFontPath);
            quicksand = LoadFont(QuicksandSdfPath, QuicksandFontPath);
            EnsureFrenchGlyphs(lilita);
            EnsureFrenchGlyphs(quicksand);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera();
            BuildCanvas();
            EditorSceneManager.SaveScene(scene, ScenePath);
            CleanBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Door Quiz: Main Menu scene rebuilt successfully.");
        }

        static void LoadSprites()
        {
            spArchDoorFill     = DoorQuizSpriteGenerator.Load("ArchDoorFill.png");
            spArchDoorOutline  = DoorQuizSpriteGenerator.Load("ArchDoorOutline.png");
            spArchPanelFill    = DoorQuizSpriteGenerator.Load("ArchPanelFill.png");
            spArchPanelOutline = DoorQuizSpriteGenerator.Load("ArchPanelOutline.png");
            spBtnFill          = DoorQuizSpriteGenerator.Load("MenuButtonFill.png");
            spBtnOutline       = DoorQuizSpriteGenerator.Load("MenuButtonOutline.png");
            spRectFill         = DoorQuizSpriteGenerator.Load("RoundedRectFill.png");
            spRectOutline      = DoorQuizSpriteGenerator.Load("RoundedRectOutline.png");
            spPill             = DoorQuizSpriteGenerator.Load("Pill.png");
            spCircle           = DoorQuizSpriteGenerator.Load("Circle.png");
            spGlow             = DoorQuizSpriteGenerator.Load("RadialGlow.png");
            spBeam             = DoorQuizSpriteGenerator.Load("FloorBeam.png");
        }

        static void CreateCamera()
        {
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BgNavy;
            cam.orthographic = true;
        }

        // ========== CANVAS ==========
        static void BuildCanvas()
        {
            var go = new GameObject("DoorQuizCanvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));

            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            RectTransform root = go.GetComponent<RectTransform>();

            // Fullscreen Dark Navy background
            var bg = Img("Background", root, BgNavy);
            Stretch(bg, 0);

            // Panels (each carries its own matching backdrop so transitions are clean)
            RectTransform mainPanel = StretchPanel("MainMenuPanel", root, true);
            RectTransform optPanel  = StretchPanel("OptionsPanel", root, true);

            BuildMainMenu(mainPanel,
                out Button playBtn,
                out Button contBtn,
                out Button optBtn,
                out Button quitBtn);

            BuildOptionsMenu(optPanel,
                out Button backBtn,
                out OptionsMenuController optCtrl);

            // Controller
            var ctrlGo = new GameObject("MainMenuController", typeof(MainMenuController));
            var ctrl = ctrlGo.GetComponent<MainMenuController>();
            Ref(ctrl, "mainMenuGroup",  mainPanel.GetComponent<CanvasGroup>());
            Ref(ctrl, "optionsGroup",   optPanel.GetComponent<CanvasGroup>());
            Ref(ctrl, "playButton",     playBtn);
            Ref(ctrl, "continueButton", contBtn);
            Ref(ctrl, "optionsButton",  optBtn);
            Ref(ctrl, "quitButton",     quitBtn);

            Ref(optCtrl, "menuController", ctrl);
            WireButtonOnClick(backBtn, optCtrl, "OnBackButton");

            optPanel.gameObject.SetActive(false);
        }

        // ========== MAIN MENU BACKDROP (3 Doors + Floor Perspective) ==========
        static void BuildMainMenuBackdrop(RectTransform parent)
        {
            var backdrop = StretchPanel("MainMenuBackdrop", parent, false);

            // Warm radial glow behind center door
            var glow = Img("DoorGlow", backdrop, new Color(Gold.r, Gold.g, Gold.b, 0.16f), spGlow);
            Rect(glow, V(0.67f, 0.48f), V(0.67f, 0.48f), V(0.5f, 0.5f), V(0, 40), V(920, 920));

            // Perspective floor grid below horizon (y = 216 from bottom)
            BuildFloorGrid(backdrop, 216f, 0.67f);

            // Floor light beam under center door
            var beam = Img("FloorBeam", backdrop, new Color(Gold.r, Gold.g, Gold.b, 0.18f), spBeam);
            Rect(beam, V(0.67f, 0f), V(0.67f, 0f), V(0.5f, 1f), V(0, 216f), V(680, 195));

            // Left flanking door (Dark Navy arch + BlueBorder outline)
            CreateArchDoor("LeftDoor", backdrop, V(0.535f, 0f), V(0, 216f), V(290, 480), DkBlue, BlueBorder, false);

            // Right flanking door (Dark Navy arch + BlueBorder outline)
            CreateArchDoor("RightDoor", backdrop, V(0.805f, 0f), V(0, 216f), V(290, 480), DkBlue, BlueBorder, false);

            // Center hero door (Primary Gold arch + LightGold rim + inner groove + handle)
            CreateArchDoor("CenterDoor", backdrop, V(0.67f, 0f), V(0, 216f), V(385, 585), Gold, LightGold, true);
        }

        static void CreateArchDoor(string name, RectTransform parent, Vector2 anchor, Vector2 pos, Vector2 size,
            Color fillCol, Color outlineCol, bool isHero)
        {
            float ppu = 256f / Mathf.Max(1f, size.x);
            var door = Img(name, parent, fillCol, spArchDoorFill, Image.Type.Sliced);
            door.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
            Rect(door, anchor, anchor, V(0.5f, 0f), pos, size);
            AddShadow(door, new Color(0, 0, 0, isHero ? 0.35f : 0.22f), V(8, -12));

            if (isHero)
            {
                // Inner arch groove
                var innerOutline = Img("InnerArch", door, new Color(DarkGold.r, DarkGold.g, DarkGold.b, 0.35f), spArchDoorOutline, Image.Type.Sliced);
                innerOutline.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
                Stretch(innerOutline, 22f);

                // Circular handle on the right
                var handle = Img("Handle", door, DarkGold, spCircle);
                Rect(handle, V(0.82f, 0.30f), V(0.82f, 0.30f), V(0.5f, 0.5f), V(0, 0), V(30, 30));
            }

            var outline = Img("Outline", door, outlineCol, spArchDoorOutline, Image.Type.Sliced);
            outline.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
            Stretch(outline, 0f);
        }

        static void BuildFloorGrid(RectTransform parent, float horizonY, float vanishX)
        {
            var grid = StretchPanel("FloorGrid", parent, false);

            // Horizon line
            var horizon = Img("HorizonLine", grid, new Color(BlueBorder.r, BlueBorder.g, BlueBorder.b, 0.38f));
            Rect(horizon, V(0, 0), V(1, 0), V(0.5f, 0), V(0, horizonY), V(0, 1.5f));

            // Horizontal perspective lines
            float[] yOffsets = { 172f, 118f, 52f };
            for (int i = 0; i < yOffsets.Length; i++)
            {
                var line = Img($"FloorH_{i}", grid, new Color(BlueBorder.r, BlueBorder.g, BlueBorder.b, 0.22f));
                Rect(line, V(0, 0), V(1, 0), V(0.5f, 0), V(0, yOffsets[i]), V(0, 1f));
            }

            // Converging perspective rays from vanishing point
            float[] angles = { -68f, -48f, -26f, 0f, 26f, 48f, 68f };
            for (int i = 0; i < angles.Length; i++)
            {
                var ray = Img($"FloorRay_{i}", grid, new Color(BlueBorder.r, BlueBorder.g, BlueBorder.b, 0.22f));
                Rect(ray, V(vanishX, 0), V(vanishX, 0), V(0.5f, 1f), V(0, horizonY), V(1.5f, 950f));
                ray.localRotation = Quaternion.Euler(0, 0, angles[i]);
            }
        }

        // ========== MAIN MENU CONTENT ==========
        static void BuildMainMenu(RectTransform parent,
            out Button playBtn,
            out Button contBtn,
            out Button optBtn,
            out Button quitBtn)
        {
            BuildMainMenuBackdrop(parent);

            // Left-aligned content column
            var content = new GameObject("LeftColumn", typeof(RectTransform)).GetComponent<RectTransform>();
            content.SetParent(parent, false);
            Rect(content, V(0, 0), V(0, 1), V(0, 0.5f), V(156, 0), V(560, 0));

            // Title "DOOR QUIZ"
            var title = Txt("Title", content, "DOOR QUIZ", lilita, 102, OffWhite, TextAlignmentOptions.Left);
            Rect(title.rectTransform, V(0, 1), V(1, 1), V(0, 1), V(0, -245), V(0, 118));
            AddShadow(title.gameObject, new Color(DarkGold.r, DarkGold.g, DarkGold.b, 0.85f), V(0, -6));

            // Subtitle
            var sub = Txt("Subtitle", content, "Three doors. One correct answer.", quicksand, 22,
                new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.85f), TextAlignmentOptions.Left);
            Rect(sub.rectTransform, V(0, 1), V(1, 1), V(0, 1), V(4, -372), V(0, 34));
            Localize(sub, "menu.subtitle");

            // Subtle gold divider
            var divider = Img("Divider", content, Gold);
            Rect(divider, V(0, 1), V(0, 1), V(0, 1), V(4, -418), V(54, 3));

            // Four buttons (exact order: PLAY, CONTINUE, OPTIONS, QUIT)
            float btnW = 460f;
            float startY = -460f;

            playBtn = MakeButton("PlayButton",     content, "PLAY",     V(0, 1), V(0, 1), V(0, 1), V(0, startY),         V(btnW, 82), true,  "menu.play");
            contBtn = MakeButton("ContinueButton", content, "CONTINUE", V(0, 1), V(0, 1), V(0, 1), V(0, startY - 98),    V(btnW, 68), false, "menu.continue");
            optBtn  = MakeButton("OptionsButton",  content, "OPTIONS",  V(0, 1), V(0, 1), V(0, 1), V(0, startY - 180),   V(btnW, 68), false, "menu.options");
            quitBtn = MakeButton("QuitButton",     content, "QUIT",     V(0, 1), V(0, 1), V(0, 1), V(0, startY - 262),   V(btnW, 68), false, "menu.quit");

            // Footer bottom-left
            var footer = Txt("Footer", parent, "University project · Unity · v0.1", quicksand, 15,
                new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.50f), TextAlignmentOptions.Left);
            Rect(footer.rectTransform, V(0, 0), V(0, 0), V(0, 0), V(156, 48), V(420, 26));
            Localize(footer, "menu.footer");
        }

        // ========== OPTIONS MENU ==========
        static void BuildOptionsMenu(RectTransform parent,
            out Button backBtn,
            out OptionsMenuController optCtrl)
        {
            var backdrop = StretchPanel("OptionsBackdrop", parent, false);

            // Subtle top glow behind OPTIONS title
            var topGlow = Img("TopGlow", backdrop, new Color(Gold.r, Gold.g, Gold.b, 0.12f), spGlow);
            Rect(topGlow, V(0.5f, 1f), V(0.5f, 1f), V(0.5f, 0.5f), V(0, -110), V(820, 420));

            // Large subtle flanking arch silhouettes on left and right edges
            CreateArchDoor("LeftFlankArch",  backdrop, V(0.03f, 0f), V(0, 0), V(520, 820), new Color(DkBlue.r, DkBlue.g, DkBlue.b, 0.45f), new Color(BlueBorder.r, BlueBorder.g, BlueBorder.b, 0.3f), false);
            CreateArchDoor("RightFlankArch", backdrop, V(0.97f, 0f), V(0, 0), V(520, 820), new Color(DkBlue.r, DkBlue.g, DkBlue.b, 0.45f), new Color(BlueBorder.r, BlueBorder.g, BlueBorder.b, 0.3f), false);

            // Subtle floor grid at bottom
            BuildFloorGrid(backdrop, 158f, 0.5f);

            // --- Header with mini 3-door icon + OPTIONS ---
            var header = new GameObject("Header", typeof(RectTransform)).GetComponent<RectTransform>();
            header.SetParent(parent, false);
            Rect(header, V(0.5f, 1f), V(0.5f, 1f), V(0.5f, 1f), V(0, -52), V(560, 100));

            BuildMiniDoorsIcon(header, V(-195, 2));

            var title = Txt("Title", header, "OPTIONS", lilita, 76, OffWhite, TextAlignmentOptions.Left);
            Rect(title.rectTransform, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0, 0.5f), V(-115, 0), V(380, 92));
            AddShadow(title.gameObject, new Color(DarkGold.r, DarkGold.g, DarkGold.b, 0.85f), V(0, -5));

            var sub = Txt("Subtitle", parent, "CUSTOMIZE YOUR EXPERIENCE", quicksand, 16, LightGold, TextAlignmentOptions.Center);
            sub.characterSpacing = 3.5f;
            Rect(sub.rectTransform, V(0.5f, 1f), V(0.5f, 1f), V(0.5f, 1f), V(0, -150), V(600, 26));
            Localize(sub, "options.subtitle");

            // --- Large rounded container card ---
            var card = Img("OptionsCard", parent, DkBlue, spRectFill, Image.Type.Sliced);
            Rect(card, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), V(0, -18), V(1340, 620));
            AddShadow(card, new Color(0, 0, 0, 0.35f), V(0, -14));

            var cardBorder = Img("CardOutline", card, BlueBorder, spRectOutline, Image.Type.Sliced);
            Stretch(cardBorder, 0f);

            // --- Three arched panels inside the card ---
            float panelW = 390f, panelH = 540f, spacing = 428f;

            var audioPanel   = MakeArchedSettingsPanel("AudioPanel",    card, "AUDIO",    V(-spacing, 0), V(panelW, panelH), false, "options.audio");
            var gamePanel    = MakeArchedSettingsPanel("GameplayPanel", card, "GAMEPLAY", V(0, 0),        V(panelW, panelH), true,  "options.gameplay");
            var displayPanel = MakeArchedSettingsPanel("DisplayPanel",  card, "DISPLAY",  V(spacing, 0),  V(panelW, panelH), false, "options.display");

            // --- Audio controls ---
            var masterSlider = MakeSlider("MasterVolume", audioPanel, "MASTER VOLUME", V(0, 75),   0.8f, null, out TMP_Text masterVal, "options.master");
            var musicSlider  = MakeSlider("MusicVolume",  audioPanel, "MUSIC VOLUME",  V(0, -25),  0.6f, null, out TMP_Text musicVal,  "options.music");
            var sfxSlider    = MakeSlider("SfxVolume",    audioPanel, "SFX VOLUME",    V(0, -125), 1.0f, null, out TMP_Text sfxVal,    "options.sfx");

            // --- Gameplay controls ---
            var sensSlider = MakeSlider("Sensitivity", gamePanel, "MOUSE SENSITIVITY", V(0, 75), 0.45f, "In-game cursor speed", out TMP_Text sensVal, "options.sensitivity", "options.sensitivity.sub");
            var invertToggle = MakeToggle("InvertY", gamePanel, "INVERT Y AXIS", V(0, -45), false, out TMP_Text invertStatus, "options.inverty");

            // --- Display controls ---
            var fsToggle = MakeToggle("Fullscreen", displayPanel, "FULLSCREEN", V(0, 95), true, out TMP_Text fsStatus, "options.fullscreen");
            var resDd    = MakeDropdown("Resolution", displayPanel, "RESOLUTION", V(0, -10), "options.resolution");
            MakeLanguageSelector(displayPanel, V(0, -125));

            // --- OptionsMenuController ---
            var optGo = new GameObject("OptionsMenuController", typeof(OptionsMenuController));
            optGo.transform.SetParent(parent, false);
            optCtrl = optGo.GetComponent<OptionsMenuController>();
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

            // --- BACK button (bottom-left) ---
            backBtn = MakeButton("BackButton", parent, "BACK", V(0.5f, 0.5f), V(0.5f, 0.5f), V(0, 0.5f),
                V(-670, -415), V(330, 68), false, "options.back");

            // --- Footer (bottom-right) ---
            var footer = Txt("Footer", parent, "University project · Unity · v0.1", quicksand, 15,
                new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.50f), TextAlignmentOptions.Right);
            Rect(footer.rectTransform, V(0.5f, 0.5f), V(0.5f, 0.5f), V(1, 0.5f), V(670, -415), V(420, 26));
            Localize(footer, "menu.footer");
        }

        static void BuildMiniDoorsIcon(RectTransform parent, Vector2 pos)
        {
            var icon = new GameObject("MiniDoorsIcon", typeof(RectTransform)).GetComponent<RectTransform>();
            icon.SetParent(parent, false);
            Rect(icon, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, V(100, 82));

            CreateSimpleMiniDoor("MiniLeft",  icon, V(0.22f, 0f), V(38, 56), DkBlue, BlueBorder);
            CreateSimpleMiniDoor("MiniRight", icon, V(0.78f, 0f), V(38, 56), DkBlue, BlueBorder);
            var center = CreateSimpleMiniDoor("MiniCenter", icon, V(0.5f, 0f), V(48, 72), Gold, LightGold);
            var dot = Img("Handle", center, DarkGold, spCircle);
            Rect(dot, V(0.78f, 0.35f), V(0.78f, 0.35f), V(0.5f, 0.5f), V(0, 0), V(6, 6));
        }

        static RectTransform CreateSimpleMiniDoor(string name, RectTransform parent, Vector2 anchor, Vector2 size, Color fill, Color outlineCol)
        {
            var door = Img(name, parent, fill, spArchDoorFill, Image.Type.Simple);
            Rect(door, anchor, anchor, V(0.5f, 0f), Vector2.zero, size);
            var outline = Img("Outline", door, outlineCol, spArchDoorOutline, Image.Type.Simple);
            Stretch(outline, 0f);
            return door;
        }

        // ========== ARCHED SETTINGS PANEL ==========
        static RectTransform MakeArchedSettingsPanel(string name, RectTransform parent, string heading,
            Vector2 pos, Vector2 size, bool goldBorder, string locKey = null)
        {
            float ppu = 256f / Mathf.Max(1f, size.x);
            var panel = Img(name, parent, BgNavy, spArchPanelFill, Image.Type.Sliced);
            panel.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
            Rect(panel, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, size);

            var outline = Img("Outline", panel, goldBorder ? Gold : BlueBorder, spArchPanelOutline, Image.Type.Sliced);
            outline.GetComponent<Image>().pixelsPerUnitMultiplier = ppu;
            Stretch(outline, 0f);

            var hd = Txt("Heading", panel, heading, lilita, 30, Gold, TextAlignmentOptions.Center);
            Rect(hd.rectTransform, V(0.5f, 1f), V(0.5f, 1f), V(0.5f, 1f), V(0, -108), V(320, 42));
            if (!string.IsNullOrEmpty(locKey)) Localize(hd, locKey);

            return panel;
        }

        // ========== BUTTON ==========
        static Button MakeButton(string name, RectTransform parent, string label,
            Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size, bool isPrimary, string locKey = null)
        {
            Color borderCol = isPrimary ? LightGold : BlueBorder;
            Color faceCol   = isPrimary ? Gold      : DkBlue;
            Color textCol   = isPrimary ? BgNavy    : OffWhite;
            float fontSize  = isPrimary ? 34f       : 26f;

            var root = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(parent, false);
            Rect(root, aMin, aMax, pivot, pos, size);

            var face = Img("Face", root, faceCol, spBtnFill, Image.Type.Sliced, true);
            Stretch(face, 0f);
            AddShadow(face, new Color(0, 0, 0, 0.35f), V(0, -5));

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
            Rect(txt.rectTransform, V(0, 0), V(1, 1), V(0.5f, 0.5f), V(-12, 0), V(-96, 0));
            if (!string.IsNullOrEmpty(locKey)) Localize(txt, locKey);

            // Circular dot ornament on the right side
            var dot = Img("Dot", face, isPrimary ? DarkGold : Gold, spCircle);
            Rect(dot, V(1, 0.5f), V(1, 0.5f), V(1, 0.5f), V(-34, 0), V(12, 12));

            return btn;
        }

        // ========== SLIDER ==========
        static Slider MakeSlider(string name, RectTransform parent, string label,
            Vector2 pos, float defaultVal, string subLabel, out TMP_Text valueLabel, string locKey = null, string subLocKey = null)
        {
            var row = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, V(310, 74));

            var lbl = Txt("Label", row, label, quicksand, 17, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0, 1), V(1, 1), V(0, 1), V(0, -2), V(-72, 24));
            if (!string.IsNullOrEmpty(locKey)) Localize(lbl, locKey);

            valueLabel = Txt("Value", row, $"{Mathf.RoundToInt(defaultVal * 100)}%", quicksand, 17, Gold, TextAlignmentOptions.Right);
            valueLabel.fontStyle = FontStyles.Bold;
            Rect(valueLabel.rectTransform, V(1, 1), V(1, 1), V(1, 1), V(0, -2), V(68, 24));

            var sliderRoot = Img("Slider", row, Color.clear, null, Image.Type.Simple, true);
            Rect(sliderRoot, V(0, 0.5f), V(1, 0.5f), V(0.5f, 0.5f), V(0, -2), V(0, 26));
            var slider = sliderRoot.gameObject.AddComponent<Slider>();
            slider.minValue = 0f; slider.maxValue = 1f; slider.value = defaultVal;

            var track = Img("Background", sliderRoot, MutedBlue, spPill, Image.Type.Sliced);
            track.GetComponent<Image>().pixelsPerUnitMultiplier = 6f;
            Rect(track, V(0, 0.5f), V(1, 0.5f), V(0.5f, 0.5f), Vector2.zero, V(0, 10));

            var fillArea = new GameObject("FillArea", typeof(RectTransform)).GetComponent<RectTransform>();
            fillArea.SetParent(sliderRoot, false);
            fillArea.anchorMin = new Vector2(0, 0.5f); fillArea.anchorMax = new Vector2(1, 0.5f);
            fillArea.sizeDelta = new Vector2(-16, 10);
            var fill = Img("Fill", fillArea, Gold, spPill, Image.Type.Sliced);
            fill.GetComponent<Image>().pixelsPerUnitMultiplier = 6f;
            Stretch(fill, 0);

            var handleArea = new GameObject("HandleSlideArea", typeof(RectTransform)).GetComponent<RectTransform>();
            handleArea.SetParent(sliderRoot, false);
            handleArea.anchorMin = new Vector2(0, 0.5f); handleArea.anchorMax = new Vector2(1, 0.5f);
            handleArea.sizeDelta = new Vector2(-24, 0);

            var handle = Img("Handle", handleArea, LightGold, spCircle, Image.Type.Simple, true);
            Rect(handle, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), Vector2.zero, V(24, 24));
            AddShadow(handle, new Color(0, 0, 0, 0.35f), V(0, -2));

            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.direction = Slider.Direction.LeftToRight;
            sliderRoot.gameObject.AddComponent<UIAnimationController>();

            if (!string.IsNullOrEmpty(subLabel))
            {
                var sub = Txt("SubLabel", row, subLabel, quicksand, 13, new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.5f), TextAlignmentOptions.Left);
                Rect(sub.rectTransform, V(0, 0), V(1, 0), V(0, 0), V(0, -6), V(0, 20));
                if (!string.IsNullOrEmpty(subLocKey)) Localize(sub, subLocKey);
            }

            return slider;
        }

        // ========== TOGGLE (iOS-style pill) ==========
        static Toggle MakeToggle(string name, RectTransform parent, string label, Vector2 pos, bool defaultOn, out TMP_Text statusLabel, string locKey = null)
        {
            var row = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, V(310, 56));

            var lbl = Txt("Label", row, label, quicksand, 17, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0, 1), V(1, 1), V(0, 1), V(0, -4), V(-90, 24));
            if (!string.IsNullOrEmpty(locKey)) Localize(lbl, locKey);

            statusLabel = Txt("Status", row, defaultOn ? "Enabled" : "Disabled", quicksand, 13,
                new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.55f), TextAlignmentOptions.Left);
            Rect(statusLabel.rectTransform, V(0, 0), V(1, 0), V(0, 0), V(0, 4), V(-90, 20));

            var pill = Img("ToggleBg", row, defaultOn ? Gold : MutedBlue, spPill, Image.Type.Sliced, true);
            pill.GetComponent<Image>().pixelsPerUnitMultiplier = 1.8f;
            Rect(pill, V(1, 0.5f), V(1, 0.5f), V(1, 0.5f), V(0, 0), V(70, 34));
            var toggle = pill.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = pill.GetComponent<Image>();
            toggle.isOn = defaultOn;

            var knob = Img("Knob", pill, OffWhite, spCircle, Image.Type.Simple, true);
            Rect(knob, V(0, 0.5f), V(0, 0.5f), V(0.5f, 0.5f), V(defaultOn ? 52f : 18f, 0), V(24, 24));
            AddShadow(knob, new Color(0, 0, 0, 0.25f), V(0, -2));

            var check = Img("Checkmark", pill, Color.clear);
            Stretch(check, 0);
            toggle.graphic = check.GetComponent<Image>();

            var sw = pill.gameObject.AddComponent<UIToggleSwitch>();
            var so = new SerializedObject(sw);
            so.FindProperty("knob").objectReferenceValue = knob;
            so.FindProperty("background").objectReferenceValue = pill.GetComponent<Image>();
            so.FindProperty("onX").floatValue = 52f;
            so.FindProperty("offX").floatValue = 18f;
            so.ApplyModifiedPropertiesWithoutUndo();

            pill.gameObject.AddComponent<UIAnimationController>();
            return toggle;
        }

        // ========== DROPDOWN ==========
        static TMP_Dropdown MakeDropdown(string name, RectTransform parent, string label, Vector2 pos, string locKey = null)
        {
            var row = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, V(310, 92));

            var lbl = Txt("Label", row, label, quicksand, 17, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0, 1), V(1, 1), V(0, 1), V(0, -2), V(0, 24));
            if (!string.IsNullOrEmpty(locKey)) Localize(lbl, locKey);

            var ddBg = Img("Dropdown", row, DkBlue, spRectFill, Image.Type.Sliced, true);
            Rect(ddBg, V(0, 0), V(1, 0), V(0.5f, 0), V(0, 4), V(0, 46));
            var ddOutline = Img("Outline", ddBg, BlueBorder, spRectOutline, Image.Type.Sliced);
            Stretch(ddOutline, 0f);

            var dd = ddBg.gameObject.AddComponent<TMP_Dropdown>();

            var caption = Txt("Label", ddBg, "1920 × 1080", quicksand, 16, OffWhite, TextAlignmentOptions.Left);
            caption.fontStyle = FontStyles.Bold;
            Rect(caption.rectTransform, V(0, 0), V(1, 1), V(0.5f, 0.5f), V(16, 0), V(-56, 0));

            var arrow = Txt("Arrow", ddBg, "v", quicksand, 16, Gold, TextAlignmentOptions.Center);
            arrow.fontStyle = FontStyles.Bold;
            Rect(arrow.rectTransform, V(1, 0.5f), V(1, 0.5f), V(0.5f, 0.5f), V(-22, 0), V(24, 24));

            var template = Img("Template", ddBg, DkBlue, spRectFill, Image.Type.Sliced, true);
            Rect(template, V(0, 0), V(1, 0), V(0.5f, 1), V(0, -6), V(0, 172));
            var scroll = template.gameObject.AddComponent<ScrollRect>();

            var viewport = Img("Viewport", template, DkBlue, spRectFill, Image.Type.Sliced, true);
            Stretch(viewport, 2);
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = true;

            var content = new GameObject("Content", typeof(RectTransform),
                typeof(VerticalLayoutGroup),
                typeof(ContentSizeFitter)).GetComponent<RectTransform>();
            content.SetParent(viewport, false);
            Rect(content, V(0, 1), V(1, 1), V(0.5f, 1), Vector2.zero, V(0, 42));
            var layout = content.GetComponent<VerticalLayoutGroup>();
            layout.childControlWidth = true; layout.childControlHeight = true;
            layout.childForceExpandWidth = true; layout.childForceExpandHeight = false;
            layout.spacing = 2;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var item = Img("Item", content, new Color(DkBlue.r, DkBlue.g, DkBlue.b, 0.98f), null, Image.Type.Simple, true);
            item.gameObject.AddComponent<LayoutElement>().preferredHeight = 40;
            var itemToggle = item.gameObject.AddComponent<Toggle>();
            itemToggle.targetGraphic = item.GetComponent<Image>();
            var itemCheck = Img("Item Checkmark", item, Gold, spCircle);
            Rect(itemCheck, V(0, 0.5f), V(0, 0.5f), V(0.5f, 0.5f), V(14, 0), V(8, 8));
            itemToggle.graphic = itemCheck.GetComponent<Image>();
            var itemLabel = Txt("Item Label", item, "Option", quicksand, 15, OffWhite, TextAlignmentOptions.Left);
            Rect(itemLabel.rectTransform, V(0, 0), V(1, 1), V(0.5f, 0.5f), V(30, 0), V(-40, 0));

            scroll.viewport = viewport; scroll.content = content;
            scroll.horizontal = false; scroll.vertical = true;
            dd.template = template; dd.captionText = caption;
            dd.itemText = itemLabel;
            dd.targetGraphic = ddBg.GetComponent<Image>();
            ddBg.gameObject.AddComponent<UIAnimationController>();
            template.gameObject.SetActive(false);
            return dd;
        }

        // ========== LANGUAGE SELECTOR (EN | FR) ==========
        static void MakeLanguageSelector(RectTransform parent, Vector2 pos)
        {
            var row = new GameObject("LanguageRow", typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), pos, V(310, 56));

            var lbl = Txt("Label", row, "Language", quicksand, 17, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0, 0.5f), V(1, 0.5f), V(0, 0.5f), Vector2.zero, V(-146, 26));
            Localize(lbl, "options.language");

            var selector = row.gameObject.AddComponent<LanguageSelectorUI>();

            var enBtn = MakeLangPill("EnPill", row, "EN", V(-62, 0), true, out Image enBg, out TMP_Text enTxt);
            var frBtn = MakeLangPill("FrPill", row, "FR", V(0, 0),   false, out Image frBg, out TMP_Text frTxt);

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
            Rect(pill, V(1, 0.5f), V(1, 0.5f), V(1, 0.5f), rightOffset, V(56, 34));

            var btn = pill.gameObject.AddComponent<Button>();
            btn.targetGraphic = bgImg;
            pill.gameObject.AddComponent<UIAnimationController>();

            txt = Txt("Text", pill, text, lilita, 18, active ? BgNavy : OffWhite, TextAlignmentOptions.Center);
            Stretch(txt.rectTransform, 0);
            return btn;
        }

        static void Localize(TMP_Text target, string key)
        {
            var loc = target.gameObject.AddComponent<LocalizedText>();
            var so = new SerializedObject(loc);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void EnsureFrenchGlyphs(TMP_FontAsset fontAsset)
        {
            if (fontAsset == null) return;
            const string frenchChars = "éèêàâçîôùœ«»ÉÈÊÀÂÇÎÔÙŒ·×";
            fontAsset.TryAddCharacters(frenchChars);
            EditorUtility.SetDirty(fontAsset);
        }

        // ========== HELPERS ==========
        static RectTransform Img(string name, RectTransform parent, Color col,
            Sprite sprite = null, Image.Type type = Image.Type.Simple, bool raycast = false)
        {
            var rt = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            var img = rt.GetComponent<Image>();
            img.color = col;
            img.sprite = sprite;
            img.type = type;
            img.raycastTarget = raycast;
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
            Stretch(rt, 0);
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

        static void WireButtonOnClick(Button button, Object target, string methodName)
        {
            var so = new SerializedObject(button);
            var onClick = so.FindProperty("m_OnClick");
            var calls = onClick.FindPropertyRelative("m_PersistentCalls.m_Calls");
            calls.arraySize = 1;
            var call = calls.GetArrayElementAtIndex(0);
            call.FindPropertyRelative("m_Target").objectReferenceValue = target;
            call.FindPropertyRelative("m_MethodName").stringValue = methodName;
            call.FindPropertyRelative("m_Mode").intValue = 1;
            call.FindPropertyRelative("m_CallState").intValue = 2;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void CleanBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
            foreach (var s in EditorBuildSettings.scenes)
            {
                if (s.path != ScenePath && System.IO.File.Exists(s.path))
                    scenes.Add(s);
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        static TMP_FontAsset LoadFont(string sdfPath, string ttfPath)
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(sdfPath);
            if (font != null) return font;
            var src = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (src == null) throw new System.InvalidOperationException($"Missing font: {ttfPath}");
            var prev = Selection.objects;
            try
            {
                Selection.activeObject = src;
                EditorApplication.ExecuteMenuItem("Assets/Create/TextMeshPro/Font Asset/SDF");
            }
            finally { Selection.objects = prev; }
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(sdfPath);
            if (font == null) throw new System.InvalidOperationException($"Could not create SDF font at {sdfPath}");
            return font;
        }

        static Color H(string hex) { ColorUtility.TryParseHtmlString($"#{hex}", out Color c); return c; }
        static Vector2 V(float x, float y) => new Vector2(x, y);
    }
}
