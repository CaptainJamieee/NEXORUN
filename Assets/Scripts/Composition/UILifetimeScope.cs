using Game.Settings;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game
{
    public class UILifetimeScope : LifetimeScope
    {
        [SerializeField] private PlayerCutoffVFX _cutoffVFX;
        [SerializeField] private MainMenuController _mainMenuController;
        [SerializeField] private CinemachineBasicMultiChannelPerlin _noise;

        [SerializeField] private GameSettings _settings;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_cutoffVFX).AsSelf();
            builder.RegisterInstance(_noise).AsSelf();
            builder.RegisterInstance(_settings).AsSelf();
        }
    }
}
