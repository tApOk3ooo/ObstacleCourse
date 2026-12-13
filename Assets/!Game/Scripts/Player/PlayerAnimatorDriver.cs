using UnityEngine;

namespace ObstacleCourse.Player
{
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerAnimatorDriver : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int IsPushingHash = Animator.StringToHash("IsPushing");
        private static readonly int WakeUpHash = Animator.StringToHash("WakeUp");
        private static readonly int DieHash = Animator.StringToHash("Die");
        private static readonly int VictoryHash = Animator.StringToHash("Victory");

        [SerializeField] private Animator _animator;

        private PlayerMovement _movement;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
        }

        private void Update()
        {
            _animator.SetFloat(SpeedHash, _movement.HorizontalSpeed);
            _animator.SetBool(IsGroundedHash, _movement.IsGrounded);
            _animator.SetBool(IsPushingHash, _movement.IsPushing);
        }

        public void PlayWakeUp()
        {
            _animator.ResetTrigger(DieHash);
            _animator.ResetTrigger(VictoryHash);
            _animator.SetTrigger(WakeUpHash);
        }

        public void PlayDeath()
        {
            _animator.ResetTrigger(WakeUpHash);
            _animator.ResetTrigger(VictoryHash);
            _animator.SetTrigger(DieHash);
        }

        public void PlayVictory()
        {
            _animator.ResetTrigger(WakeUpHash);
            _animator.SetTrigger(VictoryHash);
        }
    }
}
