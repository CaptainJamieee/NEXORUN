using System;
using UnityEngine;

namespace Game.Core.Abstractions
{
    public interface IInputHandler
    {   
        event Action OnUp;
        event Action OnLeft;
        event Action OnDown;
        event Action OnRight;
        
        event Action<bool> OnPause;
    }
}