using Game.Abstractions;
using Game.Core.Abstractions;
using Game.Factories;
using Game.Systems;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Composition
{
    public static class CoreInstaller
    {
        public static void Install(IContainerBuilder builder, params object[] instances)
        {   
            // Singletons
            builder.Register<GameplayActions>(Lifetime.Singleton);
            builder.Register<SectionFactory>(Lifetime.Singleton).As<ISectionFactory>();
            builder.Register<SurroundingFactory>(Lifetime.Scoped).As<ISurroundingFactory>();

            // Entry points
            builder.RegisterEntryPoint<GameManager>(Lifetime.Singleton).As<IGameManager>();
            builder.RegisterEntryPoint<SectionManager>(Lifetime.Scoped);
            builder.RegisterEntryPoint<SurroundingManager>(Lifetime.Scoped);
            builder.RegisterEntryPoint<VFXManager>(Lifetime.Scoped).As<IVFXManager>();
            builder.RegisterEntryPoint<CameraManager>(Lifetime.Singleton).As<ICameraManager>();
            builder.RegisterEntryPoint<ScoreManager>(Lifetime.Singleton).As<IScoreManager>();

            // Instances
            foreach (var instance in instances)
            {   
                builder.RegisterInstance(instance).AsImplementedInterfaces().AsSelf();
            }
        }
    }
}