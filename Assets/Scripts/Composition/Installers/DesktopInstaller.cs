using Game.Core.Abstractions;
using Game.Systems;
using VContainer;
using VContainer.Unity;

namespace Game.Composition
{
    public static class DesktopInstaller
    {
        public static void Install(IContainerBuilder builder)
        {   
            // Entry points
            builder.RegisterEntryPoint<KeyboardInputHandler>(Lifetime.Scoped).As<IInputHandler>();
        }
    }
}