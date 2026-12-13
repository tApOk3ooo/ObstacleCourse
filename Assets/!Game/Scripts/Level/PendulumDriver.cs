using UnityEngine;

namespace ObstacleCourse.Level
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PendulumDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _pivot;

        [Header("Swing")]
        [SerializeField] private float _targetAmplitude = 60f;
        [SerializeField] private float _pumpAcceleration = 6f;
        [SerializeField] private float _startImpulse = 4f;

        private Rigidbody2D _body;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            _body.AddForce(Vector2.right * (_startImpulse * _body.mass), ForceMode2D.Impulse);
        }

        private void FixedUpdate()
        {
            Vector2 pivotPosition = _pivot.position;
            float length = Vector2.Distance(_body.position, pivotPosition);
            float gravity = Mathf.Abs(Physics2D.gravity.y) * _body.gravityScale;
            float height = _body.position.y - (pivotPosition.y - length);

            Vector2 velocity = _body.linearVelocity;
            float speedSquared = velocity.sqrMagnitude;
            if (speedSquared <= 0.01f)
            {
                return;
            }

            float energy = 0.5f * speedSquared + gravity * height;
            float targetEnergy = gravity * length * (1f - Mathf.Cos(_targetAmplitude * Mathf.Deg2Rad));
            Vector2 velocityDirection = velocity.normalized;

            if (energy < targetEnergy)
            {
                _body.AddForce(velocityDirection * (_pumpAcceleration * _body.mass));
            }
            else if (energy > targetEnergy * 1.05f)
            {
                _body.AddForce(-velocityDirection * (_pumpAcceleration * _body.mass));
            }
        }
    }
}
