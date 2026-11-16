using System;
using Game.Core.Abstractions;
using Game.Enums;
using Unity.Cinemachine;
using VContainer.Unity;

namespace Game.Systems
{
    public class CameraManager : ICameraManager, IStartable
    {   
        public CameraType CurrentType => _currentType;

        private CameraType _currentType = CameraType.Base;

        private CinemachineCamera _currentCamera;
        private CinemachineCamera _baseCamera;
        private CinemachineCamera _testCamera;

        private readonly CinemachineBrain _brain;

        public CameraManager(CinemachineBrain brain, CameraAggregate aggregate)
        {   
            if (brain == null) throw new NullReferenceException("brain");
            if (aggregate.baseCamera == null) throw new NullReferenceException("baseCamera");
            if (aggregate.testCamera == null) throw new NullReferenceException("testCamera");

            _brain = brain;
            _baseCamera = aggregate.baseCamera;
            _testCamera = aggregate.testCamera;
        }

        public void Start()
        {
            _currentCamera = _baseCamera;
        }

        public void SwitchCamera(CameraType cameraType)
        {
            if (_currentType == cameraType) return;

            if (!GetCamera(cameraType, out var camera))
                throw new ArgumentException($"No camera of type {cameraType} found!");

            _currentCamera.gameObject.SetActive(false);
            camera.gameObject.SetActive(true);

            _currentCamera = camera;
            _currentType = cameraType;
        }

        private bool GetCamera(CameraType cameraType, out CinemachineCamera camera)
        {   
            camera = null;

            switch (cameraType)
            {
                case CameraType.Base:
                    camera = _baseCamera;
                    return true;
                case CameraType.Test:
                    camera = _testCamera;
                    return true;
            }

            return false;
        }
    }
}