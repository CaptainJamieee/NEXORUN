using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;

namespace Game.Components.Collidable
{
    public class Obstacle : MonoBehaviour, ICollidable
    {   
        [SerializeField] private CollisionResponse _centerHit;
        [SerializeField] private CollisionResponse _sideHit;
        [SerializeField] private CollisionType _forceCollisionType;

        public CollisionResponse GetResponse(CollisionType type)
        {
            return type switch {
                CollisionType.Center => _centerHit,
                CollisionType.Side => _sideHit,
                _ => CollisionResponse.Ignore
            };
        }

        public CollisionType GetForcedColType(out CollisionType type)
        {
            return type = _forceCollisionType;
        }
    }
}