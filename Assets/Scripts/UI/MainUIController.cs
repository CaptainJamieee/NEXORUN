using System;
using Game.Abstractions;
using Game.Core.Abstractions;
using Game.Enums;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VContainer;

namespace Game.UI
{
    public class MainUIController : MonoBehaviour
    {   
        [SerializeField] private Button _startBtn;
        [SerializeField] private Button _restartBtn;
        [SerializeField] private Button _quitBtn;
        [SerializeField] private TextMeshProUGUI _scoreTMP;

        private IGameManager _game;
        private IScoreManager _score;

        [Inject]
        public void Construct(IGameManager game, IScoreManager score)
        {
            _game = game ?? throw new NullReferenceException("game");
            _score = score ?? throw new NullReferenceException("score");
        }
        
        private void OnEnable()
        {   
            _game.OnStateChanged += OnStateChanged;
            _score.OnScoreChanged += OnScoreChanged;

            _quitBtn.onClick.AddListener(Quit);
            _restartBtn.onClick.AddListener(RestartGame);
            _startBtn.onClick.AddListener(StartClicked);
        }

        private void OnDisable()
        {   
            _game.OnStateChanged -= OnStateChanged;
            _score.OnScoreChanged += OnScoreChanged;

            _quitBtn.onClick.RemoveAllListeners();
            _restartBtn.onClick.RemoveAllListeners();
            _startBtn.onClick.RemoveAllListeners();
        }

        private void OnStateChanged(GameState oldState, GameState newState)
        {
            if (newState == GameState.Playing)
            {
                _startBtn.gameObject.SetActive(false);
                _quitBtn.gameObject.SetActive(false);
            }
            else if (newState == GameState.Stopped)
            {
                _restartBtn.gameObject.SetActive(true);
                _quitBtn.gameObject.SetActive(true);
            }

        }

        private void OnScoreChanged(int newScore)
        {
            _scoreTMP.text = $"Score: {newScore}";
        }

        private void StartClicked()
        {
            _game.StartGame();
        }

        private void RestartGame()
        {
            SceneManager.LoadSceneAsync(0);
        }

        private void Quit()
        {
            Application.Quit();
        }
    }
}
