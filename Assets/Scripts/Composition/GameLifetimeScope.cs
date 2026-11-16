using Game.Core.Abstractions;
using Game.Systems;
using VContainer;
using VContainer.Unity;
using UnityEngine;
using Game.Components;
using Game.Configs;
using Game.Factories;
using Game;
using Game.Editor;
using Unity.Cinemachine;

namespace Game.Composition
{
    public class GameLifetimeScope : LifetimeScope
    {   
        [Header("Components")]
        [SerializeField] private Section _firstSection;
        [SerializeField] private PlayerLocomotion _playerLoco;
        [SerializeField] private PlayerManager _playerManager;
        [SerializeField] private CinemachineCamera _baseCamera;

        [Header("Configs")]
        [SerializeField] private SectionConfig _sectionConfig;
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private VFXConfig _VFXConfig;
        [SerializeField] private InputConfig _inputConfig;
#if UNITY_EDITOR
        [SerializeField] private EditorConfig _editorConfig;
#endif

        protected override void Configure(IContainerBuilder builder)
        {   
            CoreInstaller.Install(builder, _playerLoco, _playerManager, _sectionConfig, _playerConfig, _VFXConfig, _inputConfig, _firstSection);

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
                    _baseCamera.Lens.FieldOfView = 80;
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