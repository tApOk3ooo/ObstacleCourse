using ObstacleCourse.Core;
using ObstacleCourse.Player;
using UnityEngine;

namespace ObstacleCourse.Level
{
    [RequireComponent(typeof(Collider2D))]
    public class AchievementPickup : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private int _achievementIdentifier;

        [Header("References")]
        [SerializeField] private LevelSessionTracker _sessionTracker;
        [SerializeField] private AudioPlayer _audioPlayer;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerMovement player) && !player.IsDead && _sessionTracker.CollectAchievement(_achievementIdentifier))
            {
                _audioPlayer.PlayAudioByIndex(AudioIndex.Achievement);
                gameObject.SetActive(false);
            }
        }
    }
}
