using System.Collections.Generic;
using ObstacleCourse.Player;
using UnityEngine;

namespace ObstacleCourse.Level
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class WaterArea : MonoBehaviour
    {
        [Header("Buoyancy & Drag")]
        [SerializeField] private float _density = 2f;
        [SerializeField] private float _linearDrag = 3f;
        [SerializeField] private float _angularDrag = 1.5f;

        [Header("Hazard & Audio")]
        [SerializeField] private float _drownFraction = 0.65f;
        [SerializeField] private float _splashSpeed = 2f;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _splashClip;

        private readonly List<Collider2D> _trackedColliders = new List<Collider2D>();

        private BoxCollider2D _zoneCollider;
        private float _surfaceY;
        private PlayerMovement _cachedPlayer;
        private Collider2D _cachedPlayerCollider;

        private void Awake()
        {
            _zoneCollider = GetComponent<BoxCollider2D>();
            _surfaceY = _zoneCollider.bounds.max.y;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            Rigidbody2D body = other.attachedRigidbody;
            if (body == null)
            {
                return;
            }

            if (!_trackedColliders.Contains(other))
            {
                _trackedColliders.Add(other);
            }

            if (other.TryGetComponent(out PlayerMovement player))
            {
                _cachedPlayer = player;
                _cachedPlayerCollider = other;
            }

            if (Mathf.Abs(body.linearVelocity.y) > _splashSpeed)
            {
                _audioSource.PlayOneShot(_splashClip);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            _trackedColliders.Remove(other);
            if (other == _cachedPlayerCollider)
            {
                _cachedPlayer = null;
                _cachedPlayerCollider = null;
            }
        }

        private void FixedUpdate()
        {
            float gravityMagnitude = Mathf.Abs(Physics2D.gravity.y);

            for (int i = _trackedColliders.Count - 1; i >= 0; i--)
            {
                Collider2D trackedCollider = _trackedColliders[i];
                if (trackedCollider == null)
                {
                    _trackedColliders.RemoveAt(i);
                    continue;
                }

                Rigidbody2D body = trackedCollider.attachedRigidbody;
                if (body == null)
                {
                    _trackedColliders.RemoveAt(i);
                    continue;
                }

                Bounds bounds = trackedCollider.bounds;
                float fraction = Mathf.Clamp01((_surfaceY - bounds.min.y) / bounds.size.y);
                if (fraction <= 0f)
                {
                    continue;
                }

                float shapeFactor = trackedCollider is CircleCollider2D ? Mathf.PI * 0.25f : 1f;
                float area = bounds.size.x * bounds.size.y * shapeFactor;
                Vector2 buoyancyForce = Vector2.up * (_density * area * fraction * gravityMagnitude * body.gravityScale);
                Vector2 buoyancyPosition = new Vector2(bounds.center.x, (bounds.min.y + Mathf.Min(_surfaceY, bounds.max.y)) * 0.5f);

                body.AddForceAtPosition(buoyancyForce, buoyancyPosition);
                body.AddForce(-body.linearVelocity * (_linearDrag * fraction * body.mass));
                body.AddTorque(-body.angularVelocity * Mathf.Deg2Rad * (_angularDrag * fraction * body.inertia));

                if (trackedCollider == _cachedPlayerCollider && fraction >= _drownFraction && !_cachedPlayer.IsDead)
                {
                    _cachedPlayer.Kill();
                }
            }
        }
    }
}
