using Game.Enums;

namespace Game.Core.Abstractions
{
    public interface IGameManager
    {
        GameState State {get;}

        void StartGame();
        void StopGame();
        void PauseGame();
        
        bool IsPlaying();
        bool IsPaused();
    }
}