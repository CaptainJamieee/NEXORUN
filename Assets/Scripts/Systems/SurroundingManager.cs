using System;
using Game.Core.Abstractions;
using UnityEngine;
using VContainer.Unity;

namespace Game.Systems
{
    public class SurroundingManager : IStartable, IDisposable, ITickable
    {   
        public float Speed {get => _speed; set => _speed = value;}

        private ISurrounding _currentSurrounding;
        private ISurrounding _previousSection;

        private float _speed = 5;

        private readonly ISurroundingFactory _factory;
        private readonly IGameManager _game;

        public SurroundingManager(ISurroundingFactory factory, IGameManager game, ISurrounding firstSurrounding)
        {
            _factory = factory ?? throw new NullReferenceException("factory");
            _game = game ?? throw new NullReferenceException("game");
            _currentSurrounding = firstSurrounding ?? throw new NullReferenceException("firstSection");
        }

        public void Start()
        {
            _currentSurrounding.OnLoadNewTriggered += LoadNewSurrounding;

            _game.OnRestartRequested += Restart;
        }

        public void Dispose()
        {
            _game.OnRestartRequested -= Restart;
        }

        public void Tick()
        {
            if (!_game.IsPlaying()) return;

            float movement = Speed * Time.deltaTime;

            if (_currentSurrounding != null)
            {   
                Vector3 position = _currentSurrounding.Position;
                _currentSurrounding.Position = new Vector3(position.x, position.y, position.z - movement);
            }

            if (_previousSection != null)
            {
                Vector3 position = _previousSection.Position;
                _previousSection.Position = new Vector3(position.x, position.y, position.z - movement);
            }
        }

        private void UnloadPreviousSurrounding()
        {   
            _previousSection.Dispose();
            _previousSection = null;
        }

        private void LoadNewSurrounding()
        {   
            _currentSurrounding.OnUnloadPrevTriggered -= UnloadPreviousSurrounding;
            _currentSurrounding.OnLoadNewTriggered -= LoadNewSurrounding;
            _previousSection = _currentSurrounding;
            
            int random = UnityEngine.Random.Range(1,4);
            var surrounding = _factory.SpawnSurrounding($"base", new(-20, -20, -20));
            Vector3 targetEntryWorldPos = _currentSurrounding.ExitWorldPosition;
            Vector3 entryOffsetWorld = surrounding.EntryLocalOffset;
            surrounding.Position = targetEntryWorldPos - entryOffsetWorld;

            _currentSurrounding = surrounding; 
            _currentSurrounding.OnLoadNewTriggered += LoadNewSurrounding;
            _currentSurrounding.OnUnloadPrevTriggered += UnloadPreviousSurrounding;
        }

        private void Restart()
        {
            // Reset speed

            _currentSurrounding.OnUnloadPrevTriggered -= UnloadPreviousSurrounding;
            _currentSurrounding.OnLoadNewTriggered -= LoadNewSurrounding;
            _currentSurrounding.Dispose();
            _previousSection?.Dispose();

            _currentSurrounding = _factory.SpawnSurrounding("base", new(0,6.8f,203));
            _currentSurrounding.OnLoadNewTriggered += LoadNewSurrounding;
            _currentSurrounding.OnUnloadPrevTriggered += UnloadPreviousSurrounding;
        }
    }
}