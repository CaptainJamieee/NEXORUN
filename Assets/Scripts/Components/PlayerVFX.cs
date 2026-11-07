using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Core.Abstractions;
using Game.Enums;
using UnityEngine;
using VContainer;

namespace Game.Components
{   
    public class PlayerVFX : MonoBehaviour
    {
        [SerializeField] private List<Renderer> _renderers;
        
        // TWEENS
        private Dictionary<Renderer, Sequence> _damagedSequences = new();
        private Tween _cutoffTween;

        // KEYWORDS & PROPERTIES
        private const string RAINBOW_OUTLINE = "_RAINBOW_OUTLINE";
        private const string CutoffHeight = "_CutoffHeight";
        private const string EdgeColor = "_EdgeColor";

        [SerializeField] [ColorUsage(true, true)] private Color _baseColor = new(1, 1, 1, 0);
        [SerializeField] [ColorUsage(true, true)] private Color _stunColor = new(1, 1, 1, 0);

        private IPlayerNotification _notification;
        private IGameManager _game;
        
        [Inject]
        public void Construct(IPlayerNotification notification, IGameManager game)
        {
            _notification = notification ?? throw new NullReferenceException("notification");
            _game = game ?? throw new NullReferenceException("game");
        }

        private void Awake()
        {
            ChangeCutoff(-1.15f);
            SetRainbow(false);
            ChangeAllEdgeColor(_baseColor, 0);
        }

        private void OnEnable()
        {
            _notification.OnStumble += OnDamage;
            _notification.OnRecovered += OnRecovered;
            _notification.OnStunEnd += OnStunEnd;
            _notification.OnDeath += OnDeath;
            _game.OnStateChanged += OnStateChanged;
        }

        [ExecuteInEditMode]
        public void ToggleRainbow()
        {
            foreach (var r in _renderers)
            {
                var mat = r.sharedMaterial;
                
                if (mat.IsKeywordEnabled(RAINBOW_OUTLINE))
                    mat.DisableKeyword(RAINBOW_OUTLINE);
                else
                    mat.EnableKeyword(RAINBOW_OUTLINE);
            }
        }

        private void SetRainbow(bool value)
        {
            foreach (var r in _renderers)
            {
                var mat = r.sharedMaterial;
                
                if (value)
                    mat.EnableKeyword(RAINBOW_OUTLINE);
                else
                    mat.DisableKeyword(RAINBOW_OUTLINE);
            }
        }

        [ExecuteInEditMode]
        public void TweenCutoff(float endValue, float duration)
        {
            foreach (var r in _renderers)
            {
                var mat = r.sharedMaterial;

                _cutoffTween = mat.DOFloat(endValue, CutoffHeight, duration);
            }
        }

        [ExecuteInEditMode]
        public void ChangeCutoff(float value)
        {
            foreach (var r in _renderers)
            {
                var mat = r.sharedMaterial;
                mat.SetFloat(CutoffHeight, value);
            }
        }

        private void Assimilate(float duration = 1)
        {
            TweenCutoff(1, duration);
        }

        private void Dissimilate(float duration = 1)
        {
            TweenCutoff(-1.15f, duration);
        }

        private void ChangeAllEdgeColor(Color color, float duration = 0.1f)
        {
            foreach (var r in _renderers)
            {
                var mat = r.sharedMaterial;
            
                ChangeEdgeColor(mat, color, duration);
            }
        }

        private void ChangeEdgeColor(Material mat, Color color, float duration = 0.1f)
        {
            mat.DOColor(color, EdgeColor, duration);
        }

        private void OnDamage()
        {   
            foreach (var r in _renderers)
            {
                var mat = r.sharedMaterial;
                
                if (!_damagedSequences.TryGetValue(r, out var seq))
                    _damagedSequences[r] = CreateOnDamageSequence(mat);
                
                _cutoffTween?.Kill();
                seq?.Restart();
                ChangeEdgeColor(mat, _stunColor);
            }
        }

        private void OnRecovered()
        {   
            foreach (var pair in _damagedSequences)
            {
                var seq = pair.Value;
                seq?.Pause();
            }

            Assimilate();
        }

        private void OnStunEnd()
        {
            ChangeAllEdgeColor(_baseColor);
        }

        private void OnDeath(CollisionType type)
        {
            foreach (var pair in _damagedSequences)
            {
                var seq = pair.Value;
                seq?.Pause();
            }

            Dissimilate(0.5f);
        }

        private void OnStateChanged(GameState oldState, GameState newState)
        {
            if (oldState == GameState.Inactive && newState == GameState.Playing)
            {
                Assimilate();
            }
        }

        Sequence CreateOnDamageSequence(Material mat)
        {
            var sequence = DOTween.Sequence();
            sequence.Append(mat.DOFloat(0.2f, CutoffHeight, 0.2f).SetEase(Ease.OutQuad));
            sequence.Append(mat.DOFloat(0.5f, CutoffHeight, 1.5f).SetEase(Ease.InOutSine).SetLoops(int.MaxValue, LoopType.Yoyo));

            return sequence;
        }
    }
}
