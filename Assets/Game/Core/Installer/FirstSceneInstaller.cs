using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using Resolution = Reflex.Enums.Resolution;

public class FirstSceneInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private GameController _gameController;
    
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder
            .RegisterValue(_gameController, new[] { typeof(ISettingsChangeNotifier) })
            .RegisterType(typeof(ObjectPool), Lifetime.Singleton, Resolution.Lazy)
            .RegisterType(typeof(ProjectileRegistry), new[] { typeof(IProjectileRegistrar), typeof(IProjectileCollection) }, Lifetime.Singleton, Resolution.Lazy);
    }
}
