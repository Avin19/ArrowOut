using UnityEngine;
using ArrowPuzzle.Grid;
using ArrowPuzzle.View;
using ArrowPuzzle.Presenter;
using ArrowPuzzle.Model;
using System.Collections;
using BannerUIManager = ArrowPuzzle.View.UIManager;

namespace ArrowPuzzle.Bootstrap
{
    public class GameManager : MonoBehaviour
    {
        public GridBoard gridBoard;
        public HUDView hudView;
        public LevelManager levelManager;

        private GamePresenter gamePresenter;
        private float gameTimer;
        private PlayerData playerData;

        void Start()
        {
            AdMobManager.Instance?.HideNativeAdvanced();

            if (gridBoard == null)
                gridBoard = FindObjectOfType<GridBoard>();
            if (hudView == null)
                hudView = FindObjectOfType<HUDView>();
            if (levelManager == null)
                levelManager = FindObjectOfType<LevelManager>();

            // Load player data
            playerData = new PlayerData();
            playerData.LoadData();

            if (hudView != null && levelManager != null)
            {
                if (levelManager.IsChallengeRun && levelManager.GetCurrentLevelData() != null)
                {
                    int g = levelManager.GetCurrentLevelData().gridSize;
                    hudView.SetLevelCaption($"Challenge · {g}×{g}");
                }
                else
                {
                    hudView.SetLevel(playerData.currentLevel);
                }

                hudView.SetLives(levelManager.GetCurrentLives());
                hudView.SetScore(0);
                hudView.ResetPressed += HandleResetPressed;
                hudView.HintPressed += HandleHintPressed;
                hudView.UndoPressed += HandleUndoPressed;
            }

            gameTimer = 0f;
            RefreshUndoState();
        }

        void OnDestroy()
        {
            if (hudView != null)
            {
                hudView.ResetPressed -= HandleResetPressed;
                hudView.HintPressed -= HandleHintPressed;
                hudView.UndoPressed -= HandleUndoPressed;
            }
        }

        /// <summary>
        /// Resets the HUD timer after restarting challenge mode from the victory panel.
        /// </summary>
        public void ResetSessionTimer()
        {
            gameTimer = 0f;
        }

        void Update()
        {
            gameTimer += Time.deltaTime;
            if (hudView != null)
            {
                int minutes = (int)(gameTimer / 60f);
                int seconds = (int)(gameTimer % 60f);
                hudView.SetTimer($"{minutes:D2}:{seconds:D2}");
            }

            RefreshUndoState();
        }

        void HandleResetPressed()
        {
            if (levelManager != null)
                levelManager.RestartCurrentRun();
        }

        void HandleHintPressed()
        {
            if (gridBoard == null)
                return;

            bool shown = gridBoard.ShowHint();
            if (!shown)
            {
                BannerUIManager.Instance?.ShowMessageBanner("No hint available.");
            }
        }

        void HandleUndoPressed()
        {
            if (gridBoard == null)
                return;

            bool undone = gridBoard.TryUndoLastMove();
            if (!undone)
            {
                BannerUIManager.Instance?.ShowMessageBanner("Nothing to undo.");
            }
        }

        void RefreshUndoState()
        {
            if (hudView == null || gridBoard == null)
                return;

            hudView.SetUndoEnabled(gridBoard.CanUndo);
        }
    }
}
