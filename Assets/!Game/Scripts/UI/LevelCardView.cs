using System;
using ObstacleCourse.Core;
using UnityEngine;

namespace ObstacleCourse.UI
{
    public class LevelCardView : MonoBehaviour
    {
        private static readonly Color UnlockedCardColor = new Color32(0x33, 0x33, 0x33, 255);
        private static readonly Color LockedCardColor = new Color32(0x26, 0x26, 0x26, 255);
        private static readonly Color UnlockedStatusColor = new Color32(0xE0, 0xB0, 0x10, 255);
        private static readonly Color LockedStatusColor = new Color32(0x7A, 0x7A, 0x7A, 255);
        private static readonly Color EarnedStarColor = new Color32(0xE0, 0xB0, 0x10, 255);
        private static readonly Color EmptyStarColor = new Color32(0x45, 0x45, 0x45, 255);

        [Header("Card Elements")]
        [SerializeField] private UnityEngine.UI.Button _selectButton;
        [SerializeField] private UnityEngine.UI.Image _cardBackground;
        [SerializeField] private TMPro.TextMeshProUGUI _titleText;
        [SerializeField] private TMPro.TextMeshProUGUI _statusText;
        [SerializeField] private UnityEngine.UI.Image[] _starImages;

        private int _levelIndex;

        public event Action<int> LevelSelected;

        private void Awake()
        {
            _selectButton.onClick.AddListener(HandleSelectClicked);
        }

        private void OnDestroy()
        {
            _selectButton.onClick.RemoveListener(HandleSelectClicked);
        }

        public void Bind(LevelConfigData levelConfig, bool isUnlocked, int bestStars)
        {
            _levelIndex = levelConfig.LevelIndex;
            _titleText.text = levelConfig.DisplayTitle;
            _selectButton.interactable = isUnlocked;
            _cardBackground.color = isUnlocked ? UnlockedCardColor : LockedCardColor;
            _statusText.text = isUnlocked ? "PLAY" : "LOCKED";
            _statusText.color = isUnlocked ? UnlockedStatusColor : LockedStatusColor;

            for (int starIndex = 0; starIndex < _starImages.Length; starIndex++)
            {
                _starImages[starIndex].color = starIndex < bestStars ? EarnedStarColor : EmptyStarColor;
            }
        }

        private void HandleSelectClicked()
        {
            LevelSelected?.Invoke(_levelIndex);
        }
    }
}
