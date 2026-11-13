using System;
using Game.Core.Abstractions;
using Game.Enums;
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

        private IGameManager _game;

        [Inject]
        public void Construct(IGameManager game)
        {
            _game = game ?? throw new NullReferenceException("game");
        }
        
        private void OnEnable()
        {   
            _game.OnStateChanged += OnStateChanged;

            _restartBtn.onClick.AddListener(RestartGame);
            _startBtn.onClick.AddListener(StartClicked);
        }

        private void OnDisable()
        {   
            _restartBtn.onClick.RemoveAllListeners();
            _startBtn.onClick.RemoveAllListeners();
        }

        private void OnStateChanged(GameState oldState, GameState newState)
        {
            if (newState == GameState.Playing)
                _startBtn.gameObject.SetActive(false);
            else if (newState == GameState.Stopped)
                _restartBtn.gameObject.SetActive(true);
        }

        private void StartClicked()
        {
            _game.StartGame();
        }

        private void RestartGame()
        {
            SceneManager.LoadSceneAsync(0);
        }
    }
}
