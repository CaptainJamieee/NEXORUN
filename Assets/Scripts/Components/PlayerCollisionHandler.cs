using System;
using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;

namespace Game.Components
{   
    [RequireComponent(typeof(Collider))]
    public class PlayerCollisionHandler : MonoBehaviour, ICollisionNotification
    {   
        public event Action<CollisionType> OnHitStumble;
        public event Action<CollisionType> OnHitFatal;
        public event Action<CollisionType> OnHitIgnore;
        
        private Collider _collider;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out ICollidable collidable)) return;
        
            var type = ClassifyCollision(other);
            HandleCollision(collidable, type);
        }

        private CollisionType ClassifyCollision(Collider other)
        {
            Vector3 min = other.bounds.min;
            Vector3 max = other.bounds.max;
            Vector3 center = _collider.bounds.center;
            float shrink = 0.1f;

            bool aligned = center.x - shrink > min.x &&
                center.x + shrink < max.x;

            return aligned ? CollisionType.Center : CollisionType.Side;
        }

        private void HandleCollision(ICollidable collidable, CollisionType type)
        {
            var response = collidable.GetResponse(type);

            switch (response)
            {   
                case CollisionResponse.Ignore:
                    Debug.Log("Ignore");
                    OnHitIgnore?.Invoke(type);
                    return;
                case CollisionResponse.Stumble:
                    Debug.Log("Stumble");
                    OnHitStumble?.Invoke(type);
                    return;
                case CollisionResponse.Fatal:
                    Debug.Log("Fatal");
                    OnHitFatal?.Invoke(type);
                    return;
                default:
                    return;
            }
        }
    }
}
    