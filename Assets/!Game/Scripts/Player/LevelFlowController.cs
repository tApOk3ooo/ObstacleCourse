using ObstacleCourse.Core;
using UnityEngine;

namespace ObstacleCourse.Player
{
    public class LevelFlowController : MonoBehaviour
    {
        [SerializeField] private CutsceneDirector _cutsceneDirector;
        [SerializeField] private LevelSessionTracker _sessionTracker;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private AudioPlayer _audioPlayer;

        private bool _finishTriggered;

        private void OnEnable()
        {
            _cutsceneDirector.StartCutsceneCompleted += HandleStartCutsceneCompleted;
            _player.Died += HandlePlayerDied;
        }

        private void OnDisable()
        {
            _cutsceneDirector.StartCutsceneCompleted -= HandleStartCutsceneCompleted;
            _player.Died -= HandlePlayerDied;
        }

        private void Start()
        {
            _finishTriggered = false;
            _cutsceneDirector.PlayStartCutscene();
        }

        public void TriggerLevelFinish()
        {
            if (_finishTriggered || _player.IsDead)
            {
                return;
            }

            _finishTriggered = true;
            _audioPlayer.PlayAudioByIndex(AudioIndex.Win);
            _sessionTracker.CompleteLevel();
            _cutsceneDirector.PlayFinishCutscene();
        }

        private void HandleStartCutsceneCompleted()
        {
            _sessionTracker.BeginGameplay();
        }

        private void HandlePlayerDied()
        {
            _sessionTracker.HandlePlayerDied();
        }
    }
}
