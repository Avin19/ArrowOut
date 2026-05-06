using System;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using ArrowPuzzle.Presenter;
using ArrowPuzzle.Bootstrap;

namespace ArrowPuzzle.View
{
    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance;
        private UIDocument uiDocument;
        Rect _lastSafeArea;
        Vector2Int _lastScreenSize;

        /// <summary>
        /// Raised when the player taps "Watch ad to continue". Subscribe from your AdsManager, show a rewarded ad,
        /// then call <see cref="NotifyAdContinueRewarded"/> on success or <see cref="NotifyAdContinueFailed"/> if unavailable.
        /// </summary>
        public event Action WatchAdContinueRequested;

        /// <summary>
        /// Raised from the pause menu "watch ad" button for bonus lives (does not clear modals). After reward call
        /// <see cref="NotifyPauseBonusLifeRewarded"/>; otherwise <see cref="NotifyPauseBonusLifeFailed"/>.
        /// </summary>
        public event Action PauseBonusLifeAdRequested;

        int _pendingFinalScore;
        int _pendingLevelReached;

        void OnEnable()
        {
            WatchAdContinueRequested += HandleWatchAdContinueRequested;
            PauseBonusLifeAdRequested += HandlePauseBonusLifeAdRequested;
        }

        void OnDisable()
        {
            WatchAdContinueRequested -= HandleWatchAdContinueRequested;
            PauseBonusLifeAdRequested -= HandlePauseBonusLifeAdRequested;
        }

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {
            // Get the UIDocument from this GameObject
            uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null)
            {
                Debug.LogError("UIDocument component not found on GameStateManager!");
            }
            RefreshSafeAreaIfNeeded(true);
        }

        void Update()
        {
            RefreshSafeAreaIfNeeded();
        }

        /// <summary>
        /// True when this document is showing a full-screen game-state panel (continue offer, game over, victory).
        /// </summary>
        public bool HasActiveModal =>
            uiDocument != null &&
            uiDocument.rootVisualElement != null &&
            uiDocument.rootVisualElement.childCount > 0;

        public void RequestPauseBonusLifeAd()
        {
            PauseBonusLifeAdRequested?.Invoke();
        }

        /// <summary>
        /// Call after the player earns the rewarded bonus life from the pause menu.
        /// </summary>
        public void NotifyPauseBonusLifeRewarded()
        {
            var lm = LevelManager.Instance != null ? LevelManager.Instance : FindObjectOfType<LevelManager>();
            if (lm != null)
                lm.GrantBonusLife();

            GameplayPauseMenu.Instance?.OnPauseBonusAdCompleted(true);
        }

        public void NotifyPauseBonusLifeFailed()
        {
            GameplayPauseMenu.Instance?.OnPauseBonusAdCompleted(false);
        }

        static void DismissGameplayPauseOverlay()
        {
            GameplayPauseMenu.Instance?.DismissPauseOverlay();
        }

        /// <summary>
        /// Shown when lives reach zero. Offers rewarded ad (your listener) or main menu.
        /// </summary>
        public void ShowContinueOffer(int currentScore, int levelReached)
        {
            if (uiDocument == null)
            {
                Debug.LogError("UIDocument not found!");
                return;
            }

            DismissGameplayPauseOverlay();

            var asset = Resources.Load<VisualTreeAsset>("AdContinueOfferPanel");
            if (asset == null)
            {
                Debug.LogError("AdContinueOfferPanel UXML not found in Resources!");
                ShowGameOver(currentScore, levelReached);
                return;
            }

            _pendingFinalScore = currentScore;
            _pendingLevelReached = levelReached;

            var root = uiDocument.rootVisualElement;
            root.Clear();
            asset.CloneTree(root);
            AdMobManager.Instance?.HideBanner();
            AdMobManager.Instance?.HideNativeAdvanced();

            root.Q<Label>("LevelLabel").text = $"Level {levelReached}";
            root.Q<Label>("ScoreLabel").text = $"Score · {currentScore}";

            var watchBtn = root.Q<Button>("WatchAdButton");
            var menuBtn = root.Q<Button>("MainMenuButton");

            watchBtn.clicked += () =>
            {
                watchBtn.SetEnabled(false);
                WatchAdContinueRequested?.Invoke();
            };
            menuBtn.clicked += () => GoToMainMenu();

            Time.timeScale = 0f;
        }

        /// <summary>
        /// Call from your AdsManager after the player earns the rewarded continue.
        /// </summary>
        public void NotifyAdContinueRewarded()
        {
            Time.timeScale = 1f;
            DismissGameplayPauseOverlay();
            if (uiDocument != null)
                uiDocument.rootVisualElement.Clear();

            var lm = LevelManager.Instance != null ? LevelManager.Instance : FindObjectOfType<LevelManager>();
            if (lm != null)
                lm.ReviveAfterRewardedAd();

            AdMobManager.Instance?.ShowBanner();
            AdMobManager.Instance?.ShowNativeAdvanced();
        }

        /// <summary>
        /// Call when the ad fails to load, is skipped, or was not rewarded — falls back to the classic game over screen.
        /// </summary>
        public void NotifyAdContinueFailed()
        {
            ShowGameOver(_pendingFinalScore, _pendingLevelReached);
        }

        public void ShowGameOver(int finalScore, int levelReached)
        {
            if (uiDocument == null)
            {
                Debug.LogError("UIDocument not found!");
                return;
            }

            DismissGameplayPauseOverlay();

            // Load and display game over panel
            var gameOverAsset = Resources.Load<VisualTreeAsset>("GameOverPanel");
            if (gameOverAsset == null)
            {
                Debug.LogError("GameOverPanel UXML not found in Resources!");
                return;
            }

            var root = uiDocument.rootVisualElement;
            root.Clear();
            gameOverAsset.CloneTree(root);

            AdMobManager.Instance?.HideBanner();
            AdMobManager.Instance?.HideNativeAdvanced();
            AdMobManager.Instance?.TryShowInterstitial();
            
            root.Q<Label>("FinalScoreLabel").text = $"Final Score: {finalScore}";
            root.Q<Label>("LevelReachedLabel").text = $"Level Reached: {levelReached}";
            
            var restartBtn = root.Q<Button>("RestartButton");
            var menuBtn = root.Q<Button>("MainMenuButton");
            
            restartBtn.clicked += () => RestartLevel();
            menuBtn.clicked += () => GoToMainMenu();
            
            Time.timeScale = 0f; // Pause game
        }

        public void ShowVictory(int score, int remainingLives, string time, bool challengeRun = false)
        {
            if (uiDocument == null)
            {
                Debug.LogError("UIDocument not found!");
                return;
            }

            DismissGameplayPauseOverlay();

            // Load and display victory panel
            var victoryAsset = Resources.Load<VisualTreeAsset>("VictoryPanel");
            if (victoryAsset == null)
            {
                Debug.LogError("VictoryPanel UXML not found in Resources!");
                return;
            }

            var root = uiDocument.rootVisualElement;
            root.Clear();
            victoryAsset.CloneTree(root);

            AdMobManager.Instance?.HideBanner();
            AdMobManager.Instance?.HideNativeAdvanced();
            AdMobManager.Instance?.TryShowInterstitial();

            var msg = root.Q<Label>("MessageLabel");
            if (msg != null && challengeRun)
                msg.text = "Huge grid cleared — play another shuffle?";

            root.Q<Label>("FinalScoreLabel").text = $"Score: {score}";
            root.Q<Label>("RemainingLivesLabel").text = $"Lives Remaining: {remainingLives}";
            root.Q<Label>("TimeLabel").text = $"Time: {time}";
            
            var nextBtn = root.Q<Button>("NextLevelButton");
            var menuBtn = root.Q<Button>("MainMenuButton");

            if (nextBtn != null)
            {
                nextBtn.text = challengeRun ? "Play again" : "Next level";
                nextBtn.SetEnabled(true);
                nextBtn.clicked += () => NextLevel();
            }

            if (menuBtn != null)
            {
                menuBtn.SetEnabled(true);
                menuBtn.clicked += () => GoToMainMenu();
            }
            
            Time.timeScale = 0f; // Pause game
        }

        void RestartLevel()
        {
            Time.timeScale = 1f;
            var lm = LevelManager.Instance != null ? LevelManager.Instance : FindObjectOfType<LevelManager>();
            if (lm != null && lm.IsChallengeRun && lm.GetCurrentLevelData() != null)
                GameSession.QueueChallengeMode(lm.GetCurrentLevelData().gridSize);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        void NextLevel()
        {
            Time.timeScale = 1f;
            
            // Clear the UI panel
            if (uiDocument != null)
            {
                uiDocument.rootVisualElement.Clear();
            }
            
            var levelManager = LevelManager.Instance != null ? LevelManager.Instance : FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                if (levelManager.IsChallengeRun)
                    levelManager.RestartChallengeRun();
                else
                    levelManager.CompleteLevel();
            }
        }

        void GoToMainMenu()
        {
            Time.timeScale = 1f;
            AdMobManager.Instance?.ShowBanner();
            AdMobManager.Instance?.ShowNativeAdvanced();
            SceneManager.LoadScene("MainMenu");
        }

        void HandleWatchAdContinueRequested()
        {
            var adMob = AdMobManager.Instance;
            if (adMob == null)
            {
                NotifyAdContinueFailed();
                return;
            }

            if (adMob.IsRewardedInterstitialReady())
            {
                adMob.ShowRewardedInterstitial(NotifyAdContinueRewarded);
                return;
            }

            if (!adMob.IsRewardedReady())
            {
                NotifyAdContinueFailed();
                return;
            }

            adMob.ShowRewarded(NotifyAdContinueRewarded);
        }

        void HandlePauseBonusLifeAdRequested()
        {
            var adMob = AdMobManager.Instance;
            if (adMob == null)
            {
                NotifyPauseBonusLifeFailed();
                return;
            }

            if (adMob.IsRewardedInterstitialReady())
            {
                adMob.ShowRewardedInterstitial(NotifyPauseBonusLifeRewarded);
                return;
            }

            if (adMob.IsRewardedReady())
            {
                adMob.ShowRewarded(NotifyPauseBonusLifeRewarded);
                return;
            }

            NotifyPauseBonusLifeFailed();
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
            UIToolkitSafeArea.Apply(uiDocument.rootVisualElement);
        }
    }
}
