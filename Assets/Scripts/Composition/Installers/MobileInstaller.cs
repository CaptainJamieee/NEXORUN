using Game.Core.Abstractions;
using Game.Systems;
using VContainer;
using VContainer.Unity;

namespace Game.Composition
{
    public static class MobileInstaller
    {
        public static void Install(IContainerBuilder builder)
        {   
            // Entry points
            builder.RegisterEntryPoint<TouchInputHandler>(Lifetime.Scoped).As<IInputHandler>();
        }
    }
}