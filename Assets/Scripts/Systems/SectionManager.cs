using System;
using Game.Core.Abstractions;
using UnityEngine;
using VContainer.Unity;

namespace Game.Systems
{
    public class SectionManager : IStartable, ITickable, ISectionManager
    {   
        public float Speed {get => _speed; set => _speed = value;}

        private ISection _currentSection;
        private ISection _previousSection;
        
        private float _speed = 10;
        
        private readonly ISectionFactory _factory;
        private readonly IGameManager _game;

        public SectionManager(ISectionFactory factory, IGameManager game, ISection firstSection)
        {
            _factory = factory ?? throw new NullReferenceException("factory");
            _game = game ?? throw new NullReferenceException("game");
            _currentSection = firstSection ?? throw new NullReferenceException("firstSection");
        }

        public void Start()
        {
            _currentSection.OnLoadNewTriggered += LoadNewSection;
        }

        public void Tick()
        {  
            if (!_game.IsPlaying()) return;

            float movement = Speed * Time.deltaTime;

            if (_currentSection != null)
            {   
                Vector3 position = _currentSection.Position;
                _currentSection.Position = new Vector3(position.x, position.y, position.z - movement);
            }

            if (_previousSection != null)
            {
                Vector3 position = _previousSection.Position;
                _previousSection.Position = new Vector3(position.x, position.y, position.z - movement);
            }
        }

        private void UnloadPreviousSection()
        {   
            _previousSection.Dispose();
            _previousSection = null;
        }

        private void LoadNewSection()
        {   
            _currentSection.OnUnloadPrevTriggered -= UnloadPreviousSection;
            _currentSection.OnLoadNewTriggered -= LoadNewSection;
            _previousSection = _currentSection;
            
            int random = UnityEngine.Random.Range(1,4);
            var section = _factory.SpawnSection($"01", new(-20, -20, -20));
            Vector3 targetEntryWorldPos = _currentSection.ExitWorldPosition;
            Vector3 entryOffsetWorld = section.EntryLocalOffset;
            section.Position = targetEntryWorldPos - entryOffsetWorld;

            _currentSection = section; 
            _currentSection.OnLoadNewTriggered += LoadNewSection;
            _currentSection.OnUnloadPrevTriggered += UnloadPreviousSection;
        }
    }
}