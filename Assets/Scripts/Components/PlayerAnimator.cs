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
        private const string Roll = "Roll";

        [SerializeField] private float _currSprintMulti = 1;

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
            _locomotion.OnCrouchImpulse += OnCrouchImpulse;
            _locomotion.OnIsGroundedChanged += OnGroundedChanged;
            _game.OnStateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            _locomotion.OnCrouchBegin -= OnCrouchBegin;
            _locomotion.OnCrouchEnd -= OnCrouchEnd;
            _locomotion.OnCrouchImpulse -= OnCrouchImpulse;
            _locomotion.OnIsGroundedChanged -= OnGroundedChanged;
            _game.OnStateChanged -= OnStateChanged;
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
        }

        private void OnCrouchBegin()
        {
            _animator.SetBool(IsCrouching, true);
        }

        private void OnCrouchEnd()
        {
            _animator.SetBool(IsCrouching, false);
        }

        private void OnCrouchImpulse()
        {
            _animator.SetTrigger(Roll);
        }
    }
}
