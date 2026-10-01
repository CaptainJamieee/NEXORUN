using System;
using DG.Tweening;
using Game.Configs;
using Game.Core.Abstractions;
using Game.Enums;
using ImprovedTimers;
using UnityEngine;
using VContainer;

namespace Game.Components
{   
    [RequireComponent(typeof(CharacterController))]
    public class PlayerLocomotion : MonoBehaviour, IPlayerLocomotion
    {   
        public int CurrentLane {get => _currLane; private set => _currLane = value;}
        public int PreviousLane {get => _prevLane; private set => _prevLane = value;}
        public int TargetLane {get => _targetLane; private set => _targetLane = value;}

        public float MoveSpeed {get => _moveSpeed; private set => _moveSpeed = value;}
        public float JumpHeight {get => _jumpHeight; private set => _jumpHeight = value;}

        public bool ApplyGravity {get => _applyGravity; private set => _applyGravity = value;}
        public bool IsGrounded {get => _isGrounded; private set
            {
                _isGrounded = value;
                OnIsGroundedChanged?.Invoke(value);
            }
        } 
        public bool IsCrouching {get => _crouchTimer.IsRunning;}
        public float VertVelocity {get => _vertVelocity; private set => _vertVelocity = value;}
        public float Gravity {get => _gravity; private set  => _gravity = value;}

        [Header("Lanes")]
        [SerializeField] private int _currLane = 0;
        [SerializeField] private int _prevLane = 0;
        [SerializeField] private int _targetLane = 0;
        
        [Header("Stats")]
        [SerializeField] private float _moveSpeed = 5;
        [SerializeField] private float _jumpHeight = 2;
        
        [Header("Gravity")]
        [SerializeField] private bool _isGrounded = true;
        [SerializeField] private bool _applyGravity = true;
        [SerializeField] private float _vertVelocity = 0f;
        [SerializeField] private float _gravity = 10;

        public event Action OnCrouchBegin;
        public event Action OnCrouchEnd;
        public event Action OnJump;
        public event Action OnLanding;
        public event Action<bool> OnIsGroundedChanged;

        private Tween _movementTween;
        private float _xPos = 0;
        private float _xMove = 0;

        private CountdownTimer _crouchTimer;
        private float _crouchDuration = 1f;

        private ICollisionNotification _colNotification;
        private IPlayerFlags _playerFlags;
        private CharacterController _char;
        private CapsuleCollider _collider; 
        private Transform _transform;
        
        private IInputHandler _input;
        private IGameManager _game;
        private PlayerConfig _config;

        [Inject]
        public void Construct(IInputHandler input, IGameManager game, PlayerConfig config)
        {
            if (config == null) throw new NullReferenceException("config");

            _input = input ?? throw new NullReferenceException("input");
            _game = game ?? throw new NullReferenceException("game");
            _config = config;
        }

        #region Unity Lifecycle
        private void Awake()
        {
            _transform = transform;
            _collider = GetComponent<CapsuleCollider>();
            _char = GetComponent<CharacterController>();
            _colNotification = GetComponent<ICollisionNotification>() ?? throw new NullReferenceException("colNotification");
            _playerFlags = GetComponent<IPlayerFlags>() ?? throw new NullReferenceException("playerFlags");
        }

        private void Start()
        {
            MoveSpeed = _config.BaseMoveSpeed;
            JumpHeight = _config.BaseJumpHeight;
            _xPos = _transform.position.x;

            _crouchTimer = new(_crouchDuration);
            _crouchTimer.OnTimerStop += EndCrouch;
        }

        private void Update()
        {   
            float delta = Time.deltaTime;

            CheckIfGrounded();
            HandleVerticalMovement(delta);

            _xMove = _xPos - _transform.position.x;
            var move = new Vector3(_xMove, VertVelocity * delta, 0);
            _char.Move(move);
        }

        private void OnEnable()
        {
            _input.OnLeft += MoveLeft;
            _input.OnRight += MoveRight;
            _input.OnUp += Jump;
            _input.OnDown += Crouch;
            _colNotification.OnHitStumble += HandleStumbleHit;
        }

        private void OnDisable()
        {
            _input.OnLeft -= MoveLeft;
            _input.OnRight -= MoveRight;      
            _input.OnUp -= Jump;
            _input.OnDown -= Crouch;
            _colNotification.OnHitStumble -= HandleStumbleHit;
        }

        #endregion

        private void MoveLeft()
        {   
            if (!_game.IsPlaying()) return;
            if (_playerFlags.IsStunned) return;

            TargetLane = CurrentLane - 1;
            MoveToTarget();     
        }

        private void MoveRight()
        {
            if (!_game.IsPlaying()) return;
            if (_playerFlags.IsStunned) return;

            TargetLane = CurrentLane + 1;
            MoveToTarget();
        }

        private void Jump()
        {
            if (!_game.IsPlaying() || !IsGrounded) return;
            if (_playerFlags.IsStunned) return;

            VertVelocity = Mathf.Sqrt(2.0f * Gravity * JumpHeight);
            OnJump?.Invoke();
        }

        private void Crouch()
        {
            if (!_game.IsPlaying()) return;
            if (_playerFlags.IsStunned) return;

            if (!IsGrounded)
            {   
                VertVelocity -= 30f;
                return;
            }

            OnCrouchBegin?.Invoke();

            _collider.height = 1f;
            _collider.center = new Vector3(0, -0.5f, 0);
            VertVelocity -= 10;

            _crouchTimer.Reset();
            _crouchTimer.Start();
        }

        private void EndCrouch()
        {
            OnCrouchEnd?.Invoke();
            _collider.height = 2f;
            _collider.center = Vector3.zero;
        }

        private void MoveToTarget()
        {   
            _movementTween?.Kill();

            float distance = Mathf.Abs(_xPos - TargetLane * 3);

            _movementTween = DOTween.To(() => _xPos, v => _xPos = v, TargetLane * 3, distance / MoveSpeed)
                .SetEase(Ease.OutQuad);

            PreviousLane = CurrentLane;
            CurrentLane = TargetLane;
        }

        private void HandleVerticalMovement(float delta)
        {
            if (IsGrounded && VertVelocity <= 0)
            {
                VertVelocity = 0;
                return;
            }
            
            VertVelocity -= _gravity * delta;
        }

        private void CheckIfGrounded()
        {
            bool val = Physics.Raycast(_transform.position, Vector3.down, 1.1f, LayerMask.GetMask("Walkable"));
            if (val != IsGrounded && val == true) OnLanding?.Invoke();
            IsGrounded = val;
        }

        private void HandleStumbleHit(CollisionType type)
        {
            if (type == CollisionType.Side)
            {
                TargetLane = PreviousLane;
                MoveToTarget();
            }
        }
    }
}
