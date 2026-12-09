using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ARMedicalAnatomy.Data;
using ARMedicalAnatomy.Audio;

namespace ARMedicalAnatomy.UI
{
    public class QuizController : MonoBehaviour
    {
        public event Action OnBackRequested;

        private RectTransform _container;
        private TextMeshProUGUI _headerProgressText;
        private TextMeshProUGUI _scoreText;
        private TextMeshProUGUI _streakText;
        private TextMeshProUGUI _categoryBadgeText;
        private TextMeshProUGUI _questionText;
        private TextMeshProUGUI _feedbackText;
        private RectTransform _feedbackPanel;
        private Button[] _optionButtons = new Button[4];
        private TextMeshProUGUI[] _optionLabels = new TextMeshProUGUI[4];
        private Button _nextButton;
        private GameObject _quizCardObj;
        private GameObject _summaryCardObj;
        private TextMeshProUGUI _summaryScoreText;
        private TextMeshProUGUI _summaryMessageText;

        private List<QuizQuestion> _questions = new List<QuizQuestion>();
        private int _currentIndex;
        private int _score;
        private int _streak;
        private int _bestStreak;
        private bool _answeredCurrent;
        private OrganType? _activeFilter;

        public void BuildUI(RectTransform parent)
        {
            _container = parent;

            // Top bar
            RectTransform topBar = UIBuilderHelpers.CreatePanel(_container, "QuizTopBar", ThemePalette.TopBarBg, false);
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.sizeDelta = new Vector2(0f, 110f);

            HorizontalLayoutGroup topHlg = topBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            topHlg.padding = new RectOffset(20, 20, 18, 18);
            topHlg.spacing = 14f;
            topHlg.childAlignment = TextAnchor.MiddleLeft;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;

            Button backBtn = UIBuilderHelpers.CreateButton(topBar, "BackBtn", "< Back", ThemePalette.CardElevated, ThemePalette.TextPrimary, 22f, 56f, () => OnBackRequested?.Invoke());
            backBtn.GetComponent<LayoutElement>().preferredWidth = 130f;

            TextMeshProUGUI title = UIBuilderHelpers.CreateText(topBar, "QuizTitle", "Anatomy Quiz Lab", 30f, ThemePalette.TextPrimary, FontStyles.Bold);
            title.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _scoreText = UIBuilderHelpers.CreateText(topBar, "ScoreText", "Score: 0", 24f, ThemePalette.TealSecondary, FontStyles.Bold, TextAlignmentOptions.Right);
            _scoreText.gameObject.AddComponent<LayoutElement>().preferredWidth = 170f;

            // Scroll content
            ScrollRect scroll = UIBuilderHelpers.CreateVerticalScrollView(_container, "QuizScroll", out RectTransform content);
            RectTransform scrollRect = scroll.GetComponent<RectTransform>();
            scrollRect.anchorMin = Vector2.zero;
            scrollRect.anchorMax = Vector2.one;
            scrollRect.offsetMin = new Vector2(0f, 0f);
            scrollRect.offsetMax = new Vector2(0f, -110f);

            // Filter Strip
            RectTransform filterCard = UIBuilderHelpers.CreatePanel(content, "FilterCard", ThemePalette.CardSurface);
            VerticalLayoutGroup filterVlg = filterCard.gameObject.AddComponent<VerticalLayoutGroup>();
            filterVlg.padding = new RectOffset(20, 20, 16, 16);
            filterVlg.spacing = 12f;
            filterVlg.childControlWidth = true;
            filterVlg.childControlHeight = true;

            UIBuilderHelpers.CreateText(filterCard, "FilterTitle", "Topic Filter", 22f, ThemePalette.TextSecondary, FontStyles.Bold);

            GameObject row1 = new GameObject("Row1", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row1.transform.SetParent(filterCard, false);
            HorizontalLayoutGroup r1 = row1.GetComponent<HorizontalLayoutGroup>();
            r1.spacing = 10f;
            r1.childControlWidth = true;
            r1.childControlHeight = true;
            r1.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(row1.transform, "AllBtn", "All Organs", ThemePalette.CyanPrimary, ThemePalette.BackgroundDeep, 20f, 50f, () => StartQuiz(null));
            UIBuilderHelpers.CreateButton(row1.transform, "HeartBtn", "Heart", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 50f, () => StartQuiz(OrganType.Heart));
            UIBuilderHelpers.CreateButton(row1.transform, "BrainBtn", "Brain", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 50f, () => StartQuiz(OrganType.Brain));
            UIBuilderHelpers.CreateButton(row1.transform, "LungsBtn", "Lungs", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 50f, () => StartQuiz(OrganType.Lungs));

            GameObject row2 = new GameObject("Row2", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row2.transform.SetParent(filterCard, false);
            HorizontalLayoutGroup r2 = row2.GetComponent<HorizontalLayoutGroup>();
            r2.spacing = 10f;
            r2.childControlWidth = true;
            r2.childControlHeight = true;
            r2.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(row2.transform, "LiverBtn", "Liver", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 50f, () => StartQuiz(OrganType.Liver));
            UIBuilderHelpers.CreateButton(row2.transform, "KidneysBtn", "Kidneys", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 50f, () => StartQuiz(OrganType.Kidneys));
            UIBuilderHelpers.CreateButton(row2.transform, "StomachBtn", "Stomach", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 50f, () => StartQuiz(OrganType.Stomach));
            UIBuilderHelpers.CreateButton(row2.transform, "SkelBtn", "Skeleton", ThemePalette.CardElevated, ThemePalette.TextPrimary, 20f, 50f, () => StartQuiz(OrganType.Skeleton));

            // Quiz Card
            RectTransform quizCard = UIBuilderHelpers.CreatePanel(content, "QuizQuestionCard", ThemePalette.CardSurface);
            _quizCardObj = quizCard.gameObject;
            VerticalLayoutGroup qVlg = quizCard.gameObject.AddComponent<VerticalLayoutGroup>();
            qVlg.padding = new RectOffset(24, 24, 24, 24);
            qVlg.spacing = 16f;
            qVlg.childControlWidth = true;
            qVlg.childControlHeight = true;

            // Meta Row
            GameObject metaRow = new GameObject("MetaRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            metaRow.transform.SetParent(quizCard, false);
            HorizontalLayoutGroup mHlg = metaRow.GetComponent<HorizontalLayoutGroup>();
            mHlg.childControlWidth = true;
            mHlg.childControlHeight = true;
            mHlg.childForceExpandWidth = true;

            _headerProgressText = UIBuilderHelpers.CreateText(metaRow.transform, "Progress", "Question 1 / 14", 22f, ThemePalette.CyanPrimary, FontStyles.Bold);
            _streakText = UIBuilderHelpers.CreateText(metaRow.transform, "Streak", "Streak: 0", 22f, ThemePalette.AmberHighlight, FontStyles.Bold, TextAlignmentOptions.Right);

            _categoryBadgeText = UIBuilderHelpers.CreateText(quizCard, "CategoryBadge", "CARDIOVASCULAR  •  EASY", 20f, ThemePalette.TealSecondary, FontStyles.Bold);
            _questionText = UIBuilderHelpers.CreateText(quizCard, "QuestionText", "Question appears here", 28f, ThemePalette.TextPrimary, FontStyles.Bold);

            // 4 Option Buttons
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                Button optBtn = UIBuilderHelpers.CreateButton(quizCard, $"Option_{i}", $"Option {i + 1}", ThemePalette.CardElevated, ThemePalette.TextPrimary, 23f, 76f, () => SelectOption(idx));
                _optionButtons[i] = optBtn;
                _optionLabels[i] = optBtn.GetComponentInChildren<TextMeshProUGUI>();
                _optionLabels[i].alignment = TextAlignmentOptions.Left;
                _optionLabels[i].margin = new Vector4(18f, 0f, 18f, 0f);
            }

            // Feedback Box
            _feedbackPanel = UIBuilderHelpers.CreatePanel(quizCard, "FeedbackBox", ThemePalette.SurfaceDark);
            VerticalLayoutGroup fVlg = _feedbackPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            fVlg.padding = new RectOffset(18, 18, 16, 16);
            fVlg.spacing = 10f;
            fVlg.childControlWidth = true;
            fVlg.childControlHeight = true;
            _feedbackText = UIBuilderHelpers.CreateText(_feedbackPanel, "FeedbackText", "", 22f, ThemePalette.TextSecondary);
            _feedbackPanel.gameObject.SetActive(false);

            // Action Buttons (Read Aloud + Next)
            GameObject actionRow = new GameObject("QuizActions", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            actionRow.transform.SetParent(quizCard, false);
            HorizontalLayoutGroup aHlg = actionRow.GetComponent<HorizontalLayoutGroup>();
            aHlg.spacing = 12f;
            aHlg.childControlWidth = true;
            aHlg.childControlHeight = true;
            aHlg.childForceExpandWidth = true;

            UIBuilderHelpers.CreateButton(actionRow.transform, "SpeakQBtn", "Voice Question", ThemePalette.PurpleAccent, ThemePalette.TextPrimary, 22f, 62f, SpeakCurrentQuestion);
            _nextButton = UIBuilderHelpers.CreateButton(actionRow.transform, "NextBtn", "Next Question >", ThemePalette.CyanPrimary, ThemePalette.BackgroundDeep, 22f, 62f, AdvanceQuestion);
            _nextButton.interactable = false;

            // Summary Card
            RectTransform summaryCard = UIBuilderHelpers.CreatePanel(content, "QuizSummaryCard", ThemePalette.CardSurface);
            _summaryCardObj = summaryCard.gameObject;
            VerticalLayoutGroup sVlg = summaryCard.gameObject.AddComponent<VerticalLayoutGroup>();
            sVlg.padding = new RectOffset(28, 28, 32, 32);
            sVlg.spacing = 18f;
            sVlg.childControlWidth = true;
            sVlg.childControlHeight = true;

            UIBuilderHelpers.CreateText(summaryCard, "DoneTitle", "Quiz Completed!", 34f, ThemePalette.TealSecondary, FontStyles.Bold, TextAlignmentOptions.Center);
            _summaryScoreText = UIBuilderHelpers.CreateText(summaryCard, "SummaryScore", "0 / 0", 44f, ThemePalette.CyanPrimary, FontStyles.Bold, TextAlignmentOptions.Center);
            _summaryMessageText = UIBuilderHelpers.CreateText(summaryCard, "SummaryMsg", "", 24f, ThemePalette.TextSecondary, FontStyles.Normal, TextAlignmentOptions.Center);

            UIBuilderHelpers.CreateButton(summaryCard, "RetryBtn", "Retake Quiz", ThemePalette.CyanPrimary, ThemePalette.BackgroundDeep, 24f, 66f, () => StartQuiz(_activeFilter));
            UIBuilderHelpers.CreateButton(summaryCard, "AllTopicsBtn", "Try All Organs", ThemePalette.CardElevated, ThemePalette.TextPrimary, 22f, 60f, () => StartQuiz(null));

            _summaryCardObj.SetActive(false);
        }

        public void StartQuiz(OrganType? filterOrgan)
        {
            _activeFilter = filterOrgan;
            _questions = QuizBank.GetQuestions(filterOrgan);
            _currentIndex = 0;
            _score = 0;
            _streak = 0;
            _bestStreak = 0;

            _quizCardObj.SetActive(true);
            _summaryCardObj.SetActive(false);
            ShowCurrentQuestion();
        }

        private void ShowCurrentQuestion()
        {
            if (_questions == null || _questions.Count == 0)
            {
                return;
            }

            _answeredCurrent = false;
            _feedbackPanel.gameObject.SetActive(false);
            _nextButton.interactable = false;

            QuizQuestion q = _questions[_currentIndex];
            OrganRuntimeInfo organ = AnatomyCatalog.GetOrgan(q.relatedOrgan);

            _headerProgressText.text = $"Question {_currentIndex + 1} / {_questions.Count}";
            _scoreText.text = $"Score: {_score}";
            _streakText.text = $"Streak: {_streak}";
            _categoryBadgeText.text = $"{organ.organName.ToUpper()}  •  {q.difficulty.ToString().ToUpper()}";
            _questionText.text = q.questionText;

            for (int i = 0; i < 4; i++)
            {
                if (i < q.options.Length)
                {
                    _optionButtons[i].gameObject.SetActive(true);
                    _optionButtons[i].interactable = true;
                    _optionButtons[i].GetComponent<Image>().color = ThemePalette.CardElevated;
                    char letter = (char)('A' + i);
                    _optionLabels[i].text = $"{letter}.  {q.options[i]}";
                }
                else
                {
                    _optionButtons[i].gameObject.SetActive(false);
                }
            }
        }

        private void SelectOption(int index)
        {
            if (_answeredCurrent)
            {
                return;
            }

            _answeredCurrent = true;
            QuizQuestion q = _questions[_currentIndex];
            bool isCorrect = index == q.correctOptionIndex;

            if (isCorrect)
            {
                _score++;
                _streak++;
                _bestStreak = Mathf.Max(_bestStreak, _streak);
            }
            else
            {
                _streak = 0;
            }

            for (int i = 0; i < _optionButtons.Length; i++)
            {
                _optionButtons[i].interactable = false;
                Image bg = _optionButtons[i].GetComponent<Image>();
                if (i == q.correctOptionIndex)
                {
                    bg.color = ThemePalette.SuccessGreen;
                }
                else if (i == index && !isCorrect)
                {
                    bg.color = ThemePalette.ErrorRed;
                }
            }

            _scoreText.text = $"Score: {_score}";
            _streakText.text = $"Streak: {_streak}";
            _feedbackPanel.gameObject.SetActive(true);
            _feedbackText.text = (isCorrect ? "Correct! " : "Not quite. ") + q.explanation;
            _feedbackText.color = isCorrect ? ThemePalette.TealSecondary : ThemePalette.TextPrimary;
            _nextButton.interactable = true;

            if (isCorrect)
            {
                UIAnimator.PulseTransform(this, _optionButtons[index].transform);
            }
        }

        private void AdvanceQuestion()
        {
            _currentIndex++;
            if (_currentIndex >= _questions.Count)
            {
                ShowSummary();
            }
            else
            {
                ShowCurrentQuestion();
            }
        }

        private void ShowSummary()
        {
            _quizCardObj.SetActive(false);
            _summaryCardObj.SetActive(true);

            int total = _questions.Count;
            int pct = Mathf.RoundToInt((_score / (float)Mathf.Max(total, 1)) * 100f);
            PlayerPrefs.SetInt("LastQuizPercent", pct);
            PlayerPrefs.Save();

            _summaryScoreText.text = $"{_score} / {total}  ({pct}%)";
            _summaryMessageText.text = pct >= 80
                ? $"Outstanding anatomical mastery! Best streak: {_bestStreak}. Ready for clinical viva!"
                : pct >= 50
                    ? $"Good progress! Best streak: {_bestStreak}. Review organ info and voice guides to reach 100%."
                    : $"Keep exploring the 3D & AR models! Best streak: {_bestStreak}.";

            if (VoiceNarrationManager.Instance != null)
            {
                VoiceNarrationManager.Instance.SpeakText($"Quiz complete. You scored {_score} out of {total}, or {pct} percent.");
            }
        }

        private void SpeakCurrentQuestion()
        {
            if (_questions == null || _currentIndex >= _questions.Count)
            {
                return;
            }
            if (VoiceNarrationManager.Instance != null)
            {
                VoiceNarrationManager.Instance.SpeakText(_questions[_currentIndex].questionText);
            }
        }
    }
}
