using Game.Core.Abstractions;
using Game.Systems;
using VContainer;
using VContainer.Unity;
using UnityEngine;
using Game.Components;
using Game.Configs;
using Game.Factories;
using Game;

public class GameLifetimeScope : LifetimeScope
{   
    [SerializeField] private PlayerLocomotion _playerLoco;
    [SerializeField] private PlayerAnimator _playerAnim;
    [SerializeField] private PlayerManager _playerManager;
    [SerializeField] private SectionConfig _sectionConfig;
    [SerializeField] private PlayerConfig _playerConfig;
    [SerializeField] private VFXConfig _VFXConfig;
    [SerializeField] private InputConfig _inputConfig;
    [SerializeField] private Section _firstSection;


    protected override void Configure(IContainerBuilder builder)
    {   
        Application.targetFrameRate = 60; // TARGET // PC: 120FPS, MOBILE: 60FPS

        builder.Register<GameplayActions>(Lifetime.Singleton);
        builder.Register<SectionFactory>(Lifetime.Singleton).As<ISectionFactory>();
        builder.Register<GameManager>(Lifetime.Singleton).As<IGameManager>();

        // Entry points
        builder.RegisterEntryPoint<KeyboardInputHandler>(Lifetime.Scoped).As<IInputHandler>();
        builder.RegisterEntryPoint<SectionManager>(Lifetime.Scoped);
        builder.RegisterEntryPoint<VFXManager>(Lifetime.Scoped).As<IVFXManager>();

        // Instances
        builder.RegisterInstance(_playerLoco).As<IPlayerLocomotion>();
        builder.RegisterInstance(_playerManager).As<IPlayerFlags, IPlayerNotification>();
        builder.RegisterInstance(_sectionConfig);
        builder.RegisterInstance(_playerConfig);
        builder.RegisterInstance(_VFXConfig);  
        builder.RegisterInstance(_inputConfig);
        builder.RegisterInstance(_firstSection).As<ISection>();
    }
}
