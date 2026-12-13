using UnityEngine;

namespace ObstacleCourse.Level
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovingPlatform : MonoBehaviour
    {
        [Header("Motion")]
        [SerializeField] private Vector2 _localOffset = new Vector2(6f, 0f);
        [SerializeField] private float _travelTime = 3f;
        [SerializeField] private float _pauseTime = 0.6f;
        [SerializeField] private float _phaseOffset;

        private Rigidbody2D _body;
        private Vector2 _startPosition;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _startPosition = _body.position;
        }

        private void FixedUpdate()
        {
            float cycleDuration = 2f * (_travelTime + _pauseTime);
            if (cycleDuration <= 0f)
            {
                _body.linearVelocity = Vector2.zero;
                return;
            }

            float elapsed = Mathf.Repeat(Time.time + _phaseOffset, cycleDuration);
            float normalizedTime;

            if (elapsed < _travelTime)
            {
                normalizedTime = _travelTime > 0f ? elapsed / _travelTime : 1f;
            }
            else if (elapsed < _travelTime + _pauseTime)
            {
                normalizedTime = 1f;
            }
            else if (elapsed < 2f * _travelTime + _pauseTime)
            {
                normalizedTime = _travelTime > 0f ? 1f - (elapsed - _travelTime - _pauseTime) / _travelTime : 0f;
            }
            else
            {
                normalizedTime = 0f;
            }

            Vector2 target = _startPosition + _localOffset * Mathf.SmoothStep(0f, 1f, normalizedTime);
            _body.linearVelocity = (target - _body.position) / Time.fixedDeltaTime;
        }
    }
}
