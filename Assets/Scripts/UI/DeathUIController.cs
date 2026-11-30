using System;
using Game.Abstractions;
using Game.Core.Abstractions;
using Game.Enums;
using ImprovedTimers;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VContainer;

namespace Game.UI
{
    [RequireComponent(typeof(Canvas))]
    public class DeathUIController : MonoBehaviour
    {   
        [Header("TMP")]
        [SerializeField] private TextMeshProUGUI _scoreTMP;
        [SerializeField] private TextMeshProUGUI _bestTMP;

        [Header("Buttons")]
        [SerializeField] private Button _tryAgainBtn;
        [SerializeField] private Button _giveUpBtn;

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

            _tryAgainBtn.onClick.AddListener(OnTryAgain);
            _giveUpBtn.onClick.AddListener(GiveUp);
        }

        private void OnDisable()
        {            
            _game.OnStateChanged -= StateChanged;

            _tryAgainBtn.onClick.RemoveAllListeners();
            _giveUpBtn.onClick.RemoveAllListeners();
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

        private void GiveUp()
        {
            SceneManager.LoadSceneAsync("Menu");
        }

        private void OnTryAgain()
        {
            _game.RestartGame();
            _canvas.enabled = false;
        }
    }
}
