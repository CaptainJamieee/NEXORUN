using VContainer;
using VContainer.Unity;
using UnityEngine;
using Game.Components;
using Game.Configs;
using Game.Editor;
using Unity.Cinemachine;
using Game.Enums;
using Game.Settings;

namespace Game.Composition
{
    public class GameLifetimeScope : LifetimeScope
    {   
        [Header("Components")]
        [SerializeField] private Section _firstSection;
        [SerializeField] private Surrounding _firstSurrounding;
        [SerializeField] private PlayerLocomotion _playerLoco;
        [SerializeField] private PlayerManager _playerManager;
        [SerializeField] private PlayerCollisionHandler _colHandler;

        [Header("Cameras")]
        [SerializeField] private CinemachineCamera _baseCamera;
        [SerializeField] private CinemachineCamera _menuCamera;
        [SerializeField] private CinemachineBasicMultiChannelPerlin _cinNoise;

        [Header("Configs")]
        [SerializeField] private SectionConfig _sectionConfig;
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private VFXConfig _VFXConfig;
        [SerializeField] private InputConfig _inputConfig;
        [SerializeField] private SurroundingConfig _surroundingConfig;
#if UNITY_EDITOR
        [SerializeField] private EditorConfig _editorConfig;
#endif  
        [SerializeField] private GameSettings _settings;

        protected override void Configure(IContainerBuilder builder)
        {   
            CoreInstaller.Install(builder, _playerLoco, _playerManager, _colHandler, _sectionConfig, _playerConfig, _VFXConfig, _inputConfig, _surroundingConfig,
                _firstSection, _settings, _firstSurrounding, _cinNoise, new CameraAggregate{baseCamera = _baseCamera, menuCamera = _menuCamera});

#if UNITY_EDITOR
            switch (_editorConfig.platform)
            {
                case GamePlatform.Mobile:
                    Application.targetFrameRate = 60;
                    _baseCamera.Lens.FieldOfView = 100;
                    MobileInstaller.Install(builder);
                    break;
                case GamePlatform.Desktop:
                    Application.targetFrameRate = 120;
                    _baseCamera.Lens.FieldOfView = 90;
                    DesktopInstaller.Install(builder);
                    break;
            }

#elif UNITY_ANDROID || UNITY_IOS
            Application.targetFrameRate = 60;
            _baseCamera.Lens.FieldOfView = 100;
            MobileInstaller.Install(builder);
#elif UNITY_STANDALONE
            Application.targetFrameRate = 120;
            _baseCamera.Lens.FieldOfView = 80;
            DesktopInstaller.Install(builder);
#endif
        }
    }
}