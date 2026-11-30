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
            _game.OnRestartRequested += Restart;
        }

        public void Tick()
        {   
            if (!_game.IsPlaying()) return;

            float delta = Time.deltaTime;

            UpdateScore(delta);
        }

        public void Dispose()
        {
            _game.OnRestartRequested -= Restart;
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

        private void Restart()
        {
            _score = 0;
            _trueScore = 0;
            OnScoreChanged?.Invoke(0);
        }
    }
}