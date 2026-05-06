using UnityEngine;

namespace ArrowPuzzle.Bootstrap
{
    /// <summary>
    /// Short-lived session flags passed between scenes via PlayerPrefs (consumed on load).
    /// </summary>
    public static class GameSession
    {
        const string PendingChallengeGridKey = "PendingChallengeGridSize";

        public const int DefaultChallengeGridSize = 15;

        /// <summary>
        /// Call from main menu before loading MainScene. Uses a 15×15 grid by default.
        /// </summary>
        public static void QueueChallengeMode(int gridSize = DefaultChallengeGridSize)
        {
            PlayerPrefs.SetInt(PendingChallengeGridKey, Mathf.Clamp(gridSize, 8, 25));
            PlayerPrefs.Save();
        }

        internal static bool TryConsumeChallenge(out int gridSize)
        {
            if (!PlayerPrefs.HasKey(PendingChallengeGridKey))
            {
                gridSize = 0;
                return false;
            }

            gridSize = PlayerPrefs.GetInt(PendingChallengeGridKey, DefaultChallengeGridSize);
            PlayerPrefs.DeleteKey(PendingChallengeGridKey);
            PlayerPrefs.Save();
            return true;
        }
    }
}
