using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using ARMedicalAnatomy.Data;
using ARMedicalAnatomy.Viewer3D;
using ARMedicalAnatomy.Audio;

namespace ARMedicalAnatomy.UI
{
    public enum AppScreen
    {
        Home,
        Dashboard,
        OrganSelection,
        Viewer3D,
        OrganInfo,
        Quiz
    }

    public class AppManager : MonoBehaviour
    {
        public static AppManager Instance { get; private set; }

        [Header("Scene Names")]
        public string arSceneName = "ARAnatomyScene";

        private Camera _stageCamera;
        private Anatomy3DViewerController _viewer3D;
        private QuizController _quizController;
        private Canvas _mainCanvas;

        private readonly Dictionary<AppScreen, RectTransform> _screens = new Dictionary<AppScreen, RectTransform>();
        private AppScreen _activeScreen = AppScreen.Home;
        private OrganType _selectedOrgan = OrganType.Heart;
        private BodySystem? _systemFilter;

        // Dynamic UI references
        private TextMeshProUGUI _homeStatsText;
        private TextMeshProUGUI _dashboardSelectedLabel;
        private TextMeshProUGUI _viewerOrganTitle;
        private TextMeshProUGUI _viewerOrganSub;
        private Button _viewerAutoSpinBtn;
        private Button _viewerShellBtn;
        private Button _viewerVoiceBtn;

        private TextMeshProUGUI _infoTitleText;
        private TextMeshProUGUI _infoLatinText;
        private TextMeshProUGUI _infoSystemText;
        private TextMeshProUGUI _infoFunctionText;
        private TextMeshProUGUI _infoStructureText;
        private TextMeshProUGUI _infoDescText;
        private TextMeshProUGUI _infoFactsText;
        private Button _infoVoiceToggleBtn;
        private TextMeshProUGUI _infoCaptionText;

        private RectTransform _organListContent;
        private RectTransform _organCardsContainer;
        private string _searchQuery = string.Empty;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            EnsureVoiceManager();
            Setup3DStage();
            BuildResponsiveCanvas();
            NavigateTo(AppScreen.Home);
        }

        private void OnEnable()
        {
            if (VoiceNarrationManager.Instance != null)
            {
                VoiceNarrationManager.Instance.OnNarrationStateChanged += HandleNarrationStateChanged;
            }
        }

        private void OnDisable()
        {
            if (VoiceNarrationManager.Instance != null)
            {
                VoiceNarrationManager.Instance.OnNarrationStateChanged -= HandleNarrationStateChanged;
            }
        }

        private void EnsureVoiceManager()
        {
            if (VoiceNarrationManager.Instance == null)
            {
                GameObject voiceGo = new GameObject("VoiceNarrationManager");
                voiceGo.AddComponent<VoiceNarrationManager>();
            }
        }

        private void Setup3DStage()
        {
            _stageCamera = Camera.main;
            if (_stageCamera == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                _stageCamera = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }

            _stageCamera.clearFlags = CameraClearFlags.SolidColor;
            _stageCamera.backgroundColor = ThemePalette.BackgroundDeep;
            _stageCamera.fieldOfView = 42f;
            _stageCamera.nearClipPlane = 0.05f;

            // Add clean medical 3-point lighting if no directional light exists
            if (FindObjectOfType<Light>() == null)
            {
                GameObject keyLightGo = new GameObject("KeyLight");
                Light keyLight = keyLightGo.AddComponent<Light>();
                keyLight.type = LightType.Directional;
                keyLight.intensity = 1.25f;
                keyLight.color = new Color(1f, 0.98f, 0.96f);
                keyLightGo.transform.rotation = Quaternion.Euler(35f, -35f, 0f);

                GameObject rimLightGo = new GameObject("CyanRimLight");
                Light rimLight = rimLightGo.AddComponent<Light>();
                rimLight.type = LightType.Directional;
                rimLight.intensity = 0.55f;
                rimLight.color = new Color(0.25f, 0.85f, 1f);
                rimLightGo.transform.rotation = Quaternion.Euler(-20f, 145f, 0f);
            }

            GameObject viewerGo = new GameObject("Anatomy3DStage");
            _viewer3D = viewerGo.AddComponent<Anatomy3DViewerController>();
            _viewer3D.viewerCamera = _stageCamera;
            _viewer3D.OnEmbeddedOrganSelected += HandleEmbeddedOrganTapped;
        }

        private void BuildResponsiveCanvas()
        {
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject esGo = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
            }

            GameObject canvasGo = new GameObject("MainUICanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _mainCanvas = canvasGo.GetComponent<Canvas>();
            _mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _mainCanvas.sortingOrder = 10;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            BuildHomeScreen();
            BuildDashboardScreen();
            BuildOrganSelectionScreen();
            BuildViewer3DScreen();
            BuildOrganInfoScreen();
            BuildQuizScreen();
        }

        private RectTransform CreateScreenContainer(AppScreen screen, Color bgColor)
        {
            RectTransform rect = UIBuilderHelpers.CreatePanel(_mainCanvas.transform, $"{screen}Screen", bgColor, false);
            UIBuilderHelpers.StretchFull(rect);
            rect.gameObject.AddComponent<CanvasGroup>();
            rect.gameObject.SetActive(false);
            _screens[screen] = rect;
            return rect;
        }

        private void BuildHomeScreen()
        {
            RectTransform root = CreateScreenContainer(AppScreen.Home, ThemePalette.BackgroundDeep);

            ScrollRect scroll = UIBuilderHelpers.CreateVerticalScrollView(root, "HomeScroll", out RectTransform content);
            UIBuilderHelpers.StretchFull(scroll.GetComponent<RectTransform>());

            // Hero Card
            RectTransform hero = UIBuilderHelpers.CreatePanel(content, "HeroCard", ThemePalette.CardSurface);
            VerticalLayoutGroup hVlg = hero.gameObject.AddComponent<VerticalLayoutGroup>();
            hVlg.padding = new RectOffset(28, 28, 32, 32);
            hVlg.spacing = 14f;
            hVlg.childControlWidth = true;
            hVlg.childControlHeight = true;

            UIBuilderHelpers.CreateText(hero, "Badge", "AR MEDICAL ANATOMY SYSTEM  •  UNITY + AR FOUNDATION", 19f, ThemePalette.CyanPrimary, FontStyles.Bold);
            UIBuilderHelpers.CreateText(hero, "AppTitle", "Visualize Human Anatomy in 3D & Augmented Reality", 42f, ThemePalette.TextPrimary, FontStyles.Bold);
            UIBuilderHelpers.CreateText(hero, "Subtitle", "Explore the complete human body and 7 interactive organs with real-world AR placement, voice explanations, and medical quizzes.", 24f, ThemePalette.TextSecondary);

            _homeStatsText = UIBuilderHelpers.CreateText(hero, "Stats", "8 3D Models  •  Voice Guides  •  14 Quiz Questions", 21f, ThemePalette.TealSecondary, FontStyles.Bold);

            // Primary Action Buttons
            UIBuilderHelpers.CreateButton(content, "DashboardCTA", "Open Human Anatomy Dashboard", ThemePalette.CyanPrimary, ThemePalette.BackgroundDeep, 26f, 78f, () => NavigateTo(AppScreen.Dashboard));
            UIBuilderHelpers.CreateButton(content, "LaunchARCTA", "Launch AR Camera Visualization", ThemePalette.TealSecondary, ThemePalette.BackgroundDeep, 26f, 78f, () => LaunchARVisualization(_selectedOrgan));

            // Quick Feature Grid (2 columns x 2 rows)
            BuildHomeQuickGrid(content);

            // Featured Organ Strip
            RectTransform featuredCard = UIBuilderHelpers.CreatePanel(content, "FeaturedCard", ThemePalette.CardSurface);
            VerticalLayoutGroup fVlg = featuredCard.gameObject.AddComponent<VerticalLayoutGroup>();
            fVlg.padding = new RectOffset(24, 24, 22, 22);
            fVlg.spacing = 14f;
            fVlg.childControlWidth = true;
            fVlg.childControlHeight = true;

            UIBuilderHelpers.CreateText(featuredCard, "QuickTitle", "Quick Jump to Anatomical Modules", 24f, ThemePalette.TextPrimary, FontStyles.Bold);

            OrganType[] quickTypes = { OrganType.Heart, OrganType.Brain, OrganType.Lungs, OrganType.Liver, OrganType.Kidneys, OrganType.Stomach, OrganType.Skeleton };
            for (int i = 0; i < quickTypes.Length; i += 2)
            {
                GameObject row = new GameObject($"QuickRow_{i}", typeof(RectTransform), typeof(HorizontalLayoutGroup));
                row.transform.SetParent(featuredCard, false);
                HorizontalLayoutGroup rHlg = row.GetComponent<HorizontalLayoutGroup>();
                rHlg.spacing = 12f;
                rHlg.childControlWidth = true;
                rHlg.childControlHeight = true;
                rHlg.childForceExpandWidth = true;

                CreateQuickOrganButton(row.transform, quickTypes[i]);
                if (i + 1 < quickTypes.Length)
                {
                    CreateQuickOrganButton(row.transform, quickTypes[i + 1]);
                }
                else
                {
                    CreateQuickOrganButton(row.transform, OrganType.FullBody);
                }
            }
        }

        private void BuildHomeQuickGrid(RectTransform content)
        {
            GameObject gridRow = new GameObject("HomeFeatureRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            gridRow.transform.SetParent(content, false);
            HorizontalLayoutGroup hlg = gridRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;

            BuildFeatureTile(gridRow.transform, "Organ Library", "Browse all 7 organs + skeleton", ThemePalette.CardElevated, () => NavigateTo(AppScreen.OrganSelection));
            BuildFeatureTile(gridRow.transform, "Interactive Quiz", "Test medical knowledge", ThemePalette.PurpleAccent, () =>
            {
                NavigateTo(AppScreen.Quiz);
                _quizController.StartQuiz(null);
            });
        }

        private void BuildFeatureTile(Transform parent, string title, string desc, Color bg, UnityEngine.Events.UnityAction onClick)
        {
            RectTransform tile = UIBuilderHelpers.CreatePanel(parent, $"{title}Tile", bg);
            LayoutElement le = tile.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 148f;

            Button btn = tile.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            VerticalLayoutGroup vlg = tile.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 20, 20);
            vlg.spacing = 8f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;

            UIBuilderHelpers.CreateText(tile, "Title", title, 26f, ThemePalette.TextPrimary, FontStyles.Bold);
            UIBuilderHelpers.CreateText(tile, "Desc", desc, 20f, ThemePalette.TextSecondary);
        }

        private void CreateQuickOrganButton(Transform parent, OrganType organType)
        {
            OrganRuntimeInfo info = AnatomyCatalog.GetOrgan(organType);
            UIBuilderHelpers.CreateButton(parent, $"Quick_{organType}", info.organName, ThemePalette.CardElevated, ThemePalette.TextPrimary, 21f, 58f, () =>
            {
                _selectedOrgan = organType;
                NavigateTo(AppScreen.Viewer3D);
            });
        }

        private void BuildDashboardScreen()
        {
            // Transparent overlay so the 3D Full Human Body renders live behind the HUD
            RectTransform root = CreateScreenContainer(AppScreen.Dashboard, new Color(0f, 0f, 0f, 0f));

            // Top Header
            RectTransform topBar = UIBuilderHelpers.CreatePanel(root, "DashTopBar", ThemePalette.TopBarBg, false);
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.sizeDelta = new Vector2(0f, 120f);

            HorizontalLayoutGroup hlg = topBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(20, 20, 20, 20);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            Button homeBtn = UIBuilderHelpers.CreateButton(topBar, "HomeBtn", "< Home", ThemePalette.CardElevated, ThemePalette.TextPrimary, 22f, 58f, () => NavigateTo(AppScreen.Home));
            homeBtn.GetComponent<LayoutElement>().preferredWidth = 135f;

            TextMeshProUGUI title = UIBuilderHelpers.CreateText(topBar, "DashTitle", "Human Anatomy Dashboard", 29f, ThemePalette.TextPrimary, FontStyles.Bold);
            title.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button organsBtn = UIBuilderHelpers.CreateButton(topBar, "OrgansBtn", "All Organs", ThemePalette.CyanPrimary, ThemePalette.BackgroundDeep, 21f, 58f, () => NavigateTo(AppScreen.OrganSelection));
            organsBtn.GetComponent<LayoutElement>().preferredWidth = 165f;

            // Floating Tip Pill
            RectTransform tipPill = UIBuilderHelpers.CreatePanel(root, "DashTip", ThemePalette.OverlayGlass);
            tipPill.anchorMin = new Vector2(0.05f, 1f);
            tipPill.anchorMax = new Vector2(0.95f, 1f);
            tipPill.pivot = new Vector2(0.5f, 1f);
            tipPill.anchoredPosition = new Vector2(0f, -138f);
            tipPill.sizeDelta = new Vector2(0f, 64f);

            _dashboardSelectedLabel = UIBuilderHelpers.CreateText(tipPill, "TipText", "Drag to rotate 3D Human Body • Tap any internal organ to inspect", 21f, ThemePalette.CyanPrimary, FontStyles.Bold, TextAlignmentOptions.Center);
            UIBuilderHelpers.StretchFull(_dashboardSelectedLabel.rectTransform, 12f);

            // Bottom Control Dock
            RectTransform dock = UIBuilderHelpers.CreatePanel(root, "DashBottomDock", ThemePalette.OverlayGlass);
            dock.anchorMin = new Vector2(0.03f, 0.02f);
            dock.anchorMax = new Vector2(0.97f, 0.02f);
            dock.pivot = new Vector2(0.5f, 0f);
            dock.sizeDelta = new Vector2(0f, 220f);

            VerticalLayoutGroup dVlg = dock.gameObject.AddComponent<VerticalLayoutGroup>();
            dVlg.padding = new RectOffset(18, 18, 16, 16);
            dVlg.spacing = 12f;
            dVlg.childControlWidth = true;
            dVlg.childControlHeight = true;

            GameObject row1 = new GameObject("DashRow1", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row1.transform.SetParent(dock, false);
            HorizontalLayoutGroup r1 = row1.GetComponent<HorizontalLayoutGroup>();
            r1.spacing = 10f;
            r1.childControlWidth = true;
            r1.childControlHeight = true;
            r1.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(row1.transform, "ToggleShellBtn", "X-Ray Shell", ThemePalette.CardElevated, ThemePalette.TextPrimary, 21f, 56f, () => _viewer3D.ToggleBodyShell());
            UIBuilderHelpers.CreateButton(row1.transform, "InspectBtn", "Inspect Selected", ThemePalette.CyanPrimary, ThemePalette.BackgroundDeep, 21f, 56f, () => NavigateTo(AppScreen.Viewer3D));
            UIBuilderHelpers.CreateButton(row1.transform, "InfoBtn", "Organ Info", ThemePalette.CardElevated, ThemePalette.TextPrimary, 21f, 56f, () => NavigateTo(AppScreen.OrganInfo));

            GameObject row2 = new GameObject("DashRow2", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row2.transform.SetParent(dock, false);
            HorizontalLayoutGroup r2 = row2.GetComponent<HorizontalLayoutGroup>();
            r2.spacing = 10f;
            r2.childControlWidth = true;
            r2.childControlHeight = true;
            r2.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(row2.transform, "ARBtn", "View in AR", ThemePalette.TealSecondary, ThemePalette.BackgroundDeep, 22f, 60f, () => LaunchARVisualization(_selectedOrgan));
            UIBuilderHelpers.CreateButton(row2.transform, "VoiceBtn", "Voice Guide", ThemePalette.PurpleAccent, ThemePalette.TextPrimary, 22f, 60f, () => SpeakOrgan(_selectedOrgan));
            UIBuilderHelpers.CreateButton(row2.transform, "QuizBtn", "Quiz", ThemePalette.AmberHighlight, ThemePalette.BackgroundDeep, 22f, 60f, () =>
            {
                NavigateTo(AppScreen.Quiz);
                _quizController.StartQuiz(_selectedOrgan);
            });
        }

        private void BuildOrganSelectionScreen()
        {
            RectTransform root = CreateScreenContainer(AppScreen.OrganSelection, ThemePalette.BackgroundDeep);

            RectTransform topBar = UIBuilderHelpers.CreatePanel(root, "SelTopBar", ThemePalette.TopBarBg, false);
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.sizeDelta = new Vector2(0f, 110f);

            HorizontalLayoutGroup hlg = topBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(20, 20, 18, 18);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            Button backBtn = UIBuilderHelpers.CreateButton(topBar, "BackBtn", "< Home", ThemePalette.CardElevated, ThemePalette.TextPrimary, 22f, 56f, () => NavigateTo(AppScreen.Home));
            backBtn.GetComponent<LayoutElement>().preferredWidth = 135f;

            TextMeshProUGUI title = UIBuilderHelpers.CreateText(topBar, "SelTitle", "Select Organ Module", 30f, ThemePalette.TextPrimary, FontStyles.Bold);
            title.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button dashBtn = UIBuilderHelpers.CreateButton(topBar, "BodyBtn", "Full Body", ThemePalette.TealSecondary, ThemePalette.BackgroundDeep, 21f, 56f, () => NavigateTo(AppScreen.Dashboard));
            dashBtn.GetComponent<LayoutElement>().preferredWidth = 150f;

            ScrollRect scroll = UIBuilderHelpers.CreateVerticalScrollView(root, "OrganScroll", out _organListContent);
            RectTransform scrollRect = scroll.GetComponent<RectTransform>();
            scrollRect.anchorMin = Vector2.zero;
            scrollRect.anchorMax = Vector2.one;
            scrollRect.offsetMin = Vector2.zero;
            scrollRect.offsetMax = new Vector2(0f, -110f);

            BuildOrganSearchAndFilters();
            PopulateOrganSelectionCards();
        }

        private void BuildOrganSearchAndFilters()
        {
            // Search Input Bar (kept persistent so typing never loses focus)
            RectTransform searchBox = UIBuilderHelpers.CreatePanel(_organListContent, "SearchBox", ThemePalette.SurfaceDark);
            LayoutElement sLe = searchBox.gameObject.AddComponent<LayoutElement>();
            sLe.preferredHeight = 62f;

            TMP_InputField searchField = searchBox.gameObject.AddComponent<TMP_InputField>();
            TextMeshProUGUI textComp = UIBuilderHelpers.CreateText(searchBox, "Text", "", 22f, ThemePalette.TextPrimary);
            UIBuilderHelpers.StretchFull(textComp.rectTransform, 16f);
            TextMeshProUGUI placeholder = UIBuilderHelpers.CreateText(searchBox, "Placeholder", "Search organs or body systems (e.g. Heart, Nervous)...", 21f, ThemePalette.TextMuted);
            UIBuilderHelpers.StretchFull(placeholder.rectTransform, 16f);

            searchField.textComponent = textComp;
            searchField.placeholder = placeholder;
            searchField.onValueChanged.AddListener(val =>
            {
                _searchQuery = val ?? string.Empty;
                PopulateOrganSelectionCards();
            });

            // System Filter Strip
            RectTransform filterStrip = UIBuilderHelpers.CreatePanel(_organListContent, "SystemFilters", ThemePalette.CardSurface);
            HorizontalLayoutGroup fhlg = filterStrip.gameObject.AddComponent<HorizontalLayoutGroup>();
            fhlg.padding = new RectOffset(14, 14, 12, 12);
            fhlg.spacing = 8f;
            fhlg.childControlWidth = true;
            fhlg.childControlHeight = true;
            fhlg.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(filterStrip, "AllSys", "All", ThemePalette.CardElevated, ThemePalette.TextPrimary, 19f, 46f, () => { _systemFilter = null; PopulateOrganSelectionCards(); });
            UIBuilderHelpers.CreateButton(filterStrip, "CardioSys", "Cardio", ThemePalette.CardElevated, ThemePalette.TextPrimary, 19f, 46f, () => { _systemFilter = BodySystem.Cardiovascular; PopulateOrganSelectionCards(); });
            UIBuilderHelpers.CreateButton(filterStrip, "NeuroSys", "Nervous", ThemePalette.CardElevated, ThemePalette.TextPrimary, 19f, 46f, () => { _systemFilter = BodySystem.Nervous; PopulateOrganSelectionCards(); });
            UIBuilderHelpers.CreateButton(filterStrip, "DigestSys", "Digestive", ThemePalette.CardElevated, ThemePalette.TextPrimary, 19f, 46f, () => { _systemFilter = BodySystem.Digestive; PopulateOrganSelectionCards(); });
            UIBuilderHelpers.CreateButton(filterStrip, "SkelSys", "Skeletal", ThemePalette.CardElevated, ThemePalette.TextPrimary, 19f, 46f, () => { _systemFilter = BodySystem.Skeletal; PopulateOrganSelectionCards(); });

            GameObject cardsHolder = new GameObject("OrganCardsContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            cardsHolder.transform.SetParent(_organListContent, false);
            _organCardsContainer = cardsHolder.GetComponent<RectTransform>();
            VerticalLayoutGroup cv = cardsHolder.GetComponent<VerticalLayoutGroup>();
            cv.spacing = 16f;
            cv.childControlWidth = true;
            cv.childControlHeight = true;
            cv.childForceExpandWidth = true;
            cv.childForceExpandHeight = false;
        }

        private void PopulateOrganSelectionCards()
        {
            for (int i = _organCardsContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(_organCardsContainer.GetChild(i).gameObject);
            }

            IReadOnlyList<OrganRuntimeInfo> organs = AnatomyCatalog.GetAllOrgans();
            foreach (OrganRuntimeInfo organ in organs)
            {
                if (_systemFilter.HasValue && organ.bodySystem != _systemFilter.Value)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(_searchQuery))
                {
                    string q = _searchQuery.Trim();
                    bool matches = organ.organName.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0
                        || organ.latinName.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0
                        || organ.bodySystem.ToString().IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (!matches)
                    {
                        continue;
                    }
                }

                OrganType localType = organ.organType;
                RectTransform card = UIBuilderHelpers.CreatePanel(_organCardsContainer, $"OrganCard_{organ.organType}", ThemePalette.CardSurface);
                VerticalLayoutGroup vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
                vlg.padding = new RectOffset(22, 22, 20, 20);
                vlg.spacing = 10f;
                vlg.childControlWidth = true;
                vlg.childControlHeight = true;

                // Top header with organ accent bar
                GameObject topRow = new GameObject("TopRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
                topRow.transform.SetParent(card, false);
                HorizontalLayoutGroup th = topRow.GetComponent<HorizontalLayoutGroup>();
                th.spacing = 14f;
                th.childAlignment = TextAnchor.MiddleLeft;
                th.childControlWidth = true;
                th.childControlHeight = true;
                th.childForceExpandWidth = false;

                RectTransform colorDot = UIBuilderHelpers.CreatePanel(topRow.transform, "AccentDot", organ.primaryColor);
                LayoutElement dotLe = colorDot.gameObject.AddComponent<LayoutElement>();
                dotLe.preferredWidth = 22f;
                dotLe.preferredHeight = 52f;

                GameObject titleGroup = new GameObject("TitleGroup", typeof(RectTransform), typeof(VerticalLayoutGroup));
                titleGroup.transform.SetParent(topRow.transform, false);
                titleGroup.AddComponent<LayoutElement>().flexibleWidth = 1f;
                VerticalLayoutGroup tgVlg = titleGroup.GetComponent<VerticalLayoutGroup>();
                tgVlg.spacing = 4f;
                tgVlg.childControlWidth = true;
                tgVlg.childControlHeight = true;

                UIBuilderHelpers.CreateText(titleGroup.transform, "OrganName", $"{organ.organName}  ({organ.latinName})", 27f, ThemePalette.TextPrimary, FontStyles.Bold);
                UIBuilderHelpers.CreateText(titleGroup.transform, "SystemTag", $"{organ.bodySystem} System  •  {organ.shortTagline}", 20f, ThemePalette.CyanPrimary);

                // Action Row
                GameObject btnRow = new GameObject("CardActions", typeof(RectTransform), typeof(HorizontalLayoutGroup));
                btnRow.transform.SetParent(card, false);
                HorizontalLayoutGroup bh = btnRow.GetComponent<HorizontalLayoutGroup>();
                bh.spacing = 10f;
                bh.childControlWidth = true;
                bh.childControlHeight = true;
                bh.childForceExpandWidth = true;

                UIBuilderHelpers.CreateButton(btnRow.transform, "View3DBtn", "3D Viewer", ThemePalette.CyanPrimary, ThemePalette.BackgroundDeep, 21f, 54f, () =>
                {
                    _selectedOrgan = localType;
                    NavigateTo(AppScreen.Viewer3D);
                });
                UIBuilderHelpers.CreateButton(btnRow.transform, "ViewARBtn", "Place in AR", ThemePalette.TealSecondary, ThemePalette.BackgroundDeep, 21f, 54f, () => LaunchARVisualization(localType));
                UIBuilderHelpers.CreateButton(btnRow.transform, "InfoBtn", "Details & Voice", ThemePalette.CardElevated, ThemePalette.TextPrimary, 21f, 54f, () =>
                {
                    _selectedOrgan = localType;
                    NavigateTo(AppScreen.OrganInfo);
                });
            }
        }

        private void BuildViewer3DScreen()
        {
            RectTransform root = CreateScreenContainer(AppScreen.Viewer3D, new Color(0f, 0f, 0f, 0f));

            // Top bar
            RectTransform topBar = UIBuilderHelpers.CreatePanel(root, "ViewerTopBar", ThemePalette.TopBarBg, false);
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.sizeDelta = new Vector2(0f, 126f);

            HorizontalLayoutGroup hlg = topBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(20, 20, 18, 18);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            Button backBtn = UIBuilderHelpers.CreateButton(topBar, "BackBtn", "< Organs", ThemePalette.CardElevated, ThemePalette.TextPrimary, 22f, 58f, () => NavigateTo(AppScreen.OrganSelection));
            backBtn.GetComponent<LayoutElement>().preferredWidth = 145f;

            GameObject titleGroup = new GameObject("TitleStack", typeof(RectTransform), typeof(VerticalLayoutGroup));
            titleGroup.transform.SetParent(topBar, false);
            titleGroup.AddComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup tv = titleGroup.GetComponent<VerticalLayoutGroup>();
            tv.childControlWidth = true;
            tv.childControlHeight = true;

            _viewerOrganTitle = UIBuilderHelpers.CreateText(titleGroup.transform, "Title", "Heart", 30f, ThemePalette.TextPrimary, FontStyles.Bold);
            _viewerOrganSub = UIBuilderHelpers.CreateText(titleGroup.transform, "Sub", "Drag to rotate • Pinch/Scroll to zoom • 2-finger/Right-drag to move", 18f, ThemePalette.CyanPrimary);

            Button infoBtn = UIBuilderHelpers.CreateButton(topBar, "InfoBtn", "Info", ThemePalette.CardElevated, ThemePalette.TextPrimary, 21f, 58f, () => NavigateTo(AppScreen.OrganInfo));
            infoBtn.GetComponent<LayoutElement>().preferredWidth = 110f;

            // Bottom Control Dock (Rotation, Zoom, Movement + AR & Voice)
            RectTransform dock = UIBuilderHelpers.CreatePanel(root, "ViewerControlsDock", ThemePalette.OverlayGlass);
            dock.anchorMin = new Vector2(0.03f, 0.02f);
            dock.anchorMax = new Vector2(0.97f, 0.02f);
            dock.pivot = new Vector2(0.5f, 0f);
            dock.sizeDelta = new Vector2(0f, 250f);

            VerticalLayoutGroup dv = dock.gameObject.AddComponent<VerticalLayoutGroup>();
            dv.padding = new RectOffset(16, 16, 14, 14);
            dv.spacing = 10f;
            dv.childControlWidth = true;
            dv.childControlHeight = true;

            // Row 1: Zoom & Move Controls
            GameObject r1 = new GameObject("ControlRow1", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            r1.transform.SetParent(dock, false);
            HorizontalLayoutGroup h1 = r1.GetComponent<HorizontalLayoutGroup>();
            h1.spacing = 8f;
            h1.childControlWidth = true;
            h1.childControlHeight = true;
            h1.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(r1.transform, "ZoomInBtn", "Zoom +", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => _viewer3D.ZoomStep(-0.30f));
            UIBuilderHelpers.CreateButton(r1.transform, "ZoomOutBtn", "Zoom -", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => _viewer3D.ZoomStep(0.30f));
            UIBuilderHelpers.CreateButton(r1.transform, "MoveLBtn", "< Move", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => _viewer3D.MoveModelOffset(new Vector3(-0.12f, 0f, 0f)));
            UIBuilderHelpers.CreateButton(r1.transform, "MoveRBtn", "Move >", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => _viewer3D.MoveModelOffset(new Vector3(0.12f, 0f, 0f)));

            // Row 2: Spin, Shell, Reset
            GameObject r2 = new GameObject("ControlRow2", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            r2.transform.SetParent(dock, false);
            HorizontalLayoutGroup h2 = r2.GetComponent<HorizontalLayoutGroup>();
            h2.spacing = 8f;
            h2.childControlWidth = true;
            h2.childControlHeight = true;
            h2.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(r2.transform, "RotLBtn", "Rot -45", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => _viewer3D.RotateStep(-45f, 0f));
            UIBuilderHelpers.CreateButton(r2.transform, "RotRBtn", "Rot +45", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => _viewer3D.RotateStep(45f, 0f));
            _viewerAutoSpinBtn = UIBuilderHelpers.CreateButton(r2.transform, "AutoSpinBtn", "Spin: ON", ThemePalette.CardElevated, ThemePalette.CyanPrimary, 20f, 52f, () =>
            {
                _viewer3D.ToggleAutoRotate();
                _viewerAutoSpinBtn.GetComponentInChildren<TextMeshProUGUI>().text = _viewer3D.AutoRotate ? "Spin: ON" : "Spin: OFF";
            });
            _viewerShellBtn = UIBuilderHelpers.CreateButton(r2.transform, "ShellBtn", "X-Ray", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => _viewer3D.ToggleBodyShell());
            UIBuilderHelpers.CreateButton(r2.transform, "ResetBtn", "Reset", ThemePalette.CardElevated, ThemePalette.AmberHighlight, 20f, 52f, () => _viewer3D.ResetView());

            // Row 3: AR, Voice, Organ Info
            GameObject r3 = new GameObject("ControlRow3", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            r3.transform.SetParent(dock, false);
            HorizontalLayoutGroup h3 = r3.GetComponent<HorizontalLayoutGroup>();
            h3.spacing = 10f;
            h3.childControlWidth = true;
            h3.childControlHeight = true;
            h3.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(r3.transform, "ARViewBtn", "Place in AR", ThemePalette.TealSecondary, ThemePalette.BackgroundDeep, 22f, 62f, () => LaunchARVisualization(_selectedOrgan));
            _viewerVoiceBtn = UIBuilderHelpers.CreateButton(r3.transform, "VoiceBtn", "Voice Explain", ThemePalette.PurpleAccent, ThemePalette.TextPrimary, 22f, 62f, () => ToggleVoiceForSelected());
            UIBuilderHelpers.CreateButton(r3.transform, "QuizBtn", "Organ Quiz", ThemePalette.CyanPrimary, ThemePalette.BackgroundDeep, 22f, 62f, () =>
            {
                NavigateTo(AppScreen.Quiz);
                _quizController.StartQuiz(_selectedOrgan);
            });
        }

        private void BuildOrganInfoScreen()
        {
            RectTransform root = CreateScreenContainer(AppScreen.OrganInfo, ThemePalette.BackgroundDeep);

            RectTransform topBar = UIBuilderHelpers.CreatePanel(root, "InfoTopBar", ThemePalette.TopBarBg, false);
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.sizeDelta = new Vector2(0f, 110f);

            HorizontalLayoutGroup hlg = topBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(20, 20, 18, 18);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            Button backBtn = UIBuilderHelpers.CreateButton(topBar, "BackBtn", "< 3D View", ThemePalette.CardElevated, ThemePalette.TextPrimary, 22f, 56f, () => NavigateTo(AppScreen.Viewer3D));
            backBtn.GetComponent<LayoutElement>().preferredWidth = 155f;

            TextMeshProUGUI title = UIBuilderHelpers.CreateText(topBar, "InfoHeader", "Organ Information", 30f, ThemePalette.TextPrimary, FontStyles.Bold);
            title.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button arBtn = UIBuilderHelpers.CreateButton(topBar, "ARBtn", "Open AR", ThemePalette.TealSecondary, ThemePalette.BackgroundDeep, 21f, 56f, () => LaunchARVisualization(_selectedOrgan));
            arBtn.GetComponent<LayoutElement>().preferredWidth = 140f;

            ScrollRect scroll = UIBuilderHelpers.CreateVerticalScrollView(root, "InfoScroll", out RectTransform content);
            RectTransform scrollRect = scroll.GetComponent<RectTransform>();
            scrollRect.anchorMin = Vector2.zero;
            scrollRect.anchorMax = Vector2.one;
            scrollRect.offsetMin = Vector2.zero;
            scrollRect.offsetMax = new Vector2(0f, -110f);

            // Hero Header Card
            RectTransform headerCard = UIBuilderHelpers.CreatePanel(content, "InfoHeroCard", ThemePalette.CardSurface);
            VerticalLayoutGroup hv = headerCard.gameObject.AddComponent<VerticalLayoutGroup>();
            hv.padding = new RectOffset(24, 24, 24, 24);
            hv.spacing = 8f;
            hv.childControlWidth = true;
            hv.childControlHeight = true;

            _infoSystemText = UIBuilderHelpers.CreateText(headerCard, "SystemTag", "CARDIOVASCULAR SYSTEM", 20f, ThemePalette.CyanPrimary, FontStyles.Bold);
            _infoTitleText = UIBuilderHelpers.CreateText(headerCard, "OrganTitle", "Heart", 40f, ThemePalette.TextPrimary, FontStyles.Bold);
            _infoLatinText = UIBuilderHelpers.CreateText(headerCard, "LatinName", "Latin: Cor", 22f, ThemePalette.TextSecondary, FontStyles.Italic);

            // Voice Explanation Player Card
            RectTransform voiceCard = UIBuilderHelpers.CreatePanel(content, "VoicePlayerCard", ThemePalette.CardElevated);
            VerticalLayoutGroup vv = voiceCard.gameObject.AddComponent<VerticalLayoutGroup>();
            vv.padding = new RectOffset(22, 22, 20, 20);
            vv.spacing = 12f;
            vv.childControlWidth = true;
            vv.childControlHeight = true;

            UIBuilderHelpers.CreateText(voiceCard, "VoiceTitle", "Voice-Based Explanation", 24f, ThemePalette.TealSecondary, FontStyles.Bold);
            _infoCaptionText = UIBuilderHelpers.CreateText(voiceCard, "Caption", "Tap Play Voice Explanation to listen to the guided medical narration.", 21f, ThemePalette.TextSecondary);

            GameObject voiceBtns = new GameObject("VoiceControls", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            voiceBtns.transform.SetParent(voiceCard, false);
            HorizontalLayoutGroup vh = voiceBtns.GetComponent<HorizontalLayoutGroup>();
            vh.spacing = 10f;
            vh.childControlWidth = true;
            vh.childControlHeight = true;
            vh.childForceExpandWidth = true;

            _infoVoiceToggleBtn = UIBuilderHelpers.CreateButton(voiceBtns.transform, "PlayVoiceBtn", "Play Voice Explanation", ThemePalette.PurpleAccent, ThemePalette.TextPrimary, 22f, 58f, ToggleVoiceForSelected);
            UIBuilderHelpers.CreateButton(voiceBtns.transform, "SlowBtn", "0.85x", ThemePalette.CardSurface, ThemePalette.TextPrimary, 20f, 58f, () => VoiceNarrationManager.Instance.SetSpeechRate(0.85f));
            UIBuilderHelpers.CreateButton(voiceBtns.transform, "NormBtn", "1.0x", ThemePalette.CardSurface, ThemePalette.TextPrimary, 20f, 58f, () => VoiceNarrationManager.Instance.SetSpeechRate(1.0f));
            UIBuilderHelpers.CreateButton(voiceBtns.transform, "FastBtn", "1.25x", ThemePalette.CardSurface, ThemePalette.TextPrimary, 20f, 58f, () => VoiceNarrationManager.Instance.SetSpeechRate(1.25f));

            // Medical Detail Cards
            _infoFunctionText = CreateInfoSectionCard(content, "Physiological Function", ThemePalette.CyanPrimary);
            _infoStructureText = CreateInfoSectionCard(content, "Anatomical Structure", ThemePalette.TealSecondary);
            _infoDescText = CreateInfoSectionCard(content, "Detailed Description", ThemePalette.AmberHighlight);
            _infoFactsText = CreateInfoSectionCard(content, "Key Clinical & Academic Facts", ThemePalette.PurpleAccent);

            // Bottom Actions
            GameObject bottomRow = new GameObject("InfoBottomActions", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bottomRow.transform.SetParent(content, false);
            HorizontalLayoutGroup bh = bottomRow.GetComponent<HorizontalLayoutGroup>();
            bh.spacing = 12f;
            bh.childControlWidth = true;
            bh.childControlHeight = true;
            bh.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(bottomRow.transform, "Open3DBtn", "Inspect 3D Model", ThemePalette.CyanPrimary, ThemePalette.BackgroundDeep, 23f, 66f, () => NavigateTo(AppScreen.Viewer3D));
            UIBuilderHelpers.CreateButton(bottomRow.transform, "TakeQuizBtn", "Take Organ Quiz", ThemePalette.AmberHighlight, ThemePalette.BackgroundDeep, 23f, 66f, () =>
            {
                NavigateTo(AppScreen.Quiz);
                _quizController.StartQuiz(_selectedOrgan);
            });
        }

        private TextMeshProUGUI CreateInfoSectionCard(Transform parent, string heading, Color accent)
        {
            RectTransform card = UIBuilderHelpers.CreatePanel(parent, $"{heading}Card", ThemePalette.CardSurface);
            VerticalLayoutGroup vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 20, 20);
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;

            UIBuilderHelpers.CreateText(card, "Heading", heading, 24f, accent, FontStyles.Bold);
            return UIBuilderHelpers.CreateText(card, "Body", "", 22f, ThemePalette.TextPrimary);
        }

        private void BuildQuizScreen()
        {
            RectTransform root = CreateScreenContainer(AppScreen.Quiz, ThemePalette.BackgroundDeep);
            _quizController = root.gameObject.AddComponent<QuizController>();
            _quizController.BuildUI(root);
            _quizController.OnBackRequested += () => NavigateTo(AppScreen.Home);
        }

        public void NavigateTo(AppScreen target)
        {
            if (VoiceNarrationManager.Instance != null && target != AppScreen.OrganInfo)
            {
                VoiceNarrationManager.Instance.StopSpeaking();
            }

            _activeScreen = target;
            foreach (KeyValuePair<AppScreen, RectTransform> kv in _screens)
            {
                bool show = kv.Key == target;
                kv.Value.gameObject.SetActive(show);
                if (show)
                {
                    CanvasGroup cg = kv.Value.GetComponent<CanvasGroup>();
                    UIAnimator.FadeAndSlideIn(this, cg, kv.Value, 0.22f, 20f);
                }
            }

            bool show3DStage = target == AppScreen.Dashboard || target == AppScreen.Viewer3D;
            _viewer3D.SetInteractionEnabled(show3DStage);

            if (target == AppScreen.Dashboard)
            {
                _viewer3D.DisplayOrgan(OrganType.FullBody);
                UpdateDashboardLabel();
            }
            else if (target == AppScreen.Viewer3D)
            {
                _viewer3D.DisplayOrgan(_selectedOrgan);
                RefreshViewerHeader();
            }
            else if (target == AppScreen.OrganInfo)
            {
                RefreshOrganInfoPage();
            }
            else if (target == AppScreen.Home)
            {
                int lastPct = PlayerPrefs.GetInt("LastQuizPercent", -1);
                _homeStatsText.text = lastPct >= 0
                    ? $"8 3D Models  •  Voice Guides  •  Last Quiz Score: {lastPct}%"
                    : "8 3D Models  •  Voice Guides  •  14 Interactive Quiz Questions";
            }
        }

        private void HandleEmbeddedOrganTapped(OrganType tappedOrgan)
        {
            _selectedOrgan = tappedOrgan;
            if (_activeScreen == AppScreen.Dashboard)
            {
                UpdateDashboardLabel();
            }
        }

        private void UpdateDashboardLabel()
        {
            if (_dashboardSelectedLabel == null)
            {
                return;
            }
            OrganRuntimeInfo info = AnatomyCatalog.GetOrgan(_selectedOrgan);
            _dashboardSelectedLabel.text = _selectedOrgan == OrganType.FullBody
                ? "Drag to rotate 3D Human Body • Tap any internal organ to select"
                : $"Selected: {info.organName} ({info.bodySystem}) — Tap 'Inspect Selected' or 'View in AR'";
        }

        private void RefreshViewerHeader()
        {
            OrganRuntimeInfo info = AnatomyCatalog.GetOrgan(_selectedOrgan);
            _viewerOrganTitle.text = $"{info.organName} ({info.latinName})";
            _viewerOrganSub.text = $"{info.bodySystem} System • Drag to rotate • Pinch/Scroll to zoom";
            _viewerShellBtn.gameObject.SetActive(_selectedOrgan == OrganType.FullBody);
        }

        private void RefreshOrganInfoPage()
        {
            OrganRuntimeInfo info = AnatomyCatalog.GetOrgan(_selectedOrgan);
            _infoSystemText.text = $"{info.bodySystem.ToString().ToUpper()} SYSTEM";
            _infoTitleText.text = info.organName;
            _infoLatinText.text = $"Anatomical Name: {info.latinName}";
            _infoFunctionText.text = info.functionSummary;
            _infoStructureText.text = info.structureDetails;
            _infoDescText.text = info.description;

            if (info.keyFacts != null && info.keyFacts.Length > 0)
            {
                _infoFactsText.text = "• " + string.Join("\n• ", info.keyFacts);
            }
            else
            {
                _infoFactsText.text = info.shortTagline;
            }

            _infoCaptionText.text = info.voiceExplanationScript;
        }

        private void ToggleVoiceForSelected()
        {
            if (VoiceNarrationManager.Instance == null)
            {
                return;
            }

            if (VoiceNarrationManager.Instance.IsSpeaking)
            {
                VoiceNarrationManager.Instance.StopSpeaking();
            }
            else
            {
                SpeakOrgan(_selectedOrgan);
            }
        }

        private void SpeakOrgan(OrganType organType)
        {
            OrganRuntimeInfo info = AnatomyCatalog.GetOrgan(organType);
            if (VoiceNarrationManager.Instance != null)
            {
                VoiceNarrationManager.Instance.SpeakOrgan(info);
            }
        }

        private void HandleNarrationStateChanged(bool isSpeaking, string script)
        {
            string label = isSpeaking ? "Stop Voice" : "Play Voice Explanation";
            if (_infoVoiceToggleBtn != null)
            {
                _infoVoiceToggleBtn.GetComponentInChildren<TextMeshProUGUI>().text = label;
            }
            if (_viewerVoiceBtn != null)
            {
                _viewerVoiceBtn.GetComponentInChildren<TextMeshProUGUI>().text = isSpeaking ? "Stop Voice" : "Voice Explain";
            }
        }

        public void LaunchARVisualization(OrganType organType)
        {
            _selectedOrgan = organType;
            PlayerPrefs.SetInt("SelectedAROrgan", (int)organType);
            PlayerPrefs.Save();

            if (VoiceNarrationManager.Instance != null)
            {
                VoiceNarrationManager.Instance.StopSpeaking();
            }

            if (Application.CanStreamedLevelBeLoaded(arSceneName))
            {
                SceneManager.LoadScene(arSceneName);
            }
            else
            {
                Debug.LogWarning($"Scene '{arSceneName}' is not in Build Settings yet. Run 'AR Anatomy > Setup Project & Scenes' in Unity Editor.");
                NavigateTo(AppScreen.Viewer3D);
            }
        }
    }
}
