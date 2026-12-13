using System;
using System.Collections.Generic;
using ObstacleCourse.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ObstacleCourse.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public class PlayerMovement : MonoBehaviour
    {
        private const float UpJumpThreshold = 0.65f;
        private const float PushBoxWidth = 0.22f;
        private const float JumpLaunchGraceDuration = 0.06f;

        [Header("References")]
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private Transform _visualRoot;

        [Header("Locomotion")]
        [SerializeField] private float _moveSpeed = 6.2f;
        [SerializeField] private float _groundAcceleration = 55f;
        [SerializeField] private float _airAcceleration = 38f;

        [Header("Jumping")]
        [SerializeField] private float _jumpVelocity = 14.2f;
        [SerializeField] private float _jumpCutGravityMultiplier = 2.0f;
        [SerializeField] private float _coyoteTime = 0.12f;
        [SerializeField] private float _jumpBufferTime = 0.14f;

        [Header("Physics Checks")]
        [SerializeField] private Vector2 _groundCheckOffset = new Vector2(0f, -0.92f);
        [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.54f, 0.14f);
        [SerializeField] private float _pushCheckDistance = 0.42f;
        [SerializeField] private float _pushCheckHeight = 0.7f;

        private readonly List<Collider2D> _overlapHits = new List<Collider2D>();

        private Rigidbody2D _body;
        private CapsuleCollider2D _collider;
        private InputActionMap _playerActionMap;
        private InputAction _moveAction;
        private InputAction _jumpAction;
        private ContactFilter2D _walkableFilter;
        private ContactFilter2D _pushableFilter;

        private bool _controlEnabled = true;
        private bool _groundInitialized;
        private bool _wasUpJumpHeld;
        private bool _jumpHeld;
        private float _moveInputX;
        private float _facingDirection = 1f;
        private float _coyoteCounter;
        private float _jumpBufferCounter;
        private float _jumpLaunchGraceCounter;
        private float _currentSurfaceVelocityX;
        private float _previousSurfaceVelocityX;

        public event Action Jumped;
        public event Action Landed;
        public event Action Died;
        public event Action OnPushing;

        public bool IsGrounded { get; private set; }
        public bool IsPushing { get; private set; }
        public bool IsDead { get; private set; }
        public float HorizontalSpeed { get; private set; }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _collider = GetComponent<CapsuleCollider2D>();

            _playerActionMap = _inputActions.FindActionMap("Player", true);
            _moveAction = _playerActionMap.FindAction("Move", true);
            _jumpAction = _playerActionMap.FindAction("Jump", true);

            _walkableFilter = new ContactFilter2D { useTriggers = false };
            _walkableFilter.SetLayerMask(GameLayers.WalkableMask);

            _pushableFilter = new ContactFilter2D { useTriggers = false };
            _pushableFilter.SetLayerMask(GameLayers.PushableMask);
        }

        private void OnEnable()
        {
            _playerActionMap.Enable();
        }

        private void OnDisable()
        {
            _playerActionMap.Disable();
        }

        private void Update()
        {
            if (_jumpBufferCounter > 0f)
            {
                _jumpBufferCounter -= Time.deltaTime;
            }

            if (!_controlEnabled || IsDead)
            {
                return;
            }

            Vector2 moveInput = _moveAction.ReadValue<Vector2>();
            _moveInputX = Mathf.Clamp(moveInput.x, -1f, 1f);

            bool upJumpNow = moveInput.y > UpJumpThreshold;
            if (_jumpAction.WasPressedThisFrame() || (upJumpNow && !_wasUpJumpHeld))
            {
                _jumpBufferCounter = _jumpBufferTime;
            }

            _wasUpJumpHeld = upJumpNow;
            _jumpHeld = _jumpAction.IsPressed() || upJumpNow;

            if (Mathf.Abs(_moveInputX) > 0.05f)
            {
                _facingDirection = _moveInputX > 0f ? 1f : -1f;
                _visualRoot.localScale = new Vector3(_facingDirection, 1f, 1f);
            }
        }

        private void FixedUpdate()
        {
            float deltaTime = Time.fixedDeltaTime;
            if (_jumpLaunchGraceCounter > 0f)
            {
                _jumpLaunchGraceCounter -= deltaTime;
            }

            bool wasGrounded = IsGrounded;
            Vector2 surfaceVelocity = EvaluateGround(out bool groundedNow);
            IsGrounded = groundedNow;

            if (!_groundInitialized)
            {
                _groundInitialized = true;
                wasGrounded = groundedNow;
            }
            else if (!wasGrounded && groundedNow && !IsDead)
            {
                Landed?.Invoke();
            }

            if (groundedNow)
            {
                _coyoteCounter = _coyoteTime;
            }
            else if (_coyoteCounter > 0f)
            {
                _coyoteCounter -= deltaTime;
            }

            _currentSurfaceVelocityX = groundedNow ? surfaceVelocity.x : 0f;

            Vector2 velocity = _body.linearVelocity;
            float baseSurfaceVelocityX = wasGrounded && groundedNow ? _previousSurfaceVelocityX : _currentSurfaceVelocityX;
            float relativeVelocityX = velocity.x - baseSurfaceVelocityX;
            float targetRelativeVelocityX = _controlEnabled && !IsDead ? _moveInputX * _moveSpeed : 0f;
            float acceleration = groundedNow ? _groundAcceleration : _airAcceleration;

            velocity.x = _currentSurfaceVelocityX + Mathf.MoveTowards(relativeVelocityX, targetRelativeVelocityX, acceleration * deltaTime);

            bool jumpedThisStep = false;
            if (_controlEnabled && !IsDead && _jumpBufferCounter > 0f && _coyoteCounter > 0f)
            {
                velocity.y = _jumpVelocity;
                _jumpBufferCounter = 0f;
                _coyoteCounter = 0f;
                _jumpLaunchGraceCounter = JumpLaunchGraceDuration;
                IsGrounded = false;
                _currentSurfaceVelocityX = 0f;
                jumpedThisStep = true;
            }
            else if (wasGrounded && groundedNow && surfaceVelocity.y < 0f && velocity.y > surfaceVelocity.y)
            {
                velocity.y = surfaceVelocity.y;
            }

            if (!_jumpHeld && velocity.y > 0f)
            {
                velocity.y += Physics2D.gravity.y * (_body.gravityScale * (_jumpCutGravityMultiplier - 1f)) * deltaTime;
            }

            _body.linearVelocity = velocity;
            _previousSurfaceVelocityX = _currentSurfaceVelocityX;
            HorizontalSpeed = Mathf.Abs(velocity.x - _currentSurfaceVelocityX);

            if (jumpedThisStep)
            {
                Jumped?.Invoke();
            }

            EvaluatePushing();
        }

        public void SetControlEnabled(bool enabled)
        {
            _controlEnabled = enabled;
            if (enabled)
            {
                return;
            }

            _moveInputX = 0f;
            _jumpHeld = false;
            _wasUpJumpHeld = false;
            _jumpBufferCounter = 0f;
            IsPushing = false;
        }

        public void Kill()
        {
            if (IsDead)
            {
                return;
            }

            IsDead = true;
            SetControlEnabled(false);
            _body.linearVelocity = new Vector2(0f, _body.linearVelocity.y);
            HorizontalSpeed = 0f;
            Died?.Invoke();
        }

        private Vector2 EvaluateGround(out bool isGrounded)
        {
            isGrounded = false;
            if (_jumpLaunchGraceCounter > 0f)
            {
                return Vector2.zero;
            }

            int hitCount = Physics2D.OverlapBox(_body.position + _groundCheckOffset, _groundCheckSize, 0f, _walkableFilter, _overlapHits);
            Vector2 surfaceVelocity = Vector2.zero;

            for (int i = 0; i < hitCount; i++)
            {
                Collider2D hit = _overlapHits[i];
                if (hit == _collider)
                {
                    continue;
                }

                isGrounded = true;
                if (hit.attachedRigidbody != null)
                {
                    surfaceVelocity = hit.attachedRigidbody.linearVelocity;
                    break;
                }
            }

            return surfaceVelocity;
        }

        private void EvaluatePushing()
        {
            if (!IsGrounded || IsDead || !_controlEnabled || Mathf.Abs(_moveInputX) <= 0.1f)
            {
                IsPushing = false;
                return;
            }

            Vector2 pushCenter = _body.position + new Vector2(Mathf.Sign(_moveInputX) * _pushCheckDistance, 0f);
            Vector2 pushSize = new Vector2(PushBoxWidth, _pushCheckHeight);
            int hitCount = Physics2D.OverlapBox(pushCenter, pushSize, 0f, _pushableFilter, _overlapHits);

            bool pushingNow = false;
            for (int i = 0; i < hitCount; i++)
            {
                if (_overlapHits[i] != _collider)
                {
                    pushingNow = true;
                    break;
                }
            }

            IsPushing = pushingNow;
            if (pushingNow)
            {
                OnPushing?.Invoke();
            }
        }
    }
}
