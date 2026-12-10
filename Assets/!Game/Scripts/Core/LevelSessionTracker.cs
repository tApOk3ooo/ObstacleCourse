using UnityEngine;

namespace ObstacleCourse.Core
{
    public class LevelSessionTracker : MonoBehaviour
    {
        [SerializeField] private LevelConfigData _levelConfig;
        [SerializeField] private LevelCatalogData _levelCatalog;

        private float _elapsedSeconds;
        private bool _isSessionActive;
        private bool _hasEnded;

        private void Update()
        {
            if (_isSessionActive)
            {
                _elapsedSeconds += Time.deltaTime;
            }
        }

        public void BeginGameplay()
        {
            _elapsedSeconds = 0f;
            _hasEnded = false;
            _isSessionActive = true;
        }

        public void HandlePlayerDied()
        {
            if (!_isSessionActive || _hasEnded)
            {
                return;
            }

            _isSessionActive = false;
            _hasEnded = true;
            GameProgressService.RecordRunDeath(_levelConfig.LevelIndex);
        }

        public void CompleteLevel()
        {
            if (!_isSessionActive || _hasEnded)
            {
                return;
            }

            _isSessionActive = false;
            _hasEnded = true;

            int totalErrors = GameProgressService.GetRunDeaths(_levelConfig.LevelIndex);
            int earnedStars = _levelConfig.CalculateStars(_elapsedSeconds, totalErrors);
            GameProgressService.RecordLevelWin(_levelConfig.LevelIndex, earnedStars, _levelCatalog.Levels.Count);
        }
    }
}
