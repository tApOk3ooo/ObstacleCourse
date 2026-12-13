using UnityEngine;

namespace ObstacleCourse.Core
{
    [CreateAssetMenu(fileName = "LevelConfig_Data", menuName = "ObstacleCourse/Level Config Data")]
    public class LevelConfigData : ScriptableObject
    {
        [SerializeField] private int _levelIndex;
        [SerializeField] private string _displayTitle;
        [SerializeField] private string _sceneName;
        [SerializeField] private float _threeStarTimeSeconds = 120f;
        [SerializeField] private float _twoStarTimeSeconds = 180f;
        [SerializeField] private int _totalAchievements;

        public int LevelIndex => _levelIndex;
        public string DisplayTitle => _displayTitle;
        public string SceneName => _sceneName;
        public int TotalAchievements => _totalAchievements;

        public int CalculateStars(float elapsedSeconds, int runErrors)
        {
            if (runErrors == 0 && elapsedSeconds <= _threeStarTimeSeconds)
            {
                return 3;
            }

            if (runErrors == 0 || (runErrors <= 1 && elapsedSeconds <= _twoStarTimeSeconds))
            {
                return 2;
            }

            return 1;
        }
    }
}
