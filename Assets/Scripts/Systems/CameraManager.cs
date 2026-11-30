using System;
using DG.Tweening;
using Game.Core.Abstractions;
using Game.Enums;
using Game.Settings;
using ImprovedTimers;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace Game.Systems
{
    public class CameraManager : ICameraManager, IStartable, IDisposable
    {   
        public Enums.CameraType CurrentType => _currentType;

        private Enums.CameraType _currentType = Enums.CameraType.Menu;

        private CinemachineCamera _currentCamera;
        private CinemachineCamera _baseCamera;
        private CinemachineCamera _menuCamera;

        private readonly CinemachineBasicMultiChannelPerlin _noise;
        private readonly IGameManager _game;
        private readonly GameSettings _settings;

        public CameraManager(CinemachineBasicMultiChannelPerlin noise, CameraAggregate aggregate, IGameManager game, GameSettings settings)
        {   
            if (noise == null) throw new NullReferenceException("noise");
            if (aggregate.baseCamera == null) throw new NullReferenceException("baseCamera");
            if (aggregate.menuCamera == null) throw new NullReferenceException("testCamera");
            if (settings == null) throw new NullReferenceException("settings");

            _noise = noise;
            _baseCamera = aggregate.baseCamera;
            _menuCamera = aggregate.menuCamera;
            _game = game ?? throw new NullReferenceException("game");
            _settings = settings;
        }

        public void Start()
        {
            _currentCamera = _menuCamera;
            _noise.enabled =!_settings.ReduceMotionSickness;
            _game.OnStateChanged += StateChanged;

            var timer = new CountdownTimer(0.05f);
            timer.OnTimerStop += () =>
            {
                SwitchCamera(Enums.CameraType.Base);
                timer.Dispose();
            };
            timer.Start();
            

            var startTimer = new CountdownTimer(0.65f);
            startTimer.OnTimerStop += () =>
            {
                _game.StartGame();
                startTimer.Dispose();
            };
            startTimer.Start();
        }


        public void Dispose()
        {
            
        }

        public void SwitchCamera(Enums.CameraType cameraType)
        {
            if (_currentType == cameraType) return;

            if (!GetCamera(cameraType, out var camera))
                throw new ArgumentException($"No camera of type {cameraType} found!");

            _currentCamera.gameObject.SetActive(false);
            camera.gameObject.SetActive(true);

            _currentCamera = camera;
            _currentType = cameraType;
        }

        private bool GetCamera(Enums.CameraType cameraType, out CinemachineCamera camera)
        {   
            camera = null;

            switch (cameraType)
            {
                case Enums.CameraType.Base:
                    camera = _baseCamera;
                    return true;
                case Enums.CameraType.Menu:
                    camera = _menuCamera;
                    return true;
            }

            return false;
        }

        private void StateChanged(GameState oldState, GameState newState)
        {
            if (oldState == GameState.Playing && newState == GameState.Stopped)
            {
                DOTween.To(() => _noise.AmplitudeGain, x => _noise.AmplitudeGain = x, 0, 1f);
            }
        }
    }
}