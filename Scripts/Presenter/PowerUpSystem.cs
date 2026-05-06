using ArrowPuzzle.View;
using ArrowPuzzle.Model;
using ArrowPuzzle.Grid;
using System.Collections.Generic;
using UnityEngine;
using BannerUIManager = ArrowPuzzle.View.UIManager;

namespace ArrowPuzzle.Presenter
{
    public class PowerUpSystem
    {
        private GridBoard gridBoard;

        public PowerUpSystem(GridBoard board)
        {
            gridBoard = board;
        }

        public void ActivateMultipleSolve()
        {
            if (gridBoard == null)
                return;

            var solvableArrowData = gridBoard.GetSolvableArrows();
            var arrowInstances = gridBoard.GetArrowInstances();
            int solvedCount = 0;

            foreach (var arrowData in solvableArrowData)
            {
                // Find the Arrow component that matches this ArrowData
                var arrowComponent = arrowInstances.Find(a => a.arrowData == arrowData);
                if (arrowComponent != null && gridBoard.TryMoveArrow(arrowComponent))
                {
                    arrowData.State = ArrowState.Solved;
                    solvedCount++;
                }
            }


            EffectsManager.Instance.PlayPowerUpEffect();
            Debug.Log($"Power-up: {solvedCount} arrows auto-solved!");
        }

        public void ActivateMultipleSolveWithShrink()
        {
            if (gridBoard == null)
                return;

            var allArrows = gridBoard.GetArrows();
            int solvedCount = 0;

            // Temporarily shrink all arrows by 1 unit
            foreach (var arrow in allArrows)
            {
                arrow.Length = Mathf.Max(1, arrow.Length - 1);
            }

            // Solve all now-solvable arrows
            var solvableArrowData = gridBoard.GetSolvableArrows();
            var arrowInstances = gridBoard.GetArrowInstances();

            foreach (var arrowData in solvableArrowData)
            {
                // Find the Arrow component that matches this ArrowData
                var arrowComponent = arrowInstances.Find(a => a.arrowData == arrowData);
                if (arrowComponent != null && gridBoard.TryMoveArrow(arrowComponent))
                {
                    arrowData.State = ArrowState.Solved;
                    solvedCount++;
                }
            }


            EffectsManager.Instance.PlayPowerUpEffect();
            Debug.Log($"Shrink power-up: {solvedCount} arrows auto-solved!");
        }


    }
}
