using System;
using UnityEngine;

namespace ObstacleCourse.Player
{
    public class CutsceneDirector : MonoBehaviour
    {
        private enum CutsceneType { None, Start, Death, Finish }

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerAnimatorDriver _animatorDriver;
        [SerializeField] private float _startDuration = 1.3f;
        [SerializeField] private float _deathDuration = 1.05f;
        [SerializeField] private float _finishDuration = 1.2f;

        private CutsceneType _activeCutscene;
        private float _remainingTime;

        public event Action StartCutsceneCompleted;
        public event Action DeathCutsceneCompleted;
        public event Action FinishCutsceneCompleted;

        private void OnEnable()
        {
            _player.Died += HandlePlayerDied;
        }

        private void OnDisable()
        {
            _player.Died -= HandlePlayerDied;
        }

        private void Update()
        {
            if (_activeCutscene == CutsceneType.None)
            {
                return;
            }

            _remainingTime -= Time.deltaTime;
            if (_remainingTime > 0f)
            {
                return;
            }

            CutsceneType completed = _activeCutscene;
            _activeCutscene = CutsceneType.None;
            _remainingTime = 0f;

            if (completed == CutsceneType.Start)
            {
                if (!_player.IsDead)
                {
                    _player.SetControlEnabled(true);
                }

                StartCutsceneCompleted?.Invoke();
            }
            else if (completed == CutsceneType.Death)
            {
                DeathCutsceneCompleted?.Invoke();
            }
            else if (completed == CutsceneType.Finish)
            {
                FinishCutsceneCompleted?.Invoke();
            }
        }

        public void PlayStartCutscene()
        {
            if (_player.IsDead)
            {
                return;
            }

            StartCutscene(CutsceneType.Start, _startDuration);
            _animatorDriver.PlayWakeUp();
        }

        public void PlayFinishCutscene()
        {
            if (_player.IsDead || _activeCutscene == CutsceneType.Finish)
            {
                return;
            }

            StartCutscene(CutsceneType.Finish, _finishDuration);
            _animatorDriver.PlayVictory();
        }

        private void HandlePlayerDied()
        {
            StartCutscene(CutsceneType.Death, _deathDuration);
            _animatorDriver.PlayDeath();
        }

        private void StartCutscene(CutsceneType type, float duration)
        {
            _activeCutscene = type;
            _remainingTime = duration;
            _player.SetControlEnabled(false);
        }
    }
}
