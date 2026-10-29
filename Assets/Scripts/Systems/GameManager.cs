using System;
using Game.Core.Abstractions;
using Game.Enums;

namespace Game.Systems
{
    public class GameManager : IGameManager
    {   
        public GameState State {get => _state; set
            {
                OnStateChanged.Invoke(_state, value);
                _state = value;
            }
        }

        private GameState _state = GameState.Inactive;
        public event Action<GameState, GameState> OnStateChanged;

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
            State = GameState.Paused;
        }
        public bool IsPaused()
        {
            return State == GameState.Paused;
        }

        public bool IsPlaying()
        {
            return State == GameState.Playing;
        }
    }
}