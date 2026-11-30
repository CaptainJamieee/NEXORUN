using System;
using Game.Configs;
using Game.Core.Abstractions;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace Game.Systems
{
    public class TouchInputHandler : IInputHandler, IStartable, IDisposable
    {
        public event Action OnUp;
        public event Action OnLeft;
        public event Action OnDown;
        public event Action OnRight;

        public event Action<bool> OnPause;

        private Vector2 _startPosition = Vector2.zero;
        private Vector2 _endPosition = Vector2.zero;
        private double _startTime = 0d;
        private double _endTime = 0d;

        private readonly GameplayActions _actions;
        private readonly InputConfig _config;

        public TouchInputHandler(GameplayActions actions, InputConfig config)
        {   
            if (config == null) throw new NullReferenceException("conifg");

            _config = config;
            _actions = actions ?? throw new NullReferenceException("actions");
        }

        public void Start()
        {   
            _actions.Touch.PrimaryContact.started += OnStartTouchPrimary;
            _actions.Touch.PrimaryContact.canceled += OnEndTouchPrimary;
            
            Application.focusChanged += OnFocusChanged;
            
            _actions.Enable();
        }


        public void Dispose()
        {
            _actions.Disable();
        }

        private void OnStartTouchPrimary(InputAction.CallbackContext context)
        {
            _startPosition = _actions.Touch.PrimaryPosition.ReadValue<Vector2>();
            _startTime = context.startTime;
        }

        private void OnEndTouchPrimary(InputAction.CallbackContext context)
        {
            _endPosition = _actions.Touch.PrimaryPosition.ReadValue<Vector2>();
            _endTime = context.time;
            DetectSwipe();
        }

        private void OnFocusChanged(bool hasFocus)
        {
            if (!hasFocus) OnPause?.Invoke(true);
        }

        private void DetectSwipe()
        {
            if (Vector2.Distance(_startPosition, _endPosition) < _config.minimumSwipeDistance ||
                _endTime - _startTime > _config.maximumSwipeTime) return;

            Vector2 swipe = (_endPosition - _startPosition).normalized;

            if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
            {
                if (swipe.x > 0)
                    OnRight?.Invoke();
                else
                    OnLeft?.Invoke();
            }
            else
            {
                if (swipe.y > 0)
                    OnUp?.Invoke();
                else
                    OnDown?.Invoke();
            }
        }
    }
}