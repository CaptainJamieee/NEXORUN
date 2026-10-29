using System;
using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Game.UI
{
    public class MainUIController : MonoBehaviour
    {   
        [SerializeField] private Button _startBtn;

        private IGameManager _game;

        [Inject]
        public void Construct(IGameManager game)
        {
            _game = game ?? throw new NullReferenceException("game");
        }
        
        private void OnEnable()
        {   
            _game.OnStateChanged += OnStateChanged;

            _startBtn.onClick.AddListener(StartClicked);
        }

        private void OnDisable()
        {
            _startBtn.onClick.RemoveAllListeners();
        }

        private void OnStateChanged(GameState oldState, GameState newState)
        {
            if (newState == GameState.Playing)
                _startBtn.gameObject.SetActive(false);
        }

        private void StartClicked()
        {
            _game.StartGame();
        }
    }
}
