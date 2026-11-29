using System;
using Game.Core.Abstractions;
using Game.Enums;
using Game.Misc;
using UnityEngine;
using VContainer;

namespace Game.Components
{
    public class FirstSection : Section
    {   
        [Header("VFX")]
        [SerializeField] private Transform _floorArea;

        private IVFXManager _vfx;
        private IGameManager _game;

        [Inject]
        public void Construct(IVFXManager vfx, IGameManager game)
        {
            _vfx = vfx ?? throw new NullReferenceException("vfx");
            _game = game ?? throw new NullReferenceException("game");
        }

        public override void OnEnable()
        {
            base.OnEnable();

            _game.OnStateChanged += OnStateChanged;
        }


        public override void OnDisable()
        {
            base.OnDisable();
            
            _game.OnStateChanged -= OnStateChanged;
        }

        private void OnStateChanged(GameState oldState, GameState newState)
        {
            if (oldState == GameState.Inactive && newState == GameState.Playing)
                _vfx.AssimilateSectionCubes(_floorArea, 15, 0.5f, 0.05f);
        }
    }
}
