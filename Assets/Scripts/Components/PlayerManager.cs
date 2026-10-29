using System;
using Game.Core.Abstractions;
using Game.Enums;
using ImprovedTimers;
using UnityEngine;
using VContainer;

namespace Game.Components
{
    public class PlayerManager : MonoBehaviour, IPlayerFlags, IPlayerNotification
    {   
        public bool IsStunned => _stunTimer.IsRunning;
        public bool IsWounded => _woundedTimer.IsRunning;

        public event Action OnStumble;
        public event Action OnStunEnd;
        public event Action OnRecovered;
        public event Action<CollisionType> OnDeath;

        private CountdownTimer _stunTimer;
        private float _stunDuration = 1f;
        private CountdownTimer _woundedTimer;
        private float _woundedDuration = 1.5f;

        private ICollisionNotification _colNotification;

        private IGameManager _game;

        [Inject]
        public void Construct(IGameManager game)
        {
            _game = game ?? throw new NullReferenceException("game");
        }

        private void Awake()
        {
            _colNotification = GetComponent<ICollisionNotification>() ?? throw new NullReferenceException("colNotification");
        }

        private void Start()
        {
            _stunTimer = new CountdownTimer(_stunDuration);
            _stunTimer.OnTimerStop += OnStunEnd;
            _woundedTimer = new CountdownTimer(_woundedDuration);
            _woundedTimer.OnTimerStop += OnRecovered;
        }

        private void OnEnable()
        {
            _colNotification.OnHitStumble += HandleStumble;
            _colNotification.OnHitFatal += HandleFatality;
        }


        private void OnDisable()
        {
            _colNotification.OnHitStumble -= HandleStumble;
            _colNotification.OnHitFatal -= HandleFatality;
        }

        private void HandleStumble(CollisionType type)
        {
            if (IsWounded)
            {
                HandleFatality(type);
            }
            else
            {   
                OnStumble?.Invoke();
                _woundedTimer.Reset();
                _stunTimer.Reset();
                _woundedTimer.Start();
                _stunTimer.Start();
            }
        }

        private void HandleFatality(CollisionType type)
        {   
            OnDeath?.Invoke(type);
            _woundedTimer.Pause();
            _game.StopGame();
        }
    }
}
