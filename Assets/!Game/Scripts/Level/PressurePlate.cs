using System;
using System.Collections.Generic;
using UnityEngine;

namespace ObstacleCourse.Level
{
    [RequireComponent(typeof(Collider2D))]
    public class PressurePlate : MonoBehaviour
    {
        [Header("Activation")]
        [SerializeField] private float _requiredMass = 4f;

        [Header("Visuals & Audio")]
        [SerializeField] private Transform _plateVisual;
        [SerializeField] private float _pressedDepth = 0.12f;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _clickClip;

        private readonly Dictionary<Rigidbody2D, int> _contactCounts = new Dictionary<Rigidbody2D, int>();
        private bool _isActivated;
        private Vector3 _visualRestLocalPosition;

        public event Action Activated;
        public event Action Deactivated;

        private void Awake()
        {
            _visualRestLocalPosition = _plateVisual.localPosition;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            Rigidbody2D body = other.attachedRigidbody;
            if (body == null)
            {
                return;
            }

            _contactCounts.TryGetValue(body, out int count);
            _contactCounts[body] = count + 1;
            EvaluateActivation();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            Rigidbody2D body = other.attachedRigidbody;
            if (body == null || !_contactCounts.TryGetValue(body, out int count))
            {
                return;
            }

            if (count <= 1)
            {
                _contactCounts.Remove(body);
            }
            else
            {
                _contactCounts[body] = count - 1;
            }

            EvaluateActivation();
        }

        private void EvaluateActivation()
        {
            float totalMass = 0f;
            foreach (Rigidbody2D body in _contactCounts.Keys)
            {
                totalMass += body.mass;
            }

            bool shouldActivate = totalMass >= _requiredMass;
            if (shouldActivate == _isActivated)
            {
                return;
            }

            _isActivated = shouldActivate;
            _plateVisual.localPosition = _visualRestLocalPosition + (_isActivated ? Vector3.down * _pressedDepth : Vector3.zero);
            _audioSource.PlayOneShot(_clickClip);

            if (_isActivated)
            {
                Activated?.Invoke();
            }
            else
            {
                Deactivated?.Invoke();
            }
        }
    }
}
