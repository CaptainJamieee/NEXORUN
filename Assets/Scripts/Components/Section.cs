using System;
using Game.Core.Abstractions;
using Game.Misc;
using UnityEngine;

namespace Game.Components
{
    public class Section : MonoBehaviour, ISection
    {
        public event Action OnLoadNewTriggered;     
        public event Action OnUnloadPrevTriggered;

        public Vector3 Position { get => _targetPos; set {
                _targetPos = value;
                if (_transform != null) transform.position = _targetPos;
            }
        }

        public Vector3 EntryLocalOffset => _entryPoint.localPosition;
        public Vector3 ExitWorldPosition => _exitPoint.position;

        [SerializeField] private Transform _entryPoint;
        [SerializeField] private Transform _exitPoint;

        private Vector3 _targetPos;

        private Transform _transform;

        [SerializeField] private TriggerRelay _loadNewRelay;
        [SerializeField] private TriggerRelay _unloadPrevRelay;
        
        #region Unity Runtime
        private void Awake()
        {
            _transform = transform;
            _targetPos = _transform.position;
        }

        public virtual void OnEnable()
        {
            _loadNewRelay.OnRelayTriggerEnter += RequestLoadNew;
            _unloadPrevRelay.OnRelayTriggerEnter += RequestUnloadPrevious;
        }

        public virtual void OnDisable()
        {
            _loadNewRelay.OnRelayTriggerEnter -= RequestLoadNew;
            _unloadPrevRelay.OnRelayTriggerEnter -= RequestUnloadPrevious;
        }
        #endregion

        private void RequestLoadNew(Collider other)
        {
            OnLoadNewTriggered?.Invoke();
        }

        private void RequestUnloadPrevious(Collider other)
        {
            OnUnloadPrevTriggered?.Invoke();
        }

        public void Dispose()
        {   
            if (this == null || gameObject.IsDestroying()) return;

            _transform = null;
            Destroy(gameObject);
        }
    }
}
