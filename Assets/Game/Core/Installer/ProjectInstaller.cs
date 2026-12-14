using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using Resolution = Reflex.Enums.Resolution;

public class ProjectInstaller : MonoBehaviour, IInstaller
{
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder
            .RegisterType(typeof(LevoriInput), Lifetime.Singleton, Resolution.Lazy)
            .OnContainerBuilt += CallbackContainer;
    }

    private void CallbackContainer(Container container)
    {
    }
}
