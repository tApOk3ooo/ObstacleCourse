using ObstacleCourse.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ObstacleCourse.UI
{
    public class MainMenuView : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private LevelCatalogData _levelCatalog;

        [Header("Menu Controls")]
        [SerializeField] private UnityEngine.UI.Button _startButton;
        [SerializeField] private UnityEngine.UI.Slider _volumeSlider;
        [SerializeField] private TMPro.TextMeshProUGUI _volumeValueText;
        [SerializeField] private LevelCardView[] _levelCards;

        private void Start()
        {
            float initialVolume = GameProgressService.GetVolume();
            _volumeSlider.SetValueWithoutNotify(initialVolume);
            GameProgressService.SetVolume(initialVolume);
            UpdateVolumeText(initialVolume);
            RefreshCards();
        }

        private void OnEnable()
        {
            _startButton.onClick.AddListener(HandleStartClicked);
            _volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);

            for (int cardIndex = 0; cardIndex < _levelCards.Length; cardIndex++)
            {
                _levelCards[cardIndex].LevelSelected += HandleLevelSelected;
            }
        }

        private void OnDisable()
        {
            _startButton.onClick.RemoveListener(HandleStartClicked);
            _volumeSlider.onValueChanged.RemoveListener(HandleVolumeChanged);

            for (int cardIndex = 0; cardIndex < _levelCards.Length; cardIndex++)
            {
                _levelCards[cardIndex].LevelSelected -= HandleLevelSelected;
            }
        }

        private void RefreshCards()
        {
            for (int cardIndex = 0; cardIndex < _levelCards.Length; cardIndex++)
            {
                if (cardIndex >= _levelCatalog.Levels.Count)
                {
                    break;
                }

                LevelConfigData levelConfig = _levelCatalog.GetLevel(cardIndex);
                bool isUnlocked = GameProgressService.IsLevelUnlocked(levelConfig.LevelIndex);
                int bestStars = GameProgressService.GetBestStars(levelConfig.LevelIndex);
                _levelCards[cardIndex].Bind(levelConfig, isUnlocked, bestStars);
            }
        }

        private void HandleStartClicked()
        {
            int highestUnlockedLevel = GameProgressService.GetHighestUnlockedLevel(_levelCatalog.Levels.Count);
            LoadLevel(highestUnlockedLevel);
        }

        private void HandleVolumeChanged(float volume)
        {
            GameProgressService.SetVolume(volume);
            UpdateVolumeText(volume);
        }

        private void UpdateVolumeText(float volume)
        {
            int volumePercent = Mathf.RoundToInt(Mathf.Clamp01(volume) * 100f);
            _volumeValueText.text = volumePercent + "%";
        }

        private void HandleLevelSelected(int levelIndex)
        {
            LoadLevel(levelIndex);
        }

        private void LoadLevel(int levelIndex)
        {
            GameProgressService.ResetRunDeaths(levelIndex);
            SceneManager.LoadScene(_levelCatalog.GetLevel(levelIndex).SceneName);
        }
    }
}
