using System;
using Game.Abstractions;
using Game.Core.Abstractions;
using Game.Enums;
using ImprovedTimers;
using TMPro;
using UnityEngine;
using VContainer;

namespace Game.UI
{
    [RequireComponent(typeof(Canvas))]
    public class DeathUIController : MonoBehaviour
    {   
        [SerializeField] private TextMeshProUGUI _scoreTMP;
        [SerializeField] private TextMeshProUGUI _bestTMP;

        private IGameManager _game;
        private IScoreManager _score;
        private Canvas _canvas;

        [Inject]
        public void Construct(IGameManager game, IScoreManager score)
        {
            _game = game ?? throw new NullReferenceException("game");
            _score = score ?? throw new NullReferenceException("score");
        }

        private void Awake()
        {
            _canvas = GetComponent<Canvas>();
            _canvas.enabled = false;
        }

        private void OnEnable()
        {
            _game.OnStateChanged += StateChanged;
        }

        private void OnDisable()
        {            
            _game.OnStateChanged -= StateChanged;
        }

        private void StateChanged(GameState oldState, GameState newState)
        {
            if (oldState == GameState.Playing && newState == GameState.Stopped)
            {   
                _scoreTMP.text = $"SCORE: {_score.Score}";
                _bestTMP.text = $"BEST: {_score.Score} (untracked)";

                var timer = new CountdownTimer(0.5f);
                timer.OnTimerStop += () =>
                {
                    _canvas.enabled = true;
                    timer.Dispose();
                };
                timer.Start();
            }
        }
    }
}
