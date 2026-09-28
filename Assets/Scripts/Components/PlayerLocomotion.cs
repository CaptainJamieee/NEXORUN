using System;
using DG.Tweening;
using Game.Configs;
using Game.Core.Abstractions;
using UnityEngine;
using VContainer;

namespace Game.Components
{   
    public class PlayerLocomotion : MonoBehaviour, IPlayerLocomotion
    {   
        public int CurrentLane {get => _currLane; private set => _currLane = value;}
        public int PreviousLane {get => _prevLane; private set => _prevLane = value;}
        public int TargetLane {get => _targetLane; private set => _targetLane = value;}
        public float MoveSpeed {get => _moveSpeed; private set => _moveSpeed = value;}

        [SerializeField] private int _currLane = 0;
        [SerializeField] private int _prevLane = 0;
        [SerializeField] private int _targetLane = 0;
        [SerializeField] private float _moveSpeed = 5;

        private Tween _movementTween;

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
        }

        private void Start()
        {
            MoveSpeed = _config.BaseMoveSpeed;
        }

        private void OnEnable()
        {
            _input.OnLeft += MoveLeft;
            _input.OnRight += MoveRight;
        }

        private void OnDisable()
        {
            _input.OnLeft -= MoveLeft;
            _input.OnRight -= MoveRight;      
        }

        #endregion

        private void MoveLeft()
        {   
            if (!_game.IsPlaying()) return;

            TargetLane = CurrentLane - 1;
            MoveToTarget();     
        }

        private void MoveRight()
        {
            if (!_game.IsPlaying()) return;

            TargetLane = CurrentLane + 1;
            MoveToTarget();
        }

        private void MoveToTarget()
        {   
            _movementTween?.Kill();

            float distance = Mathf.Abs(_transform.position.x - TargetLane * 3);
            _movementTween = _transform.DOMoveX(TargetLane * 3, distance / MoveSpeed);
            CurrentLane = TargetLane;
        }
    }
}
