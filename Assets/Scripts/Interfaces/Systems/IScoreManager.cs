using System;

namespace Game.Abstractions
{
    public interface IScoreManager
    {
        int Score {get;}

        event Action<int> OnScoreChanged;
    }
}