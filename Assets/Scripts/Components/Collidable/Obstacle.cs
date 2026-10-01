using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;

namespace Game.Components.Collidable
{
    public class Obstacle : MonoBehaviour, ICollidable
    {
        public CollisionResponse GetResponse(CollisionType type)
        {
            return type switch {
                CollisionType.Center => CollisionResponse.Fatal,
                CollisionType.Side => CollisionResponse.Stumble,
                _ => CollisionResponse.Ignore
            };
        }
    }
}