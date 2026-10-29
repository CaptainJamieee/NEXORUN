using DG.Tweening;
using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;
using VContainer;

namespace Game
{
    public class Test_fadeIn : MonoBehaviour
    {
        private Renderer myRenderer;
        private Material myMaterial;

        private IGameManager _game;

        [Inject]
        public void Construct(IGameManager gameManager)
        {
            _game = gameManager;
        }

        void Start()
        {
            // 1. Get the Renderer component attached to this GameObject
            myRenderer = GetComponent<Renderer>();

            // 2. Get the material instance (this duplicates the material for this object only)
            myMaterial = myRenderer.material;

            _game.OnStateChanged += StateChanged;
        }

        void StateChanged(GameState _, GameState state)
        {
            if (state != GameState.Playing) return;


            myMaterial.DOFloat(1.1f, "_CutoffHeight", 1f);
        }
    }
}
