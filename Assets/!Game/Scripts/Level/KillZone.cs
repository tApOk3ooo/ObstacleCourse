using ObstacleCourse.Player;
using UnityEngine;

namespace ObstacleCourse.Level
{
    public class KillZone : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            TryKill(other);
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryKill(collision.collider);
        }

        private void TryKill(Collider2D target)
        {
            if (target.TryGetComponent(out PlayerMovement player))
            {
                player.Kill();
            }
        }
    }
}
