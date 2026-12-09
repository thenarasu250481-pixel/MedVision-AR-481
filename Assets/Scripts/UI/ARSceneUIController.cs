using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using ARMedicalAnatomy.AR;
using ARMedicalAnatomy.Audio;
using ARMedicalAnatomy.Data;

namespace ARMedicalAnatomy.UI
{
    public class ARSceneUIController : MonoBehaviour
    {
        [Header("References")]
        public ARAnatomyManager arManager;
        public string mainAppSceneName = "MainApp";

        private TextMeshProUGUI _statusBannerText;
        private TextMeshProUGUI _organTitleText;
        private Button _voiceBtn;
        private GameObject _manipulationDock;
        private Slider _elevationSlider;

        private void Start()
        {
            if (arManager == null)
            {
                arManager = FindObjectOfType<ARAnatomyManager>();
            }

            if (VoiceNarrationManager.Instance == null)
            {
                GameObject voiceGo = new GameObject("VoiceNarrationManager");
                voiceGo.AddComponent<VoiceNarrationManager>();
            }

            BuildARHud();

            if (arManager != null)
            {
                arManager.OnARStatusChanged += HandleStatusChanged;
                arManager.OnModelPlacedChanged += HandlePlacedChanged;
                RefreshOrganHeader();
            }

            if (VoiceNarrationManager.Instance != null)
            {
                VoiceNarrationManager.Instance.OnNarrationStateChanged += HandleVoiceState;
            }
        }

        private void OnDestroy()
        {
            if (arManager != null)
            {
                arManager.OnARStatusChanged -= HandleStatusChanged;
                arManager.OnModelPlacedChanged -= HandlePlacedChanged;
            }
            if (VoiceNarrationManager.Instance != null)
            {
                VoiceNarrationManager.Instance.OnNarrationStateChanged -= HandleVoiceState;
            }
        }

        private void BuildARHud()
        {
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
            }

            GameObject canvasGo = new GameObject("ARHudCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            // Top Bar
            RectTransform topBar = UIBuilderHelpers.CreatePanel(canvas.transform, "ARTopBar", ThemePalette.TopBarBg, false);
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.sizeDelta = new Vector2(0f, 118f);

            HorizontalLayoutGroup th = topBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            th.padding = new RectOffset(18, 18, 18, 18);
            th.spacing = 12f;
            th.childAlignment = TextAnchor.MiddleLeft;
            th.childControlWidth = true;
            th.childControlHeight = true;
            th.childForceExpandWidth = false;

            Button backBtn = UIBuilderHelpers.CreateButton(topBar, "BackBtn", "< Exit AR", ThemePalette.CardElevated, ThemePalette.TextPrimary, 21f, 58f, ReturnToMainApp);
            backBtn.GetComponent<LayoutElement>().preferredWidth = 145f;

            _organTitleText = UIBuilderHelpers.CreateText(topBar, "AROrganTitle", "AR Visualization", 28f, ThemePalette.TextPrimary, FontStyles.Bold);
            _organTitleText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _voiceBtn = UIBuilderHelpers.CreateButton(topBar, "VoiceBtn", "Voice", ThemePalette.PurpleAccent, ThemePalette.TextPrimary, 21f, 58f, ToggleVoice);
            _voiceBtn.GetComponent<LayoutElement>().preferredWidth = 130f;

            // Status Pill
            RectTransform statusCard = UIBuilderHelpers.CreatePanel(canvas.transform, "StatusPill", ThemePalette.OverlayGlass);
            statusCard.anchorMin = new Vector2(0.04f, 1f);
            statusCard.anchorMax = new Vector2(0.96f, 1f);
            statusCard.pivot = new Vector2(0.5f, 1f);
            statusCard.anchoredPosition = new Vector2(0f, -134f);
            statusCard.sizeDelta = new Vector2(0f, 76f);

            _statusBannerText = UIBuilderHelpers.CreateText(statusCard, "StatusText", "Scanning for surfaces...", 21f, ThemePalette.CyanPrimary, FontStyles.Bold, TextAlignmentOptions.Center);
            UIBuilderHelpers.StretchFull(_statusBannerText.rectTransform, 12f);

            // Bottom Controls Dock
            RectTransform bottomDock = UIBuilderHelpers.CreatePanel(canvas.transform, "ARBottomDock", ThemePalette.OverlayGlass);
            bottomDock.anchorMin = new Vector2(0.03f, 0.02f);
            bottomDock.anchorMax = new Vector2(0.97f, 0.02f);
            bottomDock.pivot = new Vector2(0.5f, 0f);
            bottomDock.sizeDelta = new Vector2(0f, 320f);

            VerticalLayoutGroup bv = bottomDock.gameObject.AddComponent<VerticalLayoutGroup>();
            bv.padding = new RectOffset(16, 16, 14, 14);
            bv.spacing = 10f;
            bv.childControlWidth = true;
            bv.childControlHeight = true;

            // Organ Quick Switcher Row
            UIBuilderHelpers.CreateText(bottomDock, "SwitchLabel", "Switch 3D Organ in AR", 19f, ThemePalette.TextSecondary, FontStyles.Bold);

            GameObject organRow1 = new GameObject("OrganRow1", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            organRow1.transform.SetParent(bottomDock, false);
            HorizontalLayoutGroup or1 = organRow1.GetComponent<HorizontalLayoutGroup>();
            or1.spacing = 8f;
            or1.childControlWidth = true;
            or1.childControlHeight = true;
            or1.childForceExpandWidth = true;

            AddSwitchBtn(organRow1.transform, "Body", OrganType.FullBody);
            AddSwitchBtn(organRow1.transform, "Heart", OrganType.Heart);
            AddSwitchBtn(organRow1.transform, "Brain", OrganType.Brain);
            AddSwitchBtn(organRow1.transform, "Lungs", OrganType.Lungs);

            GameObject organRow2 = new GameObject("OrganRow2", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            organRow2.transform.SetParent(bottomDock, false);
            HorizontalLayoutGroup or2 = organRow2.GetComponent<HorizontalLayoutGroup>();
            or2.spacing = 8f;
            or2.childControlWidth = true;
            or2.childControlHeight = true;
            or2.childForceExpandWidth = true;

            AddSwitchBtn(organRow2.transform, "Liver", OrganType.Liver);
            AddSwitchBtn(organRow2.transform, "Kidneys", OrganType.Kidneys);
            AddSwitchBtn(organRow2.transform, "Stomach", OrganType.Stomach);
            AddSwitchBtn(organRow2.transform, "Skeleton", OrganType.Skeleton);

            // Manipulation Controls (Scale, Rotate, Reset)
            GameObject manipRow = new GameObject("ManipRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            manipRow.transform.SetParent(bottomDock, false);
            _manipulationDock = manipRow;
            HorizontalLayoutGroup mh = manipRow.GetComponent<HorizontalLayoutGroup>();
            mh.spacing = 8f;
            mh.childControlWidth = true;
            mh.childControlHeight = true;
            mh.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(manipRow.transform, "ScaleDown", "Scale -", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => { if (arManager != null) arManager.AdjustScale(GetNextScale(-0.15f)); });
            UIBuilderHelpers.CreateButton(manipRow.transform, "ScaleUp", "Scale +", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => { if (arManager != null) arManager.AdjustScale(GetNextScale(0.15f)); });
            UIBuilderHelpers.CreateButton(manipRow.transform, "RotLeft", "Rot -30", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => { if (arManager != null) arManager.RotateModel(-30f); });
            UIBuilderHelpers.CreateButton(manipRow.transform, "RotRight", "Rot +30", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 52f, () => { if (arManager != null) arManager.RotateModel(30f); });
            UIBuilderHelpers.CreateButton(manipRow.transform, "ResetBtn", "Re-Place", ThemePalette.CoralAccent, ThemePalette.TextPrimary, 20f, 52f, () => { if (arManager != null) arManager.ResetPlacement(); });

            // Precision Sliders Row
            GameObject sliderRow = new GameObject("SliderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            sliderRow.transform.SetParent(bottomDock, false);
            HorizontalLayoutGroup sh = sliderRow.GetComponent<HorizontalLayoutGroup>();
            sh.spacing = 12f;
            sh.childAlignment = TextAnchor.MiddleLeft;
            sh.childControlWidth = true;
            sh.childControlHeight = true;

            TextMeshProUGUI elevLbl = UIBuilderHelpers.CreateText(sliderRow.transform, "ElevLbl", "Height", 19f, ThemePalette.TextSecondary);
            elevLbl.gameObject.AddComponent<LayoutElement>().preferredWidth = 85f;
            _elevationSlider = CreateSimpleSlider(sliderRow.transform, -0.25f, 0.75f, 0f, val => { if (arManager != null) arManager.SetVerticalElevation(val); });
        }

        private float _uiScaleTracker = 0.75f;
        private float GetNextScale(float delta)
        {
            _uiScaleTracker = Mathf.Clamp(_uiScaleTracker + delta, 0.25f, 2.5f);
            return _uiScaleTracker;
        }

        private void AddSwitchBtn(Transform parent, string label, OrganType type)
        {
            UIBuilderHelpers.CreateButton(parent, $"Switch_{type}", label, ThemePalette.CardSurface, ThemePalette.TextPrimary, 19f, 48f, () =>
            {
                if (arManager != null)
                {
                    arManager.SelectOrgan(type);
                    RefreshOrganHeader();
                }
            });
        }

        private Slider CreateSimpleSlider(Transform parent, float min, float max, float initial, UnityEngine.Events.UnityAction<float> onValueChanged)
        {
            RectTransform bg = UIBuilderHelpers.CreatePanel(parent, "ElevationSlider", ThemePalette.CardSurface);
            LayoutElement le = bg.gameObject.AddComponent<LayoutElement>();
            le.flexibleWidth = 1f;
            le.preferredHeight = 36f;

            Slider slider = bg.gameObject.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = initial;

            RectTransform handleArea = new GameObject("HandleSlideArea", typeof(RectTransform)).GetComponent<RectTransform>();
            handleArea.SetParent(bg, false);
            UIBuilderHelpers.StretchFull(handleArea, 12f);

            RectTransform handle = UIBuilderHelpers.CreatePanel(handleArea, "Handle", ThemePalette.CyanPrimary);
            handle.sizeDelta = new Vector2(30f, 36f);
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.onValueChanged.AddListener(onValueChanged);
            return slider;
        }

        private void RefreshOrganHeader()
        {
            if (arManager == null || _organTitleText == null)
            {
                return;
            }
            OrganRuntimeInfo info = AnatomyCatalog.GetOrgan(arManager.SelectedOrgan);
            _organTitleText.text = $"AR: {info.organName}";
        }

        private void HandleStatusChanged(string msg)
        {
            if (_statusBannerText != null)
            {
                _statusBannerText.text = msg;
            }
        }

        private void HandlePlacedChanged(bool placed)
        {
            if (_manipulationDock != null)
            {
                _manipulationDock.SetActive(true);
            }
        }

        private void ToggleVoice()
        {
            if (VoiceNarrationManager.Instance == null || arManager == null)
            {
                return;
            }

            if (VoiceNarrationManager.Instance.IsSpeaking)
            {
                VoiceNarrationManager.Instance.StopSpeaking();
            }
            else
            {
                OrganRuntimeInfo info = AnatomyCatalog.GetOrgan(arManager.SelectedOrgan);
                VoiceNarrationManager.Instance.SpeakOrgan(info);
            }
        }

        private void HandleVoiceState(bool speaking, string _)
        {
            if (_voiceBtn != null)
            {
                _voiceBtn.GetComponentInChildren<TextMeshProUGUI>().text = speaking ? "Stop" : "Voice";
            }
        }

        private void ReturnToMainApp()
        {
            if (VoiceNarrationManager.Instance != null)
            {
                VoiceNarrationManager.Instance.StopSpeaking();
            }
            if (Application.CanStreamedLevelBeLoaded(mainAppSceneName))
            {
                SceneManager.LoadScene(mainAppSceneName);
            }
        }
    }
}
