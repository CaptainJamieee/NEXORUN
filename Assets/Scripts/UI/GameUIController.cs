using System;
using DG.Tweening;
using Game.Abstractions;
using Game.Core.Abstractions;
using Game.Enums;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Game.UI
{
    public class GameUIController : MonoBehaviour
    {   
        [Header("Rects")]
        [SerializeField] private RectTransform _scoreHolder;
        [SerializeField] private RectTransform _settingsHolder;
        
        [Header("Score")]
        [SerializeField] private TextMeshProUGUI _scoreTMP;

        [Header("Settings")]
        [SerializeField] private Button _settingsBtn;
        
        private IScoreManager _score;
        private IGameManager _game;

        [Inject] public void Construct(IScoreManager score, IGameManager game)
        {
            _score = score ?? throw new NullReferenceException("score");
            _game = game ?? throw new NullReferenceException("game");
        }

        private void Start()
        {
            OpenUI(0.3f, 1.3f);
        }

        private void OnEnable()
        {
            _score.OnScoreChanged += ScoreChanged;
            _game.OnStateChanged += StateChanged;

            _settingsBtn.onClick.AddListener(SettingsClicked);
        }


        private void OnDisable()
        {   
            _score.OnScoreChanged -= ScoreChanged;
            _game.OnStateChanged -= StateChanged;

            _settingsBtn.onClick.RemoveAllListeners();
        }

        private void OpenUI(float duration = 0.3f, float delay = 0f)
        {
            _scoreHolder.DOLocalMoveY(-130f, duration).SetRelative().SetDelay(delay);
            _settingsHolder.DOMoveX(100, duration).SetDelay(delay);
        }

        private void CloseUI(float duration = 0.3f, float delay = 0f)
        {
            _scoreHolder.DOLocalMoveY(130f, duration).SetRelative().SetDelay(delay);
            _settingsHolder.DOMoveX(-30, duration).SetDelay(delay);
        }

        private void ScoreChanged(int score)
        {
            _scoreTMP.text = score.ToString();
        }

        private void SettingsClicked()
        {
            _game.PauseGame();
        }

        private void StateChanged(GameState oldState, GameState newState)
        {
            if (oldState == GameState.Playing)
                CloseUI(0.1f);
            else if ((oldState == GameState.Paused || oldState == GameState.Stopped) && newState == GameState.Playing)
                OpenUI(0.1f);
        }
    }
}
