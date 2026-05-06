using ArrowPuzzle.Model;
using ArrowPuzzle.View;
using ArrowPuzzle.Grid;
using ArrowPuzzle.Bootstrap;
using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle.Presenter
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance;
        public LevelDataAsset levelDataAsset;
        [Tooltip("Lives granted when NotifyAdContinueRewarded runs after a rewarded ad.")]
        public int livesGrantedFromRewardedAd = 1;
        [Tooltip("Fallback lives/density when starting Challenge Mode (invoked from main menu).")]
        public int challengeModeLives = 5;
        public float challengeArrowDensity = 0.42f;

        private PlayerData playerData;

        private int currentLevel = 1;
        private LevelData currentLevelData;
        private int currentLives;
        private int currentScore;
        bool challengeModeActive;
        int challengeQueuedGrid;

        public bool IsChallengeRun => challengeModeActive;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

            if (GameSession.TryConsumeChallenge(out int gs))
            {
                challengeModeActive = true;
                challengeQueuedGrid = Mathf.Clamp(gs, 8, 25);
            }

            TryResolveLevelDataAsset();
        }

        /// <summary>
        /// Uses the Inspector reference when set; otherwise loads <c>Resources/LevelDataAsset</c> so scenes stay playable without manual wiring.
        /// </summary>
        void TryResolveLevelDataAsset()
        {
            if (levelDataAsset != null)
                return;

            levelDataAsset = Resources.Load<LevelDataAsset>("LevelDataAsset");
            if (levelDataAsset == null)
                Debug.LogWarning(
                    "LevelManager: No Level Data Asset assigned. Add one in the Inspector or keep Assets/Resources/LevelDataAsset.asset for automatic loading.");
        }

        void Start()
        {
            playerData = new PlayerData();
            playerData.LoadData();
            currentLevel = playerData.currentLevel;

            if (challengeModeActive)
                ApplyChallengeLevel(challengeQueuedGrid);
            else
                LoadLevel(currentLevel);

            RefreshGridBoardFromCurrentLevel();
        }

        /// <summary>
        /// Applies <see cref="currentLevelData"/> grid size and regenerates the board.
        /// Called after level data is ready so startup order vs <see cref="GameManager"/> / <see cref="GridBoard"/> does not matter.
        /// </summary>
        void RefreshGridBoardFromCurrentLevel()
        {
            if (currentLevelData == null)
                return;

            var gridBoard = FindObjectOfType<GridBoard>();
            if (gridBoard == null)
                return;

            gridBoard.gridSize = currentLevelData.gridSize;
            gridBoard.GenerateSolvableGrid();
        }

        void ApplyChallengeLevel(int gridSide)
        {
            currentLevelData = new LevelData(0, gridSide, challengeArrowDensity, challengeModeLives)
            {
                targetScore = 0
            };
            currentLevel = 0;
            currentLives = currentLevelData.lives;
            currentScore = 0;

            Debug.Log($"Challenge mode: {gridSide}×{gridSide} grid, lives {currentLives}");
        }

        /// <summary>
        /// Called from victory UI when challenge mode is active — new random board, same size.
        /// </summary>
        public void RestartChallengeRun()
        {
            if (!challengeModeActive || currentLevelData == null)
                return;

            currentScore = 0;
            currentLives = currentLevelData.lives;

            RefreshGridBoardFromCurrentLevel();

            var hudView = FindObjectOfType<HUDView>();
            if (hudView != null)
            {
                int g = currentLevelData.gridSize;
                hudView.SetLevelCaption($"Challenge · {g}×{g}");
                hudView.SetLives(currentLives);
                hudView.SetScore(0);
            }

            var gm = FindObjectOfType<GameManager>();
            if (gm != null)
                gm.ResetSessionTimer();
        }

        public void LoadLevel(int levelNumber)
        {
            TryResolveLevelDataAsset();

            if (levelDataAsset == null)
            {
                Debug.LogWarning($"LevelDataAsset missing — using built-in defaults for level {levelNumber}.");
                currentLevelData = new LevelData(levelNumber, 5, 0.6f, 5);
                currentLevel = levelNumber;
                currentLives = currentLevelData.lives;
                currentScore = 0;
                return;
            }

            currentLevelData = levelDataAsset.GetLevel(levelNumber);
            if (currentLevelData == null)
            {
                Debug.LogWarning($"Level {levelNumber} not found in LevelDataAsset. Using default fallback.");
                currentLevelData = new LevelData(levelNumber, 5, 0.6f, 5);
            }

            currentLevel = levelNumber;
            currentLives = currentLevelData.lives;
            currentScore = 0;

            Debug.Log($"Loaded Level {currentLevel}: Grid {currentLevelData.gridSize}x{currentLevelData.gridSize}, Lives: {currentLives}");
        }

        public void LoseLife()
        {
            currentLives--;
            Debug.Log($"Life lost! Remaining lives: {currentLives}");

            // Update HUD
            var hudView = FindObjectOfType<HUDView>();
            if (hudView != null)
            {
                hudView.SetLives(currentLives);
            }

            if (currentLives <= 0)
            {
                OfferContinueAfterLivesDepleted();
            }
        }

        /// <summary>
        /// Called when the player earns a continue from a rewarded ad. Resumes play with extra lives.
        /// </summary>
        public void ReviveAfterRewardedAd(int livesGranted = -1)
        {
            int grant = livesGranted > 0 ? livesGranted : livesGrantedFromRewardedAd;
            currentLives += grant;
            if (currentLives < 1)
                currentLives = grant;

            var hudView = FindObjectOfType<HUDView>();
            if (hudView != null)
            {
                hudView.SetLives(currentLives);
            }

            Debug.Log($"Continue from ad: +{grant} lives (now {currentLives}).");
        }

        /// <summary>
        /// Adds lives from a rewarded ad without applying continue-specific revival rules.
        /// </summary>
        public void GrantBonusLife(int livesGranted = -1)
        {
            int grant = livesGranted > 0 ? livesGranted : livesGrantedFromRewardedAd;
            currentLives += grant;

            var hudView = FindObjectOfType<HUDView>();
            if (hudView != null)
                hudView.SetLives(currentLives);

            Debug.Log($"Bonus life from ad: +{grant} (now {currentLives}).");
        }

        void OfferContinueAfterLivesDepleted()
        {
            Debug.Log($"Out of lives. Final Score: {currentScore}");
            var gameStateManager = FindObjectOfType<GameStateManager>();
            if (gameStateManager != null)
            {
                gameStateManager.ShowContinueOffer(currentScore, currentLevel);
            }
            else
            {
                Debug.LogError("GameStateManager not found in scene!");
            }
        }

        void GameOver()
        {
            Debug.Log($"Game Over! Final Score: {currentScore}");
            var gameStateManager = FindObjectOfType<GameStateManager>();
            if (gameStateManager != null)
            {
                gameStateManager.ShowGameOver(currentScore, currentLevel);
            }
            else
            {
                Debug.LogError("GameStateManager not found in scene!");
            }
        }

        public void AddScore(int points)
        {
            currentScore += points;
        }

        public void CompleteLevel()
        {
            if (challengeModeActive)
                return;

            Debug.Log($"Level {currentLevel} completed with score {currentScore}!");

            // Update player data
            if (playerData != null)
            {
                playerData.currentLevel = currentLevel + 1;
                playerData.totalScore += currentScore;
                if (currentLevel + 1 > playerData.highestLevelReached)
                {
                    playerData.highestLevelReached = currentLevel + 1;
                }
                playerData.SaveData();

                // Update current level from PlayerData
                currentLevel = playerData.currentLevel;
            }
            else
            {
                currentLevel++;
            }

            LoadLevel(currentLevel);

            RefreshGridBoardFromCurrentLevel();

            // Update HUD with PlayerData level
            var hudView = FindObjectOfType<HUDView>();
            if (hudView != null)
            {
                hudView.SetLevel(playerData != null ? playerData.currentLevel : currentLevel);
                hudView.SetLives(currentLives);
                hudView.SetScore(0);
            }
        }

        public void CheckVictory()
        {
            var gridBoard = FindObjectOfType<GridBoard>();
            if (gridBoard != null && gridBoard.GetArrows().Count == 0)
            {
                // All arrows solved - Victory!
                int minutes = (int)(Time.timeSinceLevelLoad / 60f);
                int seconds = (int)(Time.timeSinceLevelLoad % 60f);
                string timeStr = $"{minutes:D2}:{seconds:D2}";

                var gameStateManager = FindObjectOfType<GameStateManager>();
                if (gameStateManager != null)
                {
                    gameStateManager.ShowVictory(currentScore, currentLives, timeStr, challengeModeActive);
                }
                else
                {
                    Debug.LogError("GameStateManager not found in scene!");
                }
            }
        }

        public int GetCurrentLevel() => currentLevel;
        public int GetCurrentLives() => currentLives;
        public int GetCurrentScore() => currentScore;
        public LevelData GetCurrentLevelData() => currentLevelData;

        public void RestartCurrentRun()
        {
            if (challengeModeActive)
            {
                RestartChallengeRun();
                return;
            }

            LoadLevel(currentLevel);
            RefreshGridBoardFromCurrentLevel();

            var hudView = FindObjectOfType<HUDView>();
            if (hudView != null)
            {
                hudView.SetLevel(currentLevel);
                hudView.SetLives(currentLives);
                hudView.SetScore(currentScore);
            }

            var gm = FindObjectOfType<GameManager>();
            if (gm != null)
                gm.ResetSessionTimer();
        }
    }
}
