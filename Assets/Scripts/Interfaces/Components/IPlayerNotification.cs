using System;
using Game.Enums;

namespace Game.Core.Abstractions
{
    public interface IPlayerNotification
    {
        public event Action OnStumble;
        public event Action<CollisionType> OnDeath;
    }
}