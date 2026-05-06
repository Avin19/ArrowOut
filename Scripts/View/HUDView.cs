using UnityEngine;
using UnityEngine.UIElements;
using System;

namespace ArrowPuzzle.View
{
    public class HUDView : MonoBehaviour
    {
        public UIDocument uiDocument;
        Rect _lastSafeArea;
        Vector2Int _lastScreenSize;
        private Label scoreLabel;
        private Label timerLabel;
        private Label powerUpBanner;
        private Label levelLabel;
        private Label livesLabel;
        private Button resetButton;
        private Button hintButton;
        private Button undoButton;

        public event Action ResetPressed;
        public event Action HintPressed;
        public event Action UndoPressed;

        void Awake()
        {
            // Auto-find UIDocument if not assigned
            if (uiDocument == null)
            {
                uiDocument = GetComponent<UIDocument>();
            }

            if (uiDocument == null)
            {
                Debug.LogError("UIDocument not found on HUD GameObject!");
                return;
            }

            var root = uiDocument.rootVisualElement;
            scoreLabel = root.Q<Label>("ScoreLabel");
            timerLabel = root.Q<Label>("TimerLabel");
            powerUpBanner = root.Q<Label>("PowerUpBanner");
            levelLabel = root.Q<Label>("LevelLabel");
            livesLabel = root.Q<Label>("LivesLabel");
            resetButton = root.Q<Button>("ResetButton");
            hintButton = root.Q<Button>("HintButton");
            undoButton = root.Q<Button>("UndoButton");

            if (resetButton != null)
                resetButton.clicked += OnResetClicked;
            if (hintButton != null)
                hintButton.clicked += OnHintClicked;
            if (undoButton != null)
                undoButton.clicked += OnUndoClicked;

            RefreshSafeAreaIfNeeded(true);
        }

        void Update()
        {
            RefreshSafeAreaIfNeeded();
        }

        void OnDestroy()
        {
            if (resetButton != null)
                resetButton.clicked -= OnResetClicked;
            if (hintButton != null)
                hintButton.clicked -= OnHintClicked;
            if (undoButton != null)
                undoButton.clicked -= OnUndoClicked;
        }

        void OnResetClicked() => ResetPressed?.Invoke();
        void OnHintClicked() => HintPressed?.Invoke();
        void OnUndoClicked() => UndoPressed?.Invoke();

        public void SetUndoEnabled(bool enabled)
        {
            if (undoButton != null)
                undoButton.SetEnabled(enabled);
        }

        public void SetScore(int score)
        {
            if (scoreLabel != null)
                scoreLabel.text = $"⭐ {score}";
        }

        public void SetTimer(string time)
        {
            if (timerLabel != null)
                timerLabel.text = $"⏱ {time}";
        }

        public void SetLevel(int level)
        {
            if (levelLabel != null)
                levelLabel.text = $"LEVEL {level}";
        }

        public void SetLevelCaption(string caption)
        {
            if (levelLabel != null)
                levelLabel.text = caption;
        }

        public void SetLives(int lives)
        {
            if (livesLabel != null)
                livesLabel.text = $"❤️ x{lives}";
        }

        public void ShowPowerUpBanner(string message)
        {
            powerUpBanner.text = message;
            powerUpBanner.style.visibility = Visibility.Visible;
        }

        public void HidePowerUpBanner()
        {
            powerUpBanner.style.visibility = Visibility.Hidden;
        }

        void RefreshSafeAreaIfNeeded(bool force = false)
        {
            if (uiDocument == null)
                return;

            Rect sa = Screen.safeArea;
            Vector2Int sz = new Vector2Int(Screen.width, Screen.height);
            if (!force && sa == _lastSafeArea && sz == _lastScreenSize)
                return;

            _lastSafeArea = sa;
            _lastScreenSize = sz;
            // HUD already has explicit top and bottom containers; only apply horizontal insets.
            UIToolkitSafeArea.Apply(uiDocument.rootVisualElement, 0f, 0f);
        }
    }
}
