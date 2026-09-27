using System;
using UnityEngine;

namespace Game.Core.Abstractions
{
    public interface ISection
    {
        Vector3 Position {get; set;}

        Vector3 EntryLocalOffset {get;}
        Vector3 ExitWorldPosition {get;}

        event Action OnLoadNewTriggered;
        event Action OnUnloadPrevTriggered;

        void Dispose();
    }
}