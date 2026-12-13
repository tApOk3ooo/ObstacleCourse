using UnityEngine;

namespace ObstacleCourse.Level
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class MechanicalGate : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PressurePlate _plate;

        [Header("Motion")]
        [SerializeField] private Vector2 _openOffset = new Vector2(0f, 4f);
        [SerializeField] private float _speed = 3f;
        [SerializeField] private bool _staysOpen = true;

        private Rigidbody2D _body;
        private Vector2 _closedPosition;
        private Vector2 _openPosition;
        private bool _isOpen;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _closedPosition = _body.position;
            _openPosition = _closedPosition + _openOffset;
        }

        private void OnEnable()
        {
            _plate.Activated += HandleActivated;
            _plate.Deactivated += HandleDeactivated;
        }

        private void OnDisable()
        {
            _plate.Activated -= HandleActivated;
            _plate.Deactivated -= HandleDeactivated;
        }

        private void FixedUpdate()
        {
            _body.MovePosition(Vector2.MoveTowards(_body.position, _isOpen ? _openPosition : _closedPosition, _speed * Time.fixedDeltaTime));
        }

        private void HandleActivated()
        {
            _isOpen = true;
        }

        private void HandleDeactivated()
        {
            if (!_staysOpen)
            {
                _isOpen = false;
            }
        }
    }
}
