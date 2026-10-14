using System;
using Game.Enums;

namespace Game.Core.Abstractions
{
    public interface IGameManager
    {
        GameState State {get;}
        event Action<GameState, GameState> OnStateChanged;

        void StartGame();
        void StopGame();
        void PauseGame();
        
        bool IsPlaying();
        bool IsPaused();
    }
}