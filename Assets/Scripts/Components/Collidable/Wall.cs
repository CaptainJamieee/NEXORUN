using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;

namespace Game.Components.Collidable
{
    public class Wall : MonoBehaviour, ICollidable
    {
        public CollisionResponse GetResponse(CollisionType type)
        {
            return type switch {
                CollisionType.Center => CollisionResponse.Stumble,
                CollisionType.Side => CollisionResponse.Stumble,
                _ => CollisionResponse.Ignore
            };
        }
    }
}