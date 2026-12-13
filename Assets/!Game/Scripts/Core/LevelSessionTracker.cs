using System;
using System.Collections.Generic;
using UnityEngine;

namespace ObstacleCourse.Core
{
    public class LevelSessionTracker : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private LevelConfigData _levelConfig;
        [SerializeField] private LevelCatalogData _levelCatalog;

        [Header("Progress Tracking")]
        [SerializeField] private Transform _startPoint;
        [SerializeField] private Transform _finishPoint;
        [SerializeField] private Transform _trackedPlayer;

        private readonly HashSet<int> _collectedAchievementIdentifiers = new HashSet<int>();

        private float _elapsedSeconds;
        private int _lastReportedPercent;
        private bool _isSessionActive;
        private bool _hasEnded;

        public event Action<int> ProgressChanged;
        public event Action<int, int> AchievementCollected;
        public event Action<int> SessionFailed;
        public event Action<int, float, int> LevelCompleted;

        public LevelConfigData LevelConfig => _levelConfig;
        public LevelCatalogData LevelCatalog => _levelCatalog;
        public int CollectedAchievements => _collectedAchievementIdentifiers.Count;
        public int TotalAchievements => _levelConfig.TotalAchievements;
        public int CurrentProgressPercent => Mathf.Max(0, _lastReportedPercent);

        private void Update()
        {
            if (_isSessionActive)
            {
                _elapsedSeconds += Time.deltaTime;
                UpdateProgress();
            }
        }

        public void BeginGameplay()
        {
            _elapsedSeconds = 0f;
            _hasEnded = false;
            _isSessionActive = true;
            _collectedAchievementIdentifiers.Clear();
            _lastReportedPercent = -1;
            UpdateProgress();
        }

        public bool CollectAchievement(int achievementIdentifier)
        {
            if (!_isSessionActive || _hasEnded || !_collectedAchievementIdentifiers.Add(achievementIdentifier))
            {
                return false;
            }

            AchievementCollected?.Invoke(_collectedAchievementIdentifiers.Count, _levelConfig.TotalAchievements);
            return true;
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
            SessionFailed?.Invoke(CurrentProgressPercent);
        }

        public void CompleteLevel()
        {
            if (!_isSessionActive || _hasEnded)
            {
                return;
            }

            _isSessionActive = false;
            _hasEnded = true;
            _lastReportedPercent = 100;
            ProgressChanged?.Invoke(100);

            int totalErrors = GameProgressService.GetRunDeaths(_levelConfig.LevelIndex);
            int earnedStars = _levelConfig.CalculateStars(_elapsedSeconds, totalErrors);
            GameProgressService.RecordLevelWin(_levelConfig.LevelIndex, earnedStars, _levelCatalog.Levels.Count);
            LevelCompleted?.Invoke(earnedStars, _elapsedSeconds, totalErrors);
        }

        private void UpdateProgress()
        {
            int percent = EvaluateProgressPercent();
            if (percent == _lastReportedPercent)
            {
                return;
            }

            _lastReportedPercent = percent;
            ProgressChanged?.Invoke(percent);
        }

        private int EvaluateProgressPercent()
        {
            float startPositionX = _startPoint.position.x;
            float horizontalSpan = _finishPoint.position.x - startPositionX;
            if (Mathf.Approximately(horizontalSpan, 0f))
            {
                return 0;
            }

            float normalizedProgress = Mathf.Clamp01((_trackedPlayer.position.x - startPositionX) / horizontalSpan);
            return Mathf.RoundToInt(normalizedProgress * 100f);
        }
    }
}
