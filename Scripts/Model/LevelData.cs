using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle.Model
{
    [System.Serializable]
    public class LevelData
    {
        public int levelNumber;
        public int gridSize;
        public float arrowDensity;
        public int lives;
        public int targetScore;
        public List<ArrowData> arrowLayout;

        public LevelData(int level, int size, float density, int livesCount)
        {
            levelNumber = level;
            gridSize = size;
            arrowDensity = density;
            lives = livesCount;
            targetScore = level * 100;
            arrowLayout = new List<ArrowData>();
        }
    }

    [CreateAssetMenu(fileName = "LevelDataAsset", menuName = "Arrow Puzzle/Level Data")]
    public class LevelDataAsset : ScriptableObject
    {
        public List<LevelData> levels = new List<LevelData>();

        public LevelData GetLevel(int levelNumber)
        {
            return levels.Find(l => l.levelNumber == levelNumber);
        }
    }
}
