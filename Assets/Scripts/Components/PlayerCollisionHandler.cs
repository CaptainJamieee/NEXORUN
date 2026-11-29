using System;
using Game.Abstractions;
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
            if (other.TryGetComponent(out ICollidable collidable))
                HandleCollidable(collidable);

            if (other.TryGetComponent(out IPickupable pickupable))
                HandlePickupables(pickupable);

        }

        private void HandlePickupables(IPickupable pickupable)
        {
            Debug.Log("PICKUPABLE!");
        }

        private void HandleCollidable(ICollidable collidable)
        {
            if (HasGrace) return;
        
            var type = collidable.GetCollisionType();

            switch (collidable.GetResponse())
            {
                case CollisionResponse.Stumble:
                    OnHitStumble?.Invoke(type);

                    _graceTimer.Reset(_graceDuration);
                    _graceTimer.Start();
                    break;
                case CollisionResponse.Fatal:
                    OnHitFatal?.Invoke(type);
                    break;
                default:
                    break;
            }
        }
    }
}
    