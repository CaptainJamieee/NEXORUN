using System;
using DG.Tweening;
using Game.Configs;
using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;
using VContainer;

namespace Game.Components
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerLocomotion : MonoBehaviour, IPlayerLocomotion
    {
        public int CurrentLane { get => _currLane; private set => _currLane = value; }
        public int PreviousLane { get => _prevLane; private set => _prevLane = value; }
        public int TargetLane { get => _targetLane; private set => _targetLane = value; }

        public float MoveSpeed { get => _moveSpeed; private set => _moveSpeed = value; }
        public float JumpHeight { get => _jumpHeight; private set => _jumpHeight = value; }

        public bool ApplyGravity { get => _applyGravity; private set => _applyGravity = value; }
        public bool IsGrounded => _isGrounded;
        public bool IsCrouching => _isCrouching;
        public bool IsRolling => _isRolling;
        public float VertVelocity { get => _vertVelocity; private set => _vertVelocity = value; }
        public float Gravity { get => _gravity; private set => _gravity = value; }

        [Header("Lanes")]
        [SerializeField] private int _currLane = 0;
        [SerializeField] private int _prevLane = 0;
        [SerializeField] private int _targetLane = 0;
        [SerializeField] private int _minLane = -1;
        [SerializeField] private int _maxLane = 1;
        [SerializeField, Min(0.01f)] private float _laneWidth = 3f;

        [Header("Stats")]
        [SerializeField, Min(0f)] private float _moveSpeed = 5f;
        [SerializeField, Min(0f)] private float _jumpHeight = 2f;

        [Header("Gravity")]
        [SerializeField] private bool _isGrounded = true;
        [SerializeField] private bool _applyGravity = true;
        [SerializeField] private float _vertVelocity;
        [SerializeField, Min(0f)] private float _gravity = 10f;
        [SerializeField, Min(0f)] private float _groundStickVelocity = 2f;

        [Header("Grounding")]
        [SerializeField] private LayerMask _walkableMask;
        [SerializeField, Min(0.01f)] private float _groundProbeStart = 0.35f;
        [SerializeField, Min(0.01f)] private float _groundSnapDistance = 0.45f;
        [SerializeField, Min(0f)] private float _maxGroundPenetration = 0.25f;
        [SerializeField, Min(0f)] private float _groundSnapSpeed = 20f;
        [SerializeField, Min(0f)] private float _groundSurfaceOffset = 0.02f;
        [SerializeField, Min(0f)] private float _groundedProbeDistance = 0.08f;
        [SerializeField, Min(0f)] private float _minAirborneTime = 0.05f;

        [Header("Crouching")]
        [SerializeField] private bool _isCrouching;
        [SerializeField] private bool _isRolling;
        [SerializeField, Min(0f)] private float _crouchCooldown = 1f;
        [SerializeField, Min(0f)] private float _crouchImpulseCooldown = 1f;
        [SerializeField, Min(0.1f)] private float _crouchDuration = 1f;
        [SerializeField, Min(0.1f)] private float _crouchHeight = 1f;
        [SerializeField, Min(0f)] private float _airCrouchImpulse = 10f;
        [SerializeField] private LayerMask _standClearanceMask = ~0;

        [Header("Moving Ground")]
        [SerializeField] private float _groundMotionProbeHeight = 5f;
        [SerializeField] private float _groundMotionProbeDepth = 15f;

        [SerializeField] private float _maxGroundVerticalSpeed = 30f;

        public event Action OnCrouchBegin;
        public event Action OnCrouchEnd;
        public event Action OnCrouchImpulse;
        public event Action OnJump;
        public event Action OnLanding;
        public event Action<bool> OnIsGroundedChanged;
        public event Action OnLaneSwitchBegin;
        public event Action OnLaneSwitchEnd;

        private const int OverlapBufferSize = 32;
        private readonly Collider[] _overlapBuffer = new Collider[OverlapBufferSize];

        private Tween _movementTween;
        private float _laneX;

        private float _impulseCooldownRemaining;
        private float _crouchCooldownRemaining;
        private float _crouchTimeRemaining;
        private bool _crouchEndPending;

        private float _airborneTime;

        private float _standingHeight;
        private Vector3 _standingCenter;
        private float _standingBottomLocalY;

        private float _previousGroundSurfaceY;
        private float _groundSurfaceDeltaY;
        private bool _hasGroundSurfaceSample;

        private ICollisionNotification _colNotification;
        private IPlayerFlags _playerFlags;
        private CharacterController _char;
        private Transform _transform;

        private IInputHandler _input;
        private IGameManager _game;
        private PlayerConfig _config;
        private bool _isSubscribed;

        [Inject]
        public void Construct(IInputHandler input, IGameManager game, PlayerConfig config)
        {
            if (config == null) throw new NullReferenceException("config");

            _input = input ?? throw new NullReferenceException("input");
            _game = game ?? throw new NullReferenceException("game");
            _config = config;

            // VContainer injection can happen before or after this component's OnEnable.
            TrySubscribe();
        }

        #region Unity Lifecycle

        private void Awake()
        {
            _transform = transform;
            _char = GetComponent<CharacterController>();
            _colNotification = GetComponent<ICollisionNotification>()
                ?? throw new NullReferenceException("colNotification");
            _playerFlags = GetComponent<IPlayerFlags>()
                ?? throw new NullReferenceException("playerFlags");

            _standingHeight = _char.height;
            _standingCenter = _char.center;
            _standingBottomLocalY = _standingCenter.y - (_standingHeight * 0.5f);

            if (_walkableMask.value == 0)
                _walkableMask = LayerMask.GetMask("Walkable");

            if (_walkableMask.value == 0)
                Debug.LogError("No Walkable layer is assigned or defined.", this);

            TrySubscribe();
        }

        private void Start()
        {
            if (_config == null)
                throw new NullReferenceException("config");

            MoveSpeed = _config.baseMoveSpeed;
            JumpHeight = _config.baseJumpHeight;
            _laneX = _transform.position.x;

            int firstLane = Mathf.Min(_minLane, _maxLane);
            int lastLane = Mathf.Max(_minLane, _maxLane);
            _minLane = firstLane;
            _maxLane = lastLane;
        }

        private void OnEnable()
        {
            TrySubscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
            _movementTween?.Kill();
            _movementTween = null;
        }

        private void OnDestroy()
        {
            _movementTween?.Kill();
        }

        private void Update()
        {
            if (_char == null || !_char.enabled || !_game.IsPlaying())
                return;

            float delta = Time.deltaTime;

            UpdateGroundSurfaceMotion(delta);

            // Work out the complete displacement first and call CharacterController.Move only once.
            float verticalDisplacement = CalculateVerticalDisplacement(delta, out _);
            float horizontalDisplacement = _laneX - _transform.position.x;

            Vector3 displacement = new(horizontalDisplacement, verticalDisplacement, 0f);
            CollisionFlags collisionFlags = _char.Move(displacement);

            if ((collisionFlags & CollisionFlags.Above) != 0 && VertVelocity > 0f)
                VertVelocity = 0f;

            TryGetGroundCorrection(delta, out float _, out bool groundProbeIsClose);
            
            UpdateGroundedState(collisionFlags, groundProbeIsClose, delta);
            UpdateCrouchState(delta);
        }

        #endregion

        #region Input

        private void MoveLeft()
        {
            if (!CanAcceptInput()) return;
            TargetLane = Mathf.Max(CurrentLane - 1, _minLane);
            MoveToTarget();
        }

        private void MoveRight()
        {
            if (!CanAcceptInput()) return;
            TargetLane = Mathf.Min(CurrentLane + 1, _maxLane);
            MoveToTarget();
        }

        private bool CanAcceptInput()
        {
            return _game != null && _game.IsPlaying()
                && _playerFlags != null && !_playerFlags.IsStunned;
        }

        private void Jump()
        {
            if (!CanAcceptInput() || !IsGrounded)
                return;

            VertVelocity = Mathf.Sqrt(2f * Gravity * JumpHeight);
            _airborneTime = _minAirborneTime;
            SetGrounded(false);

            // End crouch only visually
            OnCrouchEnd?.Invoke(); 
            OnJump?.Invoke();
        }

        private void Crouch()
        {
            if (!CanAcceptInput())
                return;

            if (!IsGrounded && _impulseCooldownRemaining <= 0f)
            {
                // Preserve the original mid-air down-input behaviour as a fast-fall impulse.
                VertVelocity = Mathf.Min(VertVelocity, 0f) - _airCrouchImpulse;
                OnCrouchImpulse?.Invoke();
                _impulseCooldownRemaining = _crouchImpulseCooldown;
                return;
            }

            if (!IsCrouching && _crouchCooldownRemaining <= 0f)
            {
                SetControllerHeight(_crouchHeight);
                _isCrouching = true;
                _crouchTimeRemaining = _crouchDuration;
                _crouchEndPending = false;
                OnCrouchBegin?.Invoke();
            }
        }

        #endregion

        #region Lane Movement

        private void MoveToTarget()
        {
            TargetLane = Mathf.Clamp(TargetLane, _minLane, _maxLane);
            float destinationX = TargetLane * _laneWidth;

            if (Mathf.Abs(_laneX - destinationX) < 0.001f)
            {
                _laneX = destinationX;
                return;
            }

            bool interruptedTween = _movementTween != null && _movementTween.IsPlaying();
            _movementTween?.Kill();

            if (interruptedTween)
                OnLaneSwitchEnd?.Invoke();

            OnLaneSwitchBegin?.Invoke();

            float distance = Mathf.Abs(_laneX - destinationX);
            float duration = distance / Mathf.Max(MoveSpeed, 0.01f);

            _movementTween = DOTween.To(
                    () => _laneX,
                    value => _laneX = value,
                    destinationX,
                    duration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    _laneX = destinationX;
                    OnLaneSwitchEnd?.Invoke();
                });

            PreviousLane = CurrentLane;
            CurrentLane = TargetLane;
        }

        private void HandleStumbleHit(CollisionType type)
        {
            if (type != CollisionType.Side)
                return;

            TargetLane = Mathf.Clamp(PreviousLane, _minLane, _maxLane);
            MoveToTarget();
        }

        #endregion

        #region Vertical Movement and Grounding

        private float CalculateVerticalDisplacement(float delta, out bool groundProbeIsClose)
        {
            groundProbeIsClose = false;

            if (VertVelocity <= 0f && TryGetGroundCorrection(delta, out float groundCorrection, out groundProbeIsClose))
            {   
                VertVelocity = _groundStickVelocity > 0f ? -_groundStickVelocity : 0f;
                return groundCorrection + (VertVelocity * delta);
            }

            if (ApplyGravity)
                VertVelocity -= Gravity * delta;

            return (VertVelocity * delta) + _groundSurfaceDeltaY;
        }

        private bool TryGetGroundCorrection(float delta, out float correction, out bool isCloseEnoughToBeGrounded)
        {
            correction = 0f;
            isCloseEnoughToBeGrounded = false;

            if (_walkableMask.value == 0)
                return false;

            Vector3 bottom = GetCharacterBottom();
            Vector3 origin = bottom + Vector3.up * _groundProbeStart;
            float rayDistance = _groundProbeStart + _groundSnapDistance;

            if (!Physics.Raycast(
                    origin,
                    Vector3.down,
                    out RaycastHit hit,
                    rayDistance,
                    _walkableMask))
            {
                return false;
            }

            float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);
            if (slopeAngle > _char.slopeLimit + 0.5f)
                return false;

            float targetBottomY = hit.point.y + _groundSurfaceOffset;
            float verticalDifference = targetBottomY - bottom.y;

            // Do not snap across a large gap. Gravity should handle that movement instead.
            if (verticalDifference > _groundSnapDistance || verticalDifference < -_maxGroundPenetration)
                return false;

            correction = Mathf.MoveTowards(0f, verticalDifference, _groundSnapSpeed * delta);
            isCloseEnoughToBeGrounded = Mathf.Abs(verticalDifference) <= _groundedProbeDistance;
            return true;
        }

        private void UpdateGroundedState(CollisionFlags collisionFlags, bool groundProbeIsClose, float delta)
        {
            bool groundedNow = (collisionFlags & CollisionFlags.Below) != 0
                || groundProbeIsClose;

            // A positive vertical velocity means the player is jumping, not grounded.
            if (VertVelocity > 0f)
                groundedNow = false;

            if (groundedNow)
            {
                if (!IsGrounded)
                    OnLanding?.Invoke();

                _airborneTime = 0f;
                SetGrounded(true);

                if (VertVelocity < 0f)
                    VertVelocity = -_groundStickVelocity;
            }
            else
            {
                _airborneTime += delta;

                // Small one-frame probe misses do not flicker the grounded event/state.
                // Jump() explicitly clears grounded immediately, so this grace period
                // cannot accidentally grant a second jump during the take-off frame.
                if (_airborneTime >= _minAirborneTime)
                    SetGrounded(false);
            }
        }

        private void SetGrounded(bool value)
        {
            if (_isGrounded == value)
                return;

            _isGrounded = value;
            OnIsGroundedChanged?.Invoke(value);
        }

        private Vector3 GetCharacterBottom()
        {   
            return _char.bounds.min;
        }

        private void UpdateGroundSurfaceMotion(float delta)
        {
            _groundSurfaceDeltaY = 0f;

            if (_walkableMask.value == 0)
            {
                _hasGroundSurfaceSample = false;
                return;
            }

            Vector3 center = _transform.position + _char.center;

            float radius = _char.radius * 0.95f;
            float halfHeight = Mathf.Max(_char.height * 0.5f, radius);

            Vector3 point1 = center + Vector3.up * (halfHeight - radius);
            Vector3 point2 = center - Vector3.up * (halfHeight - radius);

            Vector3 offset = Vector3.up * _groundMotionProbeHeight;

            point1 += offset;
            point2 += offset;

            float distance = _groundMotionProbeHeight + _groundMotionProbeDepth;

            if (!Physics.CapsuleCast(
                    point1,
                    point2,
                    radius,
                    Vector3.down,
                    out RaycastHit hit,
                    distance,
                    _walkableMask,
                    QueryTriggerInteraction.Ignore))
            {
                _hasGroundSurfaceSample = false;
                return;
            }

            float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);

            if (slopeAngle > _char.slopeLimit + 0.5f)
            {
                _hasGroundSurfaceSample = false;
                return;
            }

            if (_hasGroundSurfaceSample && delta > 0f)
            {
                float rawDeltaY = hit.point.y - _previousGroundSurfaceY;

                float maxDelta = _maxGroundVerticalSpeed * delta;

                _groundSurfaceDeltaY = Mathf.Clamp(
                    rawDeltaY,
                    -maxDelta,
                    maxDelta
                );
            }

            _previousGroundSurfaceY = hit.point.y;
            _hasGroundSurfaceSample = true;
        }
        #endregion

        #region Crouch Shape Management

        private void UpdateCrouchState(float delta)
        {   
            if (_impulseCooldownRemaining > 0f && !IsRolling)
                _impulseCooldownRemaining -= delta;

            if (!_isCrouching)
            {
                if (_crouchCooldownRemaining > 0f)
                _crouchCooldownRemaining -= delta;
                return;
            }

            if (_crouchTimeRemaining > 0f)
            {
                _crouchTimeRemaining -= delta;
                if (_crouchTimeRemaining <= 0f)
                    _crouchEndPending = true;
            }

            // If the crouch timer expires during a jump, wait until landing. Also wait
            // until the full standing capsule is clear of solid or trigger hitboxes.
            if (_crouchEndPending && IsGrounded)
                TryEndCrouch();
        }

        private bool TryEndCrouch()
        {
            if (!_isCrouching)
                return true;

            if (!HasStandingClearance())
                return false;

            SetControllerHeight(_standingHeight);
            _isCrouching = false;
            _crouchEndPending = false;
            _crouchTimeRemaining = 0f;
            _crouchCooldownRemaining = _crouchCooldown;
            OnCrouchEnd?.Invoke();
            return true;
        }

        private void SetControllerHeight(float height)
        {
            height = Mathf.Max(height, _char.radius * 2f);

            // Keep the capsule's bottom at the same local Y coordinate when resizing.
            // This prevents crouching/standing from teleporting the feet into or away
            // from a slope.
            Vector3 center = _char.center;
            center.y = _standingBottomLocalY + (height * 0.5f);

            _char.height = height;
            _char.center = center;
        }

        private bool HasStandingClearance()
        {
            Vector3 candidateCenterLocal = _standingCenter;
            candidateCenterLocal.y = _standingBottomLocalY + (_standingHeight * 0.5f);
            Vector3 capsuleCenter = _transform.TransformPoint(candidateCenterLocal);
            Vector3 up = _transform.up;

            Vector3 scale = _transform.lossyScale;
            float scaleY = Mathf.Abs(scale.y);
            float scaleXZ = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            float radius = _char.radius * scaleXZ;
            float height = _standingHeight * scaleY;

            radius = Mathf.Min(radius, height * 0.5f);
            float halfSegment = Mathf.Max(0f, (height * 0.5f) - radius);

            Vector3 point1 = capsuleCenter + up * halfSegment;
            Vector3 point2 = capsuleCenter - up * halfSegment;

            int hitCount = Physics.OverlapCapsuleNonAlloc(
                point1,
                point2,
                radius,
                _overlapBuffer,
                _standClearanceMask,
                QueryTriggerInteraction.Collide);

            // If the buffer is full, assume something may be blocking the capsule.
            // Failing closed is safer than expanding into an untested collider.
            if (hitCount >= _overlapBuffer.Length)
                return false;

            for (int i = 0; i < hitCount; i++)
            {
                Collider hit = _overlapBuffer[i];
                if (hit == null)
                    continue;

                // Ignore this player's own CharacterController and child hitboxes.
                if (hit.transform == _transform || hit.transform.IsChildOf(_transform))
                    continue;

                // The ground is expected to touch the bottom of the standing capsule;
                // it should not prevent the player from standing up.
                int hitLayerBit = 1 << hit.gameObject.layer;
                if ((_walkableMask.value & hitLayerBit) != 0)
                    continue;

                return false;
            }

            return true;
        }
        #endregion

        #region Roll Movement

        // INVOKED BY ANIMATION EVENT ON ROLL ANIM
        private void OnRollStart()
        {   
            _isRolling = true;
            SetControllerHeight(_crouchHeight);
        }
        
        // INVOKED BY ANIMATION EVENT ON ROLL ANIM
        private void OnRollEnd()
        {   
            _isRolling = false;

            if (!IsCrouching)
                SetControllerHeight(_standingHeight);
        }

        #endregion

        #region Event Subscription

        private void TrySubscribe()
        {
            if (_isSubscribed || _input == null || _colNotification == null)
                return;

            _input.OnLeft += MoveLeft;
            _input.OnRight += MoveRight;
            _input.OnUp += Jump;
            _input.OnDown += Crouch;
            _colNotification.OnHitStumble += HandleStumbleHit;
            _game.OnRestartRequested += Restart;
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed)
                return;

            _input.OnLeft -= MoveLeft;
            _input.OnRight -= MoveRight;
            _input.OnUp -= Jump;
            _input.OnDown -= Crouch;
            _game.OnRestartRequested -= Restart;


            if (_colNotification != null)
                _colNotification.OnHitStumble -= HandleStumbleHit;

            _isSubscribed = false;
        }

        #endregion

        private void Restart()
        {
            MoveSpeed = _config.baseMoveSpeed;
            JumpHeight = _config.baseJumpHeight;

            PreviousLane = 0;
            _laneX = 0;
            CurrentLane = 0;

            _char.enabled = false;
            _transform.position = Vector3.zero;
            _char.enabled = true;
        }
    }
}
