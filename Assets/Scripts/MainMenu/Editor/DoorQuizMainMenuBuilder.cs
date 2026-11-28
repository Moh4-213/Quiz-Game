using System.Collections.Generic;
using DoorQuiz.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace DoorQuiz.Editor
{
    /// <summary>
    /// Rebuilds the Door Quiz Main Menu scene from code.
    /// All text is in ENGLISH. Layout matches the approved visual reference:
    ///   - Left side: title + subtitle + buttons (left-aligned)
    ///   - Right side: three architectural arched doors (center gold, flanking navy)
    /// Menu: Door Quiz / Rebuild Main Menu
    /// </summary>
    public static class DoorQuizMenuBuilder
    {
        private const string ScenePath          = "Assets/MainMenu.unity";
        private const string LilitaFontPath     = "Assets/UI/Fonts/LilitaOne-Regular.ttf";
        private const string QuicksandFontPath  = "Assets/UI/Fonts/Quicksand-Regular.ttf";
        private const string LilitaSdfPath      = "Assets/UI/Fonts/LilitaOne-Regular SDF.asset";
        private const string QuicksandSdfPath   = "Assets/UI/Fonts/Quicksand-Regular SDF.asset";

        // --- Color palette ---
        static readonly Color BgNavy       = H("141B2D");
        static readonly Color DkBlue       = H("232C49");
        static readonly Color MutedBlue    = H("3A4570");
        static readonly Color BlueBorder   = H("55638F");
        static readonly Color Gold         = H("F2B84B");
        static readonly Color LightGold    = H("FFD98A");
        static readonly Color DarkGold     = H("8A5A00");
        static readonly Color OffWhite     = H("F4F1E8");

        static TMP_FontAsset lilita;
        static TMP_FontAsset quicksand;

        [MenuItem("Door Quiz/Rebuild Main Menu")]
        public static void Build()
        {
            lilita    = LoadFont(LilitaSdfPath, LilitaFontPath);
            quicksand = LoadFont(QuicksandSdfPath, QuicksandFontPath);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildCanvas();
            EditorSceneManager.SaveScene(scene, ScenePath);
            CleanBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Door Quiz: Main Menu scene rebuilt successfully.");
        }

        // ========== CANVAS ==========
        static void BuildCanvas()
        {
            var go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));

            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            RectTransform root = go.GetComponent<RectTransform>();

            // Background
            Img("Background", root, BgNavy, true);

            // Decorative elements (behind everything)
            BuildBackdrop(root);

            // Panels
            RectTransform mainPanel = StretchPanel("MainMenuPanel", root, true);
            RectTransform optPanel  = StretchPanel("OptionsPanel", root, true);

            // Build content
            BuildMainMenu(mainPanel,
                out UnityEngine.UI.Button playBtn,
                out UnityEngine.UI.Button contBtn,
                out UnityEngine.UI.Button optBtn,
                out UnityEngine.UI.Button quitBtn);

            BuildOptionsMenu(optPanel,
                out UnityEngine.UI.Button backBtn,
                out OptionsMenuController optCtrl);

            // Controller
            var ctrlGo = new GameObject("MainMenuController", typeof(MainMenuController));
            var ctrl = ctrlGo.GetComponent<MainMenuController>();
            Ref(ctrl, "mainMenuGroup", mainPanel.GetComponent<CanvasGroup>());
            Ref(ctrl, "optionsGroup",  optPanel.GetComponent<CanvasGroup>());
            Ref(ctrl, "playButton",     playBtn);
            Ref(ctrl, "continueButton", contBtn);
            Ref(ctrl, "optionsButton",  optBtn);
            Ref(ctrl, "quitButton",     quitBtn);

            // Wire options back button
            Ref(optCtrl, "menuController", ctrl);

            // Wire backBtn onClick to optCtrl.OnBackButton via SerializedObject
            WireButtonOnClick(backBtn, optCtrl, "OnBackButton");

            optPanel.gameObject.SetActive(false);
        }

        // ========== BACKDROP (three doors on the right) ==========
        static void BuildBackdrop(RectTransform root)
        {
            // --- Three doors on the right side of the screen ---
            // Left door (small navy arch)
            var leftDoor = Img("LeftDoor", root, DkBlue);
            Rect(leftDoor, V(.55f,.05f), V(.55f,1f), V(.5f,.5f), V(80,10), V(240,660));
            AddShadow(leftDoor, new Color(0,0,0,.2f), V(8,-10));

            // Center door (large gold arch — focal point)
            var centerDoor = Img("CenterDoor", root, Gold);
            Rect(centerDoor, V(.68f,.03f), V(.68f,1f), V(.5f,.5f), V(0,0), V(310,780));
            AddShadow(centerDoor, new Color(0,0,0,.35f), V(12,-16));

            // Inner door panel (slightly darker gold)
            var innerDoor = Img("InnerDoor", centerDoor, new Color(Gold.r*.92f, Gold.g*.88f, Gold.b*.78f, 1f));
            Rect(innerDoor, V(.5f,0), V(.5f,1), V(.5f,.5f), V(0,0), V(-50,0));
            innerDoor.anchorMin = new Vector2(0.08f, 0.04f);
            innerDoor.anchorMax = new Vector2(0.92f, 0.96f);
            innerDoor.offsetMin = Vector2.zero;
            innerDoor.offsetMax = Vector2.zero;

            // Door handle
            var handle = Img("Handle", centerDoor, DarkGold);
            Rect(handle, V(.72f,.42f), V(.72f,.42f), V(.5f,.5f), V(0,0), V(16,16));

            // Right door (small navy arch)
            var rightDoor = Img("RightDoor", root, DkBlue);
            Rect(rightDoor, V(.84f,.05f), V(.84f,1f), V(.5f,.5f), V(0,10), V(220,620));
            AddShadow(rightDoor, new Color(0,0,0,.2f), V(8,-10));

            // Floor glow under center door
            var glow = Img("FloorGlow", root, new Color(Gold.r, Gold.g, Gold.b, .12f));
            Rect(glow, V(.68f,0), V(.68f,0), V(.5f,0), V(0,20), V(380,80));

            // Horizon line
            var horizon = Img("HorizonLine", root, new Color(BlueBorder.r, BlueBorder.g, BlueBorder.b, .4f));
            Rect(horizon, V(0,0), V(1,0), V(.5f,0), V(0,94), V(0,1));

            // Subtle edge lines
            var leftEdge = Img("LeftEdge", root, new Color(MutedBlue.r, MutedBlue.g, MutedBlue.b, .35f));
            Rect(leftEdge, V(0,.08f), V(0,.92f), V(0,.5f), V(72,0), V(1,0));
            var rightEdge = Img("RightEdge", root, new Color(MutedBlue.r, MutedBlue.g, MutedBlue.b, .35f));
            Rect(rightEdge, V(1,.08f), V(1,.92f), V(1,.5f), V(-72,0), V(1,0));

            // Decorative corner arches (top-right, bottom-right)
            var trArch = Img("TopRightArch", root, new Color(MutedBlue.r, MutedBlue.g, MutedBlue.b, .15f));
            Rect(trArch, V(1,1), V(1,1), V(1,1), V(-40,-40), V(180,180));
            var brArch = Img("BottomRightArch", root, new Color(MutedBlue.r, MutedBlue.g, MutedBlue.b, .12f));
            Rect(brArch, V(1,0), V(1,0), V(1,0), V(-60,60), V(140,140));

            // Grid lines under doors (perspective effect)
            for (int i = 0; i < 5; i++)
            {
                float alpha = Mathf.Lerp(.2f, .06f, i / 4f);
                var gridLine = Img($"GridLine_{i}", root, new Color(BlueBorder.r, BlueBorder.g, BlueBorder.b, alpha));
                float y = 20 + i * 15;
                Rect(gridLine, V(.52f,0), V(.88f,0), V(.5f,0), V(0,y), V(0,1));
            }
        }

        // ========== MAIN MENU ==========
        static void BuildMainMenu(RectTransform parent,
            out UnityEngine.UI.Button playBtn,
            out UnityEngine.UI.Button contBtn,
            out UnityEngine.UI.Button optBtn,
            out UnityEngine.UI.Button quitBtn)
        {
            // Left-aligned content area
            var content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>();
            content.SetParent(parent, false);
            Rect(content, V(0,0), V(.42f,1), V(0,.5f), V(92,0), V(0,0));

            // Title "DOOR QUIZ" — large, bold, top-left
            var title = Txt("Title", content, "DOOR QUIZ", lilita, 92, OffWhite, TextAlignmentOptions.Left);
            Rect(title.rectTransform, V(0,1), V(1,1), V(0,1), V(0,-120), V(0,110));
            AddShadow(title.gameObject, new Color(0,0,0,.4f), V(5,-6));

            // Subtitle
            var sub = Txt("Subtitle", content, "Three doors. One correct answer.", quicksand, 19, new Color(OffWhite.r, OffWhite.g, OffWhite.b, .8f), TextAlignmentOptions.Left);
            Rect(sub.rectTransform, V(0,1), V(1,1), V(0,1), V(4,-250), V(0,30));

            // Gold divider
            var divider = Img("Divider", content, Gold);
            Rect(divider, V(0,1), V(0,1), V(0,1), V(4,-296), V(50,3));

            // --- Buttons ---
            float btnW = 370, btnH = 76;
            float secW = 310, secH = 60;
            float startY = -340;

            playBtn = MakeButton("PlayButton", content, "PLAY", V(0,1), V(0,1), V(0,1),
                V(0, startY), V(btnW, btnH), true);

            contBtn = MakeButton("ContinueButton", content, "CONTINUE", V(0,1), V(0,1), V(0,1),
                V(26, startY - 90), V(secW, secH), false);

            optBtn = MakeButton("OptionsButton", content, "OPTIONS", V(0,1), V(0,1), V(0,1),
                V(26, startY - 158), V(secW, secH), false);

            quitBtn = MakeButton("QuitButton", content, "QUIT", V(0,1), V(0,1), V(0,1),
                V(26, startY - 226), V(secW, secH), false);

            // Footer
            var footer = Txt("Footer", parent, "University project · Unity · v0.1", quicksand, 14,
                new Color(OffWhite.r, OffWhite.g, OffWhite.b, .45f), TextAlignmentOptions.Left);
            Rect(footer.rectTransform, V(0,0), V(0,0), V(0,0), V(92,38), V(400,24));
        }

        // ========== OPTIONS MENU ==========
        static void BuildOptionsMenu(RectTransform parent,
            out UnityEngine.UI.Button backBtn,
            out OptionsMenuController optCtrl)
        {
            // OPTIONS title centered
            var title = Txt("Title", parent, "OPTIONS", lilita, 56, OffWhite, TextAlignmentOptions.Center);
            Rect(title.rectTransform, V(.5f,1), V(.5f,1), V(.5f,1), V(0,-72), V(500,70));

            // Subtitle
            var sub = Txt("Subtitle", parent, "CUSTOMIZE YOUR EXPERIENCE", quicksand, 17, LightGold, TextAlignmentOptions.Center);
            sub.characterSpacing = 3f;
            Rect(sub.rectTransform, V(.5f,1), V(.5f,1), V(.5f,1), V(0,-134), V(600,28));

            // Gold divider
            var div = Img("Divider", parent, Gold);
            Rect(div, V(.5f,1), V(.5f,1), V(.5f,1), V(0,-172), V(50,3));

            // --- Container card with border ---
            var cardBorder = Img("CardBorder", parent, BlueBorder);
            Rect(cardBorder, V(.5f,.5f), V(.5f,.5f), V(.5f,.5f), V(0,-20), V(1540,610));
            AddShadow(cardBorder, new Color(0,0,0,.3f), V(10,-14));

            var card = Img("Card", cardBorder, new Color(DkBlue.r, DkBlue.g, DkBlue.b, .92f));
            Stretch(card, 3);

            // --- Three settings panels ---
            float panelW = 460, panelH = 530, panelSpacing = 500;

            var audioPanel   = MakeSettingsPanel("AudioPanel",   card, "AUDIO",    V(-panelSpacing,0), V(panelW,panelH), false);
            var gamePanel    = MakeSettingsPanel("GameplayPanel", card, "GAMEPLAY", V(0,0),             V(panelW,panelH), true);  // gold border
            var displayPanel = MakeSettingsPanel("DisplayPanel", card, "DISPLAY",  V(panelSpacing,0),  V(panelW,panelH), false);

            // --- Audio controls ---
            var masterSlider = MakeSlider("MasterVolume", audioPanel, "MASTER VOLUME", V(0,100), 0.8f, out TMP_Text masterVal);
            var musicSlider  = MakeSlider("MusicVolume",  audioPanel, "MUSIC VOLUME",  V(0,0),   0.6f, out TMP_Text musicVal);
            var sfxSlider    = MakeSlider("SfxVolume",    audioPanel, "SFX VOLUME",    V(0,-100), 1f, out TMP_Text sfxVal);

            // --- Gameplay controls ---
            var sensSlider = MakeSlider("Sensitivity", gamePanel, "MOUSE SENSITIVITY", V(0,100), 0.45f, out TMP_Text sensVal);
            sensSlider.minValue = 0f;
            sensSlider.maxValue = 1f;
            sensSlider.value = 0.45f;
            sensVal.text = "45%";
            var invertToggle = MakeToggle("InvertY", gamePanel, "INVERT Y AXIS", V(0,-30));

            // --- Display controls ---
            var fsToggle     = MakeToggle("Fullscreen", displayPanel, "FULLSCREEN", V(0,100));
            var resDd        = MakeDropdown("Resolution", displayPanel, "RESOLUTION", V(0,-30));

            // --- OptionsMenuController ---
            var optGo = new GameObject("OptionsMenuController", typeof(OptionsMenuController));
            optGo.transform.SetParent(parent, false);
            optCtrl = optGo.GetComponent<OptionsMenuController>();
            Ref(optCtrl, "masterVolumeSlider",    masterSlider);
            Ref(optCtrl, "musicVolumeSlider",     musicSlider);
            Ref(optCtrl, "sfxVolumeSlider",       sfxSlider);
            Ref(optCtrl, "masterVolumeValue",     masterVal);
            Ref(optCtrl, "musicVolumeValue",      musicVal);
            Ref(optCtrl, "sfxVolumeValue",        sfxVal);
            Ref(optCtrl, "mouseSensitivitySlider",sensSlider);
            Ref(optCtrl, "invertYToggle",         invertToggle);
            Ref(optCtrl, "mouseSensitivityValue", sensVal);
            Ref(optCtrl, "fullscreenToggle",      fsToggle);
            Ref(optCtrl, "resolutionDropdown",    resDd);

            // --- BACK button ---
            backBtn = MakeButton("BackButton", parent, "BACK", V(0,0), V(0,0), V(0,0),
                V(92,56), V(270,60), false);

            // Footer (right-aligned)
            var footer = Txt("Footer", parent, "University project · Unity · v0.1", quicksand, 14,
                new Color(OffWhite.r, OffWhite.g, OffWhite.b, .45f), TextAlignmentOptions.Right);
            Rect(footer.rectTransform, V(1,0), V(1,0), V(1,0), V(-92,38), V(400,24));
        }

        // ========== SETTINGS PANEL ==========
        static RectTransform MakeSettingsPanel(string name, RectTransform parent, string heading,
            Vector2 pos, Vector2 size, bool goldBorder)
        {
            Color borderCol = goldBorder ? Gold : BlueBorder;
            var border = Img(name + "Border", parent, borderCol);
            Rect(border, V(.5f,.5f), V(.5f,.5f), V(.5f,.5f), pos, size);

            var panel = Img(name, border, new Color(BgNavy.r, BgNavy.g, BgNavy.b, .85f));
            Stretch(panel, 3);

            // Heading
            var hd = Txt("Heading", panel, heading, lilita, 26, LightGold, TextAlignmentOptions.Center);
            Rect(hd.rectTransform, V(.5f,1), V(.5f,1), V(.5f,1), V(0,-44), V(380,40));

            // Heading underline
            var line = Img("HeadingLine", panel, Gold);
            Rect(line, V(.5f,1), V(.5f,1), V(.5f,1), V(0,-72), V(44,2));

            return panel;
        }

        // ========== BUTTON ==========
        static UnityEngine.UI.Button MakeButton(string name, RectTransform parent, string label,
            Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size, bool isPrimary)
        {
            Color borderCol = isPrimary ? LightGold : BlueBorder;
            Color faceCol   = isPrimary ? Gold      : DkBlue;
            Color textCol   = isPrimary ? DarkGold  : OffWhite;
            float fontSize  = isPrimary ? 32f       : 24f;

            var border = Img(name, parent, borderCol);
            Rect(border, aMin, aMax, pivot, pos, size);
            AddShadow(border, new Color(0,0,0,.28f), V(5,-6));

            var face = Img("Face", border, faceCol, true);
            Stretch(face, 3);
            var btn = face.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.targetGraphic = face.GetComponent<UnityEngine.UI.Image>();

            var colors = btn.colors;
            colors.normalColor      = Color.white;
            colors.highlightedColor = isPrimary ? new Color(1,.94f,.75f) : new Color(1.14f,1.14f,1.24f);
            colors.pressedColor     = isPrimary ? new Color(.85f,.66f,.24f) : new Color(.62f,.68f,.88f);
            colors.selectedColor    = colors.highlightedColor;
            colors.disabledColor    = new Color(.26f,.3f,.43f);
            colors.fadeDuration     = .14f;
            btn.colors = colors;

            face.gameObject.AddComponent<UIAnimationController>();

            var txt = Txt("Label", face, label, lilita, fontSize, textCol, TextAlignmentOptions.Center);
            Stretch(txt.rectTransform, 0);
            txt.margin = new Vector4(16,4,40,0);

            // Gold diamond ornament on right side
            var diamond = Img("Diamond", face, isPrimary ? DarkGold : Gold);
            Rect(diamond, V(1,.5f), V(1,.5f), V(1,.5f), V(-24,0), V(10,10));
            diamond.localRotation = Quaternion.Euler(0,0,45);

            return btn;
        }

        // ========== SLIDER ==========
        static UnityEngine.UI.Slider MakeSlider(string name, RectTransform parent, string label,
            Vector2 pos, float defaultVal, out TMP_Text valueLabel)
        {
            var row = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(.5f,.5f), V(.5f,.5f), V(.5f,.5f), pos, V(380,70));

            // Label
            var lbl = Txt("Label", row, label, quicksand, 16, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0,1), V(1,1), V(0,1), V(0,-4), V(-80,24));

            // Value
            valueLabel = Txt("Value", row, $"{Mathf.RoundToInt(defaultVal*100)}%", quicksand, 15, LightGold, TextAlignmentOptions.Right);
            Rect(valueLabel.rectTransform, V(1,1), V(1,1), V(1,1), V(0,-4), V(68,24));

            // Slider
            var sliderRoot = Img("Slider", row, Color.clear, true);
            Rect(sliderRoot, V(0,0), V(1,0), V(.5f,0), V(0,4), V(-4,20));
            var slider = sliderRoot.gameObject.AddComponent<UnityEngine.UI.Slider>();
            slider.minValue = 0; slider.maxValue = 1; slider.value = defaultVal;

            // Track
            var track = Img("Background", sliderRoot, MutedBlue);
            Rect(track, V(0,.5f), V(1,.5f), V(.5f,.5f), Vector2.zero, V(0,6));

            // Fill area
            var fillArea = new GameObject("FillArea", typeof(RectTransform)).GetComponent<RectTransform>();
            fillArea.SetParent(sliderRoot, false);
            fillArea.anchorMin = Vector2.zero; fillArea.anchorMax = Vector2.one;
            fillArea.offsetMin = V(10,0); fillArea.offsetMax = V(-10,0);
            var fill = Img("Fill", fillArea, Gold);
            Stretch(fill, 0);

            // Handle
            var handleArea = new GameObject("HandleSlideArea", typeof(RectTransform)).GetComponent<RectTransform>();
            handleArea.SetParent(sliderRoot, false);
            Stretch(handleArea, 0);
            var handle = Img("Handle", handleArea, LightGold, true);
            Rect(handle, V(.5f,.5f), V(.5f,.5f), V(.5f,.5f), Vector2.zero, V(18,18));
            AddShadow(handle, new Color(0,0,0,.25f), V(2,-2));

            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<UnityEngine.UI.Image>();
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            sliderRoot.gameObject.AddComponent<UIAnimationController>();
            return slider;
        }

        // ========== TOGGLE (iOS-style) ==========
        static UnityEngine.UI.Toggle MakeToggle(string name, RectTransform parent, string label, Vector2 pos)
        {
            var row = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(.5f,.5f), V(.5f,.5f), V(.5f,.5f), pos, V(380,50));

            // Label
            var lbl = Txt("Label", row, label, quicksand, 16, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0,.5f), V(1,.5f), V(0,.5f), Vector2.zero, V(-100,26));

            // Toggle pill background
            var pill = Img("ToggleBg", row, MutedBlue, true);
            Rect(pill, V(1,.5f), V(1,.5f), V(1,.5f), V(-8,0), V(68,32));
            var toggle = pill.gameObject.AddComponent<UnityEngine.UI.Toggle>();
            toggle.targetGraphic = pill.GetComponent<UnityEngine.UI.Image>();
            toggle.isOn = false;

            // Knob
            var knob = Img("Knob", pill, OffWhite, true);
            Rect(knob, V(0,.5f), V(0,.5f), V(.5f,.5f), V(16,0), V(22,22));

            // We need a graphic for the toggle's graphic field — use a hidden checkmark
            var check = Img("Checkmark", pill, Color.clear);
            Rect(check, V(0,0), V(1,1), V(.5f,.5f), Vector2.zero, Vector2.zero);
            toggle.graphic = check.GetComponent<UnityEngine.UI.Image>();

            // Add UIToggleSwitch for animation
            var sw = pill.gameObject.AddComponent<UIToggleSwitch>();
            var so = new SerializedObject(sw);
            so.FindProperty("knob").objectReferenceValue = knob;
            so.FindProperty("background").objectReferenceValue = pill.GetComponent<UnityEngine.UI.Image>();
            so.ApplyModifiedPropertiesWithoutUndo();

            pill.gameObject.AddComponent<UIAnimationController>();
            return toggle;
        }

        // ========== DROPDOWN ==========
        static TMP_Dropdown MakeDropdown(string name, RectTransform parent, string label, Vector2 pos)
        {
            var row = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Rect(row, V(.5f,.5f), V(.5f,.5f), V(.5f,.5f), pos, V(380,96));

            // Label
            var lbl = Txt("Label", row, label, quicksand, 16, OffWhite, TextAlignmentOptions.Left);
            lbl.fontStyle = FontStyles.Bold;
            Rect(lbl.rectTransform, V(0,1), V(1,1), V(0,1), V(0,-2), V(-80,24));

            // Dropdown background
            var ddBg = Img("Dropdown", row, MutedBlue, true);
            Rect(ddBg, V(0,0), V(1,0), V(.5f,0), V(0,4), V(-4,40));
            var dd = ddBg.gameObject.AddComponent<TMP_Dropdown>();

            // Caption
            var caption = Txt("Label", ddBg, "1920 × 1080", quicksand, 15, OffWhite, TextAlignmentOptions.Left);
            Rect(caption.rectTransform, V(0,0), V(1,1), V(.5f,.5f), V(16,0), V(-60,0));

            // Arrow
            var arrow = Txt("Arrow", ddBg, "▼", lilita, 14, LightGold, TextAlignmentOptions.Center);
            Rect(arrow.rectTransform, V(1,.5f), V(1,.5f), V(.5f,.5f), V(-18,0), V(24,24));

            // Template
            var template = Img("Template", ddBg, DkBlue, true);
            Rect(template, V(0,0), V(1,0), V(.5f,1), V(0,-8), V(0,172));
            var scroll = template.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();

            var viewport = Img("Viewport", template, DkBlue, true);
            Stretch(viewport, 2);
            viewport.gameObject.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic = true;

            var content = new GameObject("Content", typeof(RectTransform),
                typeof(UnityEngine.UI.VerticalLayoutGroup),
                typeof(UnityEngine.UI.ContentSizeFitter)).GetComponent<RectTransform>();
            content.SetParent(viewport, false);
            Rect(content, V(0,1), V(1,1), V(.5f,1), Vector2.zero, V(0,42));
            var layout = content.GetComponent<UnityEngine.UI.VerticalLayoutGroup>();
            layout.childControlWidth = true; layout.childControlHeight = true;
            layout.childForceExpandWidth = true; layout.childForceExpandHeight = false;
            layout.spacing = 2;
            content.GetComponent<UnityEngine.UI.ContentSizeFitter>().verticalFit =
                UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;

            var item = Img("Item", content, new Color(DkBlue.r, DkBlue.g, DkBlue.b, .98f), true);
            item.gameObject.AddComponent<UnityEngine.UI.LayoutElement>().preferredHeight = 40;
            var itemToggle = item.gameObject.AddComponent<UnityEngine.UI.Toggle>();
            itemToggle.targetGraphic = item.GetComponent<UnityEngine.UI.Image>();
            var itemCheck = Img("Item Checkmark", item, Gold);
            Rect(itemCheck, V(0,.5f), V(0,.5f), V(.5f,.5f), V(14,0), V(8,8));
            itemToggle.graphic = itemCheck.GetComponent<UnityEngine.UI.Image>();
            var itemLabel = Txt("Item Label", item, "Option", quicksand, 15, OffWhite, TextAlignmentOptions.Left);
            Rect(itemLabel.rectTransform, V(0,0), V(1,1), V(.5f,.5f), V(30,0), V(-40,0));

            scroll.viewport = viewport; scroll.content = content;
            scroll.horizontal = false; scroll.vertical = true;
            dd.template = template; dd.captionText = caption;
            dd.itemText = itemLabel;
            dd.targetGraphic = ddBg.GetComponent<UnityEngine.UI.Image>();
            ddBg.gameObject.AddComponent<UIAnimationController>();
            template.gameObject.SetActive(false);
            return dd;
        }

        // ========== HELPERS ==========
        static RectTransform Img(string name, RectTransform parent, Color col, bool raycast = false)
        {
            var rt = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image))
                .GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            var img = rt.GetComponent<UnityEngine.UI.Image>();
            img.color = col;
            img.raycastTarget = raycast;
            return rt;
        }

        static RectTransform Img(string name, RectTransform parent, Color col, bool stretch, bool dummy)
        {
            var rt = Img(name, parent, col, false);
            if (stretch) Stretch(rt, 0);
            return rt;
        }

        static TMP_Text Txt(string name, RectTransform parent, string text, TMP_FontAsset font,
            float size, Color col, TextAlignmentOptions align)
        {
            var rt = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI))
                .GetComponent<RectTransform>();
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
            rt.pivot = V(.5f,.5f);
            rt.offsetMin = Vector2.one * inset; rt.offsetMax = Vector2.one * -inset;
        }

        static void AddShadow(RectTransform target, Color col, Vector2 dist)
        {
            var s = target.gameObject.AddComponent<UnityEngine.UI.Shadow>();
            s.effectColor = col; s.effectDistance = dist;
        }

        static void AddShadow(GameObject target, Color col, Vector2 dist)
        {
            var s = target.AddComponent<UnityEngine.UI.Shadow>();
            s.effectColor = col; s.effectDistance = dist;
        }

        static void Ref(Object target, string prop, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(prop).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WireButtonOnClick(UnityEngine.UI.Button button, Object target, string methodName)
        {
            var so = new SerializedObject(button);
            var onClick = so.FindProperty("m_OnClick");
            var calls = onClick.FindPropertyRelative("m_PersistentCalls.m_Calls");
            calls.arraySize = 1;
            var call = calls.GetArrayElementAtIndex(0);
            call.FindPropertyRelative("m_Target").objectReferenceValue = target;
            call.FindPropertyRelative("m_MethodName").stringValue = methodName;
            call.FindPropertyRelative("m_Mode").intValue = 1; // Void
            call.FindPropertyRelative("m_CallState").intValue = 2; // RuntimeOnly
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void CleanBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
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
            // Attempt to create from TTF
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
