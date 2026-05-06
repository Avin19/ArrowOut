using UnityEngine;

namespace ArrowPuzzle.Model
{
    public class PlayerData
    {
        public int currentLevel = 1;
        public int highestLevelReached = 1;
        public int totalScore = 0;

        private const string CURRENT_LEVEL_KEY = "PlayerCurrentLevel";
        private const string HIGHEST_LEVEL_KEY = "PlayerHighestLevel";
        private const string TOTAL_SCORE_KEY = "PlayerTotalScore";

        public void SaveData()
        {
            PlayerPrefs.SetInt(CURRENT_LEVEL_KEY, currentLevel);
            PlayerPrefs.SetInt(HIGHEST_LEVEL_KEY, highestLevelReached);
            PlayerPrefs.SetInt(TOTAL_SCORE_KEY, totalScore);
            PlayerPrefs.Save();
        }

        public void LoadData()
        {
            currentLevel = PlayerPrefs.GetInt(CURRENT_LEVEL_KEY, 1);
            highestLevelReached = PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 1);
            totalScore = PlayerPrefs.GetInt(TOTAL_SCORE_KEY, 0);
        }

        public void CompleteLevel()
        {
            currentLevel++;
            if (currentLevel > highestLevelReached)
            {
                highestLevelReached = currentLevel;
            }
            SaveData();
        }

        public void ResetProgress()
        {
            currentLevel = 1;
            highestLevelReached = 1;
            totalScore = 0;
            SaveData();
        }
    }
}
