using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;

namespace Game.Components.Collidable
{
    public class Hitbox : MonoBehaviour, ICollidable
    {   
        [SerializeField] private CollisionResponse _response;
        [SerializeField] private CollisionType _type;

        public CollisionResponse GetResponse() => _response;
        public CollisionType GetCollisionType() => _type;
    }
}