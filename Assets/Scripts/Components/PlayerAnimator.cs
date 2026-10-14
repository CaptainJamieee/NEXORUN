using System;
using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;
using VContainer;

namespace Game.Components
{   
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {   
        private const string SprintMulti = "SprintMulti";
        private const string IsGrounded = "IsGrounded";
        private const string IsCrouching = "IsCrouching";

        [SerializeField] private float _currSprintMulti = 0;

        private Animator _animator;
        private IPlayerLocomotion _locomotion;

        private IGameManager _game;

        [Inject]
        public void Construct(IGameManager game)
        {
            _game = game ?? throw new NullReferenceException("game");
        }

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _locomotion = GetComponent<IPlayerLocomotion>();
        }

        private void OnEnable()
        {
            _locomotion.OnCrouchBegin += OnCrouchBegin;
            _locomotion.OnCrouchEnd += OnCrouchEnd;
            _locomotion.OnIsGroundedChanged += OnGroundedChanged;
            _locomotion.OnLaneSwitchBegin += OnLaneSwitchBegan;
            _locomotion.OnLaneSwitchEnd += OnLaneSwitchEnd;
            _game.OnStateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            _locomotion.OnCrouchBegin -= OnCrouchBegin;
            _locomotion.OnCrouchEnd -= OnCrouchEnd;
            _locomotion.OnIsGroundedChanged -= OnGroundedChanged;
            _game.OnStateChanged -= OnStateChanged;
            _locomotion.OnLaneSwitchBegin -= OnLaneSwitchBegan;
            _locomotion.OnLaneSwitchEnd -= OnLaneSwitchEnd;
        }

        private void OnStateChanged(GameState oldState, GameState newState)
        {
            if (newState == GameState.Playing) _animator.SetFloat(SprintMulti, _currSprintMulti);
            else _animator.SetFloat(SprintMulti, _currSprintMulti = 0);
        }

        private void OnGroundedChanged(bool value)
        {   
            _animator.SetBool(IsGrounded, value);
            _animator.SetFloat(SprintMulti, _currSprintMulti = value ? 1 : 0.2f);
            Debug.Log("GroundedChanging!");
        }

        private void OnCrouchBegin()
        {
            _animator.SetBool(IsCrouching, true);
        }

        private void OnCrouchEnd()
        {
            _animator.SetBool(IsCrouching, false);
        }

        private void OnLaneSwitchEnd()
        {
            //_animator.SetFloat(SprintMulti, _currSprintMulti = 1f);
        }

        private void OnLaneSwitchBegan()
        {
            //_animator.SetFloat(SprintMulti, _currSprintMulti = 0.3f);
        }
    }
}
