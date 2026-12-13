using ObstacleCourse.Core;
using ObstacleCourse.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ObstacleCourse.UI
{
    public class GameHudView : MonoBehaviour
    {
        private static readonly Color EarnedStarColor = new Color32(0xE0, 0xB0, 0x10, 255);
        private static readonly Color EmptyStarColor = new Color32(0x45, 0x45, 0x45, 255);

        [Header("Scene References")]
        [SerializeField] private LevelSessionTracker _sessionTracker;
        [SerializeField] private CutsceneDirector _cutsceneDirector;
        [SerializeField] private string _mainMenuSceneName = "MainMenu_Scene";

        [Header("HUD")]
        [SerializeField] private UnityEngine.UI.Image _progressFillImage;
        [SerializeField] private TMPro.TextMeshProUGUI _progressText;
        [SerializeField] private TMPro.TextMeshProUGUI _achievementsText;
        [SerializeField] private UnityEngine.UI.Button _hudMenuButton;

        [Header("Lose Screen")]
        [SerializeField] private GameObject _losePanel;
        [SerializeField] private TMPro.TextMeshProUGUI _loseProgressText;
        [SerializeField] private UnityEngine.UI.Button _loseRestartButton;
        [SerializeField] private UnityEngine.UI.Button _loseMenuButton;

        [Header("Win Screen")]
        [SerializeField] private GameObject _winPanel;
        [SerializeField] private UnityEngine.UI.Image[] _winStarImages;
        [SerializeField] private TMPro.TextMeshProUGUI _winStatsText;
        [SerializeField] private UnityEngine.UI.Button _winNextButton;
        [SerializeField] private UnityEngine.UI.Button _winRestartButton;
        [SerializeField] private UnityEngine.UI.Button _winMenuButton;

        private int _lastFailedPercent;
        private int _lastEarnedStars;
        private float _lastElapsedSeconds;
        private int _lastTotalErrors;

        private void Awake()
        {
            _losePanel.SetActive(false);
            _winPanel.SetActive(false);
            _progressFillImage.fillAmount = 0f;
            _progressText.text = "0%";
            _achievementsText.text = "0 / " + _sessionTracker.TotalAchievements;
        }

        private void OnEnable()
        {
            _sessionTracker.ProgressChanged += HandleProgressChanged;
            _sessionTracker.AchievementCollected += HandleAchievementCollected;
            _sessionTracker.SessionFailed += HandleSessionFailed;
            _sessionTracker.LevelCompleted += HandleLevelCompleted;
            _cutsceneDirector.DeathCutsceneCompleted += HandleDeathCutsceneCompleted;
            _cutsceneDirector.FinishCutsceneCompleted += HandleFinishCutsceneCompleted;
            _hudMenuButton.onClick.AddListener(HandleMainMenuClicked);
            _loseRestartButton.onClick.AddListener(HandleRestartClicked);
            _loseMenuButton.onClick.AddListener(HandleMainMenuClicked);
            _winNextButton.onClick.AddListener(HandleNextLevelClicked);
            _winRestartButton.onClick.AddListener(HandleRestartClicked);
            _winMenuButton.onClick.AddListener(HandleMainMenuClicked);
        }

        private void OnDisable()
        {
            _sessionTracker.ProgressChanged -= HandleProgressChanged;
            _sessionTracker.AchievementCollected -= HandleAchievementCollected;
            _sessionTracker.SessionFailed -= HandleSessionFailed;
            _sessionTracker.LevelCompleted -= HandleLevelCompleted;
            _cutsceneDirector.DeathCutsceneCompleted -= HandleDeathCutsceneCompleted;
            _cutsceneDirector.FinishCutsceneCompleted -= HandleFinishCutsceneCompleted;
            _hudMenuButton.onClick.RemoveListener(HandleMainMenuClicked);
            _loseRestartButton.onClick.RemoveListener(HandleRestartClicked);
            _loseMenuButton.onClick.RemoveListener(HandleMainMenuClicked);
            _winNextButton.onClick.RemoveListener(HandleNextLevelClicked);
            _winRestartButton.onClick.RemoveListener(HandleRestartClicked);
            _winMenuButton.onClick.RemoveListener(HandleMainMenuClicked);
        }

        private void HandleProgressChanged(int percent)
        {
            _progressFillImage.fillAmount = percent / 100f;
            _progressText.text = percent + "%";
        }

        private void HandleAchievementCollected(int collectedCount, int totalCount)
        {
            _achievementsText.text = collectedCount + " / " + totalCount;
        }

        private void HandleSessionFailed(int percent)
        {
            _lastFailedPercent = percent;
        }

        private void HandleLevelCompleted(int earnedStars, float elapsedSeconds, int totalErrors)
        {
            _lastEarnedStars = earnedStars;
            _lastElapsedSeconds = elapsedSeconds;
            _lastTotalErrors = totalErrors;
        }

        private void HandleDeathCutsceneCompleted()
        {
            _loseProgressText.text = "Progress: " + _lastFailedPercent + "%";
            _losePanel.SetActive(true);
        }

        private void HandleFinishCutsceneCompleted()
        {
            for (int starIndex = 0; starIndex < _winStarImages.Length; starIndex++)
            {
                _winStarImages[starIndex].color = starIndex < _lastEarnedStars ? EarnedStarColor : EmptyStarColor;
            }

            int totalSeconds = Mathf.FloorToInt(_lastElapsedSeconds);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            _winStatsText.text = $"Time: {minutes:00}:{seconds:00}   |   Errors: {_lastTotalErrors}   |   Secrets: {_sessionTracker.CollectedAchievements} / {_sessionTracker.TotalAchievements}";
            _winNextButton.gameObject.SetActive(_sessionTracker.LevelCatalog.HasNextLevel(_sessionTracker.LevelConfig.LevelIndex));
            _winPanel.SetActive(true);
        }

        private void HandleRestartClicked()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void HandleMainMenuClicked()
        {
            SceneManager.LoadScene(_mainMenuSceneName);
        }

        private void HandleNextLevelClicked()
        {
            LevelConfigData nextLevel = _sessionTracker.LevelCatalog.GetLevel(_sessionTracker.LevelConfig.LevelIndex + 1);
            GameProgressService.ResetRunDeaths(nextLevel.LevelIndex);
            SceneManager.LoadScene(nextLevel.SceneName);
        }
    }
}
