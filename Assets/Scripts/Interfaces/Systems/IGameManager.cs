using System;
using Game.Enums;

namespace Game.Core.Abstractions
{
    public interface IGameManager
    {
        GameState State {get;}
        event Action<GameState, GameState> OnStateChanged;
        event Action OnRestartRequested;

        void StartGame();
        void StopGame();
        void PauseGame();

        void RestartGame();
        
        bool IsPlaying();
        bool IsPaused();
    }
}