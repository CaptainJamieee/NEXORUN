using System;
using Game.Core.Abstractions;
using Game.Enums;
using ImprovedTimers;
using UnityEngine;

namespace Game.Components
{   
    [RequireComponent(typeof(Collider))]
    public class PlayerCollisionHandler : MonoBehaviour, ICollisionNotification
    {   
        public bool HasGrace => _graceTimer.IsRunning;

        public event Action<CollisionType> OnHitStumble;
        public event Action<CollisionType> OnHitFatal;
        public event Action<CollisionType> OnHitIgnore;

        private CountdownTimer _graceTimer;
        private float _graceDuration = 0.35f;
        
        private Collider _collider;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
        }

        private void Start()
        {
            _graceTimer = new(_graceDuration);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out ICollidable collidable)) return;
            if (HasGrace) return;
        
            var type = ClassifyCollision(other);
            if (type == CollisionType.None) return;

            HandleCollision(collidable, type);
        }

        private CollisionType ClassifyCollision(Collider other)
        {
            Vector3 min = other.bounds.min;
            Vector3 max = other.bounds.max;
            Vector3 center = _collider.bounds.center;
            float shrink = 0.1f;

            if (max.y < center.y - _collider.bounds.extents.y) return CollisionType.None;
            
            bool aligned = center.x - shrink > min.x &&
                center.x + shrink < max.x;

            return aligned ? CollisionType.Center : CollisionType.Side;
        }

        private void HandleCollision(ICollidable collidable, CollisionType type)
        {   
            if (collidable.GetForcedColType(out var forcedType) != CollisionType.None)
            {
                type = forcedType;
            }
    
            var response = collidable.GetResponse(type);

            switch (response)
            {   
                case CollisionResponse.Ignore:
                    OnHitIgnore?.Invoke(type);
                    return;
                case CollisionResponse.Stumble:

                    _graceTimer.Reset();
                    _graceTimer.Start();
                    
                    OnHitStumble?.Invoke(type);
                    return;
                case CollisionResponse.Fatal:

                    OnHitFatal?.Invoke(type);
                    return;
                default:
                    return;
            }
        }
    }
}
    