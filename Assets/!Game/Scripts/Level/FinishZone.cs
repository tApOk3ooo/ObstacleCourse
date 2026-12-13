using ObstacleCourse.Player;
using UnityEngine;

namespace ObstacleCourse.Level
{
    [RequireComponent(typeof(Collider2D))]
    public class FinishZone : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LevelFlowController _levelFlowController;

        private bool _isTriggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isTriggered)
            {
                return;
            }

            if (other.TryGetComponent(out PlayerMovement player) && !player.IsDead)
            {
                _isTriggered = true;
                _levelFlowController.TriggerLevelFinish();
            }
        }
    }
}
