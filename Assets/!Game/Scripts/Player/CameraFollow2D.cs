using UnityEngine;

namespace ObstacleCourse.Player
{
    [RequireComponent(typeof(Camera))]
    public class CameraFollow2D : MonoBehaviour
    {
        private const float CameraZ = -10f;

        [SerializeField] private Transform _target;
        [SerializeField] private Vector2 _offset = new Vector2(1.4f, 1.1f);
        [SerializeField] private float _smoothTime = 0.16f;
        [SerializeField] private Vector2 _minBounds = new Vector2(-4f, -3f);
        [SerializeField] private Vector2 _maxBounds = new Vector2(190f, 25f);

        private Camera _camera;
        private Vector3 _currentVelocity;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Start()
        {
            SnapToTarget();
        }

        private void LateUpdate()
        {
            Vector3 smoothed = Vector3.SmoothDamp(transform.position, CalculateClampedTargetPosition(), ref _currentVelocity, _smoothTime);
            smoothed.z = CameraZ;
            transform.position = smoothed;
        }

        private void SnapToTarget()
        {
            _currentVelocity = Vector3.zero;
            transform.position = CalculateClampedTargetPosition();
        }

        private Vector3 CalculateClampedTargetPosition()
        {
            Vector3 desired = _target.position + (Vector3)_offset;
            float halfHeight = _camera.orthographicSize;
            float halfWidth = halfHeight * _camera.aspect;

            return new Vector3(
                ClampAxis(desired.x, _minBounds.x, _maxBounds.x, halfWidth),
                ClampAxis(desired.y, _minBounds.y, _maxBounds.y, halfHeight),
                CameraZ);
        }

        private static float ClampAxis(float value, float min, float max, float halfExtent)
        {
            float clampedMin = min + halfExtent;
            float clampedMax = max - halfExtent;
            return clampedMin <= clampedMax ? Mathf.Clamp(value, clampedMin, clampedMax) : (min + max) * 0.5f;
        }
    }
}
