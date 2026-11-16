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
            builder.Register<GameManager>(Lifetime.Singleton).As<IGameManager>();

            // Entry points
            builder.RegisterEntryPoint<SectionManager>(Lifetime.Scoped);
            builder.RegisterEntryPoint<VFXManager>(Lifetime.Scoped).As<IVFXManager>();
            builder.RegisterEntryPoint<CameraManager>(Lifetime.Singleton).As<ICameraManager>();

            // Instances
            foreach (var instance in instances)
            {   
                builder.RegisterInstance(instance).AsImplementedInterfaces().AsSelf();
            }
        }
    }
}