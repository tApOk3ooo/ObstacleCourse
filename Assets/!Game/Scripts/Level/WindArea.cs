using System.Collections.Generic;
using ObstacleCourse.Core;
using UnityEngine;

namespace ObstacleCourse.Level
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class WindArea : MonoBehaviour
    {
        [Header("Wind Settings")]
        [SerializeField] private Vector2 _direction = Vector2.left;
        [SerializeField] private float _pressure = 110f;
        [SerializeField] private LayerMask _affectedLayers;
        [SerializeField] private int _sampleCount = 3;

        private readonly List<Collider2D> _trackedColliders = new List<Collider2D>();
        private readonly List<RaycastHit2D> _rayHits = new List<RaycastHit2D>();

        private BoxCollider2D _zoneCollider;
        private Bounds _zoneBounds;
        private ContactFilter2D _occluderFilter;

        private void Awake()
        {
            _zoneCollider = GetComponent<BoxCollider2D>();
            _zoneBounds = _zoneCollider.bounds;
            _direction = _direction.sqrMagnitude > 0.0001f ? _direction.normalized : Vector2.left;

            _occluderFilter = new ContactFilter2D { useTriggers = false };
            _occluderFilter.SetLayerMask(GameLayers.WalkableMask);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (((1 << other.gameObject.layer) & _affectedLayers) == 0 || other.attachedRigidbody == null)
            {
                return;
            }

            if (!_trackedColliders.Contains(other))
            {
                _trackedColliders.Add(other);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            _trackedColliders.Remove(other);
        }

        private void FixedUpdate()
        {
            _zoneBounds = _zoneCollider.bounds;
            Vector2 perpendicular = new Vector2(-_direction.y, _direction.x);
            Vector2 upwindDirection = -_direction;
            int count = Mathf.Max(1, _sampleCount);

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
                float crossSection = Mathf.Abs(_direction.x) * bounds.size.y + Mathf.Abs(_direction.y) * bounds.size.x;
                float perpendicularExtent = Mathf.Abs(perpendicular.x) * bounds.extents.x + Mathf.Abs(perpendicular.y) * bounds.extents.y;
                int exposedCount = 0;

                for (int sampleIndex = 0; sampleIndex < count; sampleIndex++)
                {
                    float sampleNormalized = count == 1 ? 0.5f : Mathf.Lerp(0.15f, 0.85f, sampleIndex / (float)(count - 1));
                    float offset = (sampleNormalized * 2f - 1f) * perpendicularExtent;
                    Vector2 sample = (Vector2)bounds.center + perpendicular * offset;
                    float rayDistance = Mathf.Max(0f, GetRayDistanceToBoundsExit(sample, upwindDirection) - 0.05f);
                    int hitCount = Physics2D.Raycast(sample, upwindDirection, _occluderFilter, _rayHits, rayDistance);

                    bool shielded = false;
                    for (int hitIndex = 0; hitIndex < hitCount; hitIndex++)
                    {
                        if (_rayHits[hitIndex].rigidbody != body)
                        {
                            shielded = true;
                            break;
                        }
                    }

                    if (!shielded)
                    {
                        exposedCount++;
                    }
                }

                float exposedFraction = exposedCount / (float)count;
                if (exposedFraction > 0f)
                {
                    body.AddForce(_direction * (_pressure * crossSection * exposedFraction));
                }
            }
        }

        private float GetRayDistanceToBoundsExit(Vector2 origin, Vector2 direction)
        {
            float distanceX = Mathf.Abs(direction.x) > 0.0001f
                ? ((direction.x > 0f ? _zoneBounds.max.x : _zoneBounds.min.x) - origin.x) / direction.x
                : float.PositiveInfinity;

            float distanceY = Mathf.Abs(direction.y) > 0.0001f
                ? ((direction.y > 0f ? _zoneBounds.max.y : _zoneBounds.min.y) - origin.y) / direction.y
                : float.PositiveInfinity;

            return Mathf.Max(0f, Mathf.Min(distanceX, distanceY));
        }
    }
}
