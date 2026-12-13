using UnityEngine;

namespace ObstacleCourse.Level
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class GuillotineTrap : MonoBehaviour
    {
        private enum State
        {
            Waiting,
            Dropping,
            Holding,
            Rising
        }

        [Header("Motion")]
        [SerializeField] private float _dropDistance = 3.2f;
        [SerializeField] private float _dropSpeed = 18f;
        [SerializeField] private float _riseSpeed = 1.8f;

        [Header("Timing")]
        [SerializeField] private float _initialDelay;
        [SerializeField] private float _waitAtTop = 1.4f;
        [SerializeField] private float _holdAtBottom = 0.5f;

        private Rigidbody2D _body;
        private Vector2 _topPosition;
        private Vector2 _bottomPosition;
        private State _state;
        private float _timer;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _topPosition = _body.position;
            _bottomPosition = _topPosition + Vector2.down * _dropDistance;
            _state = State.Waiting;
            _timer = _initialDelay > 0f ? _initialDelay : _waitAtTop;
        }

        private void FixedUpdate()
        {
            switch (_state)
            {
                case State.Waiting:
                    TickTimer(State.Dropping);
                    break;
                case State.Dropping:
                    MoveTowardTarget(_bottomPosition, _dropSpeed, State.Holding, _holdAtBottom);
                    break;
                case State.Holding:
                    TickTimer(State.Rising);
                    break;
                case State.Rising:
                    MoveTowardTarget(_topPosition, _riseSpeed, State.Waiting, _waitAtTop);
                    break;
            }
        }

        private void TickTimer(State nextState)
        {
            _timer -= Time.fixedDeltaTime;
            if (_timer <= 0f)
            {
                _state = nextState;
            }
        }

        private void MoveTowardTarget(Vector2 target, float speed, State nextState, float nextTimer)
        {
            Vector2 nextPosition = Vector2.MoveTowards(_body.position, target, speed * Time.fixedDeltaTime);
            if (Vector2.Distance(nextPosition, target) <= 0.001f)
            {
                _body.MovePosition(target);
                _state = nextState;
                _timer = nextTimer;
                return;
            }

            _body.MovePosition(nextPosition);
        }
    }
}
