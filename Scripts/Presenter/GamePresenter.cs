using ArrowPuzzle.Model;
using ArrowPuzzle.View;
using ArrowPuzzle.Grid;
using System.Collections.Generic;

namespace ArrowPuzzle.Presenter
{
    public class GamePresenter
    {
        private GridBoard gridBoard;
        private PowerUpSystem powerUpSystem;
        private HUDView hudView;
        private int score;
        private float timer;
        public GamePresenter(GridBoard board, HUDView view)
        {
            gridBoard = board;
            powerUpSystem = new PowerUpSystem(board);
            hudView = view;
            score = 0;
            timer = 0f;
        }
        public void OnArrowSolved(ArrowData arrow)
        {
            score += 10;
            hudView.SetScore(score);
        }
        public void OnPowerUpCollected(PowerUpType type)
        {
            if (type == PowerUpType.MultipleSolve)
            {
                powerUpSystem.ActivateMultipleSolve();
            }
        }
        public void UpdateTimer(float deltaTime)
        {
            timer += deltaTime;
            hudView.SetTimer(timer.ToString("F2"));
        }
    }
}
