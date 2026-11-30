using System;
using Game.Core.Abstractions;
using Game.Enums;
using ImprovedTimers;
using UnityEngine;
using VContainer.Unity;

namespace Game.Systems
{
    public class GameManager : IGameManager, IStartable, IDisposable
    {   
        private readonly IInputHandler _input;

        public GameManager(IInputHandler input)
        {
            _input = input ?? throw new NullReferenceException("input");
        }

        public GameState State {get => _state; set
            {
                OnStateChanged.Invoke(_state, value);
                _state = value;
            }
        }

        private GameState _state = GameState.Inactive;
        public event Action<GameState, GameState> OnStateChanged;
        public event Action OnRestartRequested;

        public void Start()
        {
            _input.OnPause += HandlePauseInput;
        }

        public void Dispose()
        {
            _input.OnPause -= HandlePauseInput;
        }

        public void StartGame()
        {
            State = GameState.Playing;
        }

        public void StopGame()
        {
            State = GameState.Stopped;
        }

        public void PauseGame()
        {   
            if (!IsPlaying()) return;

            State = GameState.Paused;
        }

        public void RestartGame()
        {
            if (State != GameState.Stopped) return;

            OnRestartRequested?.Invoke();
            
            var timer = new CountdownTimer(0.2f);
            timer.OnTimerStop += () => {
                StartGame();
                timer.Dispose();
            };
            timer.Start();
        }

        public bool IsPaused()
        {
            return State == GameState.Paused;
        }

        public bool IsPlaying()
        {
            return State == GameState.Playing;
        }

        private void HandlePauseInput(bool forcePause)
        {
            if (forcePause)
            {
                PauseGame();
                return;
            }

            if (IsPaused())
                StartGame();
            else
                PauseGame();
        }
    }
}