using System;
using Game.Enums;

namespace Game.Core.Abstractions
{
    public interface ICollisionNotification
    {
        event Action<CollisionType> OnHitStumble;
        event Action<CollisionType> OnHitFatal;
        event Action<CollisionType> OnHitIgnore;
    }
}