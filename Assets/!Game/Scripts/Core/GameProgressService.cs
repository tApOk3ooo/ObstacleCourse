using UnityEngine;

namespace ObstacleCourse.Core
{
    public static class GameProgressService
    {
        private const string UnlockedLevelKey = "OC_UnlockedLevel";
        private const string BestStarsKeyPrefix = "OC_BestStars_";
        private const string RunDeathsKeyPrefix = "OC_RunDeaths_";
        private const string MasterVolumeKey = "OC_MasterVolume";
        private const float DefaultVolume = 0.7f;

        public static int GetBestStars(int levelIndex)
        {
            return Mathf.Clamp(PlayerPrefs.GetInt(BestStarsKeyPrefix + levelIndex, 0), 0, 3);
        }

        public static void RecordLevelWin(int levelIndex, int earnedStars, int totalLevels)
        {
            int bestStars = Mathf.Max(GetBestStars(levelIndex), Mathf.Clamp(earnedStars, 1, 3));
            PlayerPrefs.SetInt(BestStarsKeyPrefix + levelIndex, bestStars);

            int maxLevelIndex = totalLevels > 0 ? totalLevels - 1 : levelIndex + 1;
            int nextUnlockIndex = Mathf.Min(levelIndex + 1, maxLevelIndex);
            if (nextUnlockIndex > PlayerPrefs.GetInt(UnlockedLevelKey, 0))
            {
                PlayerPrefs.SetInt(UnlockedLevelKey, nextUnlockIndex);
            }

            PlayerPrefs.DeleteKey(RunDeathsKeyPrefix + levelIndex);
            PlayerPrefs.Save();
        }

        public static void RecordRunDeath(int levelIndex)
        {
            PlayerPrefs.SetInt(RunDeathsKeyPrefix + levelIndex, GetRunDeaths(levelIndex) + 1);
            PlayerPrefs.Save();
        }

        public static int GetRunDeaths(int levelIndex)
        {
            return Mathf.Max(0, PlayerPrefs.GetInt(RunDeathsKeyPrefix + levelIndex, 0));
        }

        public static float GetVolume()
        {
            return Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, DefaultVolume));
        }
    }
}
