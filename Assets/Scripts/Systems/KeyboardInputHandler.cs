using System;
using Game.Core.Abstractions;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace Game.Systems
{
    public class KeyboardInputHandler : IInputHandler, IStartable, IDisposable
    {
        public event Action OnUp;
        public event Action OnLeft;
        public event Action OnDown;
        public event Action OnRight;

        public event Action<bool> OnPause;

        private readonly GameplayActions _actions;

        public KeyboardInputHandler(GameplayActions actions)
        {
            _actions = actions ?? throw new NullReferenceException("actions");
        }

        public void Start()
        {
            _actions.Keyboard.Up.performed += MoveUp;
            _actions.Keyboard.Left.performed += MoveLeft;
            _actions.Keyboard.Down.performed += MoveDown;
            _actions.Keyboard.Right.performed += MoveRight;

            _actions.Keyboard.Pause.performed += Pause;
            Application.focusChanged += OnFocusChanged;
            
            _actions.Enable();
        }

        private void MoveRight(InputAction.CallbackContext context)
        {
            OnRight?.Invoke();
        }

        private void MoveDown(InputAction.CallbackContext context)
        {
            OnDown?.Invoke();
        }

        private void MoveLeft(InputAction.CallbackContext context)
        {
            OnLeft?.Invoke();
        }

        private void MoveUp(InputAction.CallbackContext context)
        {
            OnUp?.Invoke();
        }

        private void Pause(InputAction.CallbackContext context)
        {
            OnPause?.Invoke(false);
        }

        private void OnFocusChanged(bool hasFocus)
        {
            if (!hasFocus) OnPause?.Invoke(true);
        }

        public void Dispose()
        {
            _actions.Disable();
        }
    }
}