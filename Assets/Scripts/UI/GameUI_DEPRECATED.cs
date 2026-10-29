using System;
using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;

// DEPRECATED

namespace Game.UI
{   
    [RequireComponent(typeof(PanelRenderer))]
    public class GameUI : MonoBehaviour
    {   
        private int _panelVersion = -1; 

        private PanelRenderer _panel;
        private IGameManager _game;

        [Inject]
        public void Construct(IGameManager game)
        {
            _game = game ?? throw new NullReferenceException("game");
        }

        #region Unity Lifecycle
        private void Awake()
        {
            _panel = GetComponent<PanelRenderer>();
        }

        private void OnEnable()
        {
            _panel.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDisable()
        {
            _panel.UnregisterUIReloadCallback(OnUIReload);
        }
        #endregion

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            // Early exit if the UI re-triggered without a structural change
            if (_panelVersion == version) return;
            _panelVersion = version;

            var startButton = root.Q<Button>("start-button");
            startButton.clicked += StartGame;
        }

        private void StartGame()
        {
            Debug.Log("Start game!");
            _game.StartGame();
        }
    }
}
