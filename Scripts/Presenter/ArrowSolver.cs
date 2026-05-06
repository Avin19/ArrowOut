using ArrowPuzzle.Model;
using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle.Presenter
{
    public class ArrowSolver
    {
        private List<ArrowData> arrows;
        private int gridSize;

        public ArrowSolver(List<ArrowData> arrowList, int size)
        {
            arrows = arrowList;
            gridSize = size;
        }

        /// <summary>
        /// True if this arrow can slide straight along its direction until it leaves the grid,
        /// with no other arrow occupying any cell on that path (excluding <paramref name="arrow"/> itself).
        /// </summary>
        public bool CanArrowExit(ArrowData arrow)
        {
            if (arrow == null || arrow.State != ArrowState.Idle)
                return false;

            Vector2Int direction = GetDirectionVector(arrow.Direction);
            Vector2Int checkPos = new Vector2Int(arrow.X, arrow.Y) + direction;

            while (IsWithinGrid(checkPos))
            {
                if (CellOccupiedByOtherArrow(checkPos, arrow))
                    return false;
                checkPos += direction;
            }

            return true;
        }

        public bool TryMoveArrow(ArrowData arrow)
        {
            if (!CanArrowExit(arrow))
            {
                Debug.Log($"Arrow at ({arrow.X}, {arrow.Y}) cannot exit - path blocked!");
                return false;
            }

            arrow.State = ArrowState.Solved;
            Debug.Log($"Arrow at ({arrow.X}, {arrow.Y}) solved and removed!");
            arrows.Remove(arrow);
            return true;
        }

        public List<ArrowData> GetSolvableArrows()
        {
            var solvable = new List<ArrowData>();
            foreach (var arrow in arrows)
            {
                if (arrow.State == ArrowState.Idle && CanArrowExit(arrow))
                {
                    solvable.Add(arrow);
                }
            }
            return solvable;
        }

        bool CellOccupiedByOtherArrow(Vector2Int pos, ArrowData mover)
        {
            foreach (var a in arrows)
            {
                if (ReferenceEquals(a, mover))
                    continue;
                if (a.X == pos.x && a.Y == pos.y)
                    return true;
            }

            return false;
        }

        bool IsWithinGrid(Vector2Int pos)
        {
            return pos.x >= 0 && pos.x < gridSize && pos.y >= 0 && pos.y < gridSize;
        }

        static Vector2Int GetDirectionVector(ArrowDirection direction)
        {
            switch (direction)
            {
                case ArrowDirection.Up: return Vector2Int.up;
                case ArrowDirection.Down: return Vector2Int.down;
                case ArrowDirection.Left: return Vector2Int.left;
                case ArrowDirection.Right: return Vector2Int.right;
                default: return Vector2Int.zero;
            }
        }
    }
}
