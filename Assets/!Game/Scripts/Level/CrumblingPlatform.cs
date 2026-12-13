using UnityEngine;

namespace ObstacleCourse.Level
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class CrumblingPlatform : MonoBehaviour
    {
        private enum State
        {
            Idle,
            Shaking,
            Fallen
        }

        [Header("References")]
        [SerializeField] private Transform _visual;

        [Header("Timing")]
        [SerializeField] private float _shakeDuration = 0.6f;
        [SerializeField] private float _shakeAmplitude = 0.06f;
        [SerializeField] private float _respawnDelay = 3.5f;

        private Rigidbody2D _body;
        private Collider2D _collider;
        private State _state;
        private float _timer;
        private Vector2 _startPosition;
        private float _startRotation;
        private Vector3 _visualStartLocalPosition;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            _startPosition = _body.position;
            _startRotation = _body.rotation;
            _visualStartLocalPosition = _visual.localPosition;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_state != State.Idle)
            {
                return;
            }

            if (collision.rigidbody == null || collision.rigidbody.bodyType != RigidbodyType2D.Dynamic)
            {
                return;
            }

            if (collision.rigidbody.position.y <= _collider.bounds.center.y)
            {
                return;
            }

            _state = State.Shaking;
            _timer = _shakeDuration;
        }

        private void Update()
        {
            switch (_state)
            {
                case State.Shaking:
                    _timer -= Time.deltaTime;
                    if (_timer > 0f)
                    {
                        Vector2 offset = Random.insideUnitCircle * _shakeAmplitude;
                        _visual.localPosition = _visualStartLocalPosition + new Vector3(offset.x, offset.y, 0f);
                    }
                    else
                    {
                        _visual.localPosition = _visualStartLocalPosition;
                        _body.bodyType = RigidbodyType2D.Dynamic;
                        _state = State.Fallen;
                        _timer = _respawnDelay;
                    }
                    break;

                case State.Fallen:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        _body.bodyType = RigidbodyType2D.Kinematic;
                        _body.linearVelocity = Vector2.zero;
                        _body.angularVelocity = 0f;
                        _body.position = _startPosition;
                        _body.rotation = _startRotation;
                        transform.SetPositionAndRotation(new Vector3(_startPosition.x, _startPosition.y, transform.position.z), Quaternion.Euler(0f, 0f, _startRotation));
                        _visual.localPosition = _visualStartLocalPosition;
                        _state = State.Idle;
                    }
                    break;
            }
        }
    }
}
