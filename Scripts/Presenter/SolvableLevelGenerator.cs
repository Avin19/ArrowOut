using ArrowPuzzle.Model;
using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle.Presenter
{
    public class SolvableLevelGenerator
    {
        public static MapData GenerateSolvableLevel(int gridSize, int arrowCount, int maxLength = 3)
        {
            MapData mapData = new MapData(gridSize);
            HashSet<(int, int)> usedPositions = new HashSet<(int, int)>();

            // Generate arrows that are guaranteed to be solvable
            for (int i = 0; i < arrowCount; i++)
            {
                ArrowData arrow = GenerateSolvableArrow(gridSize, maxLength, usedPositions);
                if (arrow != null)
                {
                    mapData.Arrows.Add(arrow);
                    usedPositions.Add((arrow.X, arrow.Y));
                }
            }

            return mapData;
        }

        static ArrowData GenerateSolvableArrow(int gridSize, int maxLength, HashSet<(int, int)> usedPositions)
        {
            int attempts = 0;
            while (attempts < 50)
            {
                int x = Random.Range(0, gridSize);
                int y = Random.Range(0, gridSize);

                // Skip if position already used
                if (usedPositions.Contains((x, y)))
                {
                    attempts++;
                    continue;
                }

                ArrowDirection direction = (ArrowDirection)Random.Range(0, 4);
                int length = Random.Range(1, maxLength + 1);

                if (CanArrowExitFullRay(x, y, direction, gridSize, usedPositions))
                {
                    return new ArrowData(direction, x, y, length);
                }

                attempts++;
            }

            return null;
        }

        /// <summary>Every in-grid cell along the ray from (x,y) until the edge must be empty.</summary>
        static bool CanArrowExitFullRay(int x, int y, ArrowDirection direction, int gridSize, HashSet<(int, int)> usedPositions)
        {
            Vector2Int dir = GetDirectionVector(direction);
            Vector2Int checkPos = new Vector2Int(x, y) + dir;

            while (IsWithinGrid(checkPos, gridSize))
            {
                if (usedPositions.Contains((checkPos.x, checkPos.y)))
                    return false;
                checkPos += dir;
            }

            return true;
        }

        static bool IsWithinGrid(Vector2Int pos, int gridSize)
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
