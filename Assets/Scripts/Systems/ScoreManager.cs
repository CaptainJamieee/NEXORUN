using System;
using Game.Abstractions;
using Game.Core.Abstractions;
using UnityEngine;
using VContainer.Unity;

namespace Game.Systems
{
    public class ScoreManager : IScoreManager, IStartable, ITickable, IDisposable
    {
        public int Score => _score;
        
        public event Action<int> OnScoreChanged;

        private int _score = 0;
        private float _trueScore = 0f;

        private readonly IGameManager _game;

        public ScoreManager(IGameManager game)
        {
            _game = game ?? throw new NullReferenceException("game");
        }

        #region Lifecycle
        public void Start()
        {
        
        }

        public void Tick()
        {   
            float delta = Time.deltaTime;

            if (_game.IsPlaying())
            {
                UpdateScore(delta);
            }
        }

        public void Dispose()
        {
            
        }
        #endregion

        private void UpdateScore(float delta)
        {
            float lastScore = _score;

            _trueScore += delta;
            _score = (int)_trueScore;

            if (_score != lastScore)
                OnScoreChanged?.Invoke(_score);
        }
    }
}