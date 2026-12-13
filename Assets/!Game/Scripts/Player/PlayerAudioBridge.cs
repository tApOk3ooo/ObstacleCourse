using ObstacleCourse.Core;
using UnityEngine;

namespace ObstacleCourse.Player
{
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerAudioBridge : MonoBehaviour
    {
        private const float PushSoundInterval = 0.42f;

        [SerializeField] private AudioPlayer _audioPlayer;

        private PlayerMovement _movement;
        private float _nextPushSoundTime;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
        }

        private void OnEnable()
        {
            _movement.Jumped += HandleJumped;
            _movement.Landed += HandleLanded;
            _movement.Died += HandleDied;
            _movement.OnPushing += HandleOnPushing;
        }

        private void OnDisable()
        {
            _movement.Jumped -= HandleJumped;
            _movement.Landed -= HandleLanded;
            _movement.Died -= HandleDied;
            _movement.OnPushing -= HandleOnPushing;
        }

        private void HandleJumped()
        {
            _audioPlayer.PlayAudioByIndex(AudioIndex.Jump);
        }

        private void HandleLanded()
        {
            _audioPlayer.PlayAudioByIndex(AudioIndex.Land);
        }

        private void HandleDied()
        {
            _audioPlayer.PlayAudioByIndex(AudioIndex.Death);
        }

        private void HandleOnPushing()
        {
            if (Time.time < _nextPushSoundTime)
            {
                return;
            }

            _nextPushSoundTime = Time.time + PushSoundInterval;
            _audioPlayer.PlayAudioByIndex(AudioIndex.Push);
        }
    }
}
