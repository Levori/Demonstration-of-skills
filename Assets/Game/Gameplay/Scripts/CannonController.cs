using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using UnityEngine;

public class CannonController : MonoBehaviour
{
    private const float RotationSpeed = 180f;

    public enum CannonState
    {
        Wait,
        Shooting,
    }
    
    [SerializeField] private Projectile _projectile;
    [SerializeField] private Transform _pivotGun;
    [SerializeField] private Transform _pointSpawnProjectile;
    [SerializeField, Min(0.01f)] private float _arcHeight = 11.47f;
    [SerializeField, Min(0.01f)] private float _gravityForce;
    
    [Inject] private ISettingsChangeNotifier _notifierSettings;
    [Inject] private IProjectileRegistrar _projectileRegistrar;
    [Inject] private ObjectPool _objectPool;
    
    private readonly LandingPointSelector _landingPointSelector = new();
    private CannonState _cannonState;
    private Transform _pivotScene;
    private float _radiusArea;
    private float _cooldownShoot;

    private bool IsFetchedSettings => _pivotScene != null && _radiusArea > 0f && _cooldownShoot > 0f;
    
    private void Awake()
    {
        _notifierSettings.Observable.OnChanged += OnChangeGameSettings;
    }

    private void Start()
    {
        ActiveWork().Forget();
    }

    private void OnChangeGameSettings(GameSettings settings)
    {
        _pivotScene = settings.PivotScene;
        _radiusArea = settings.RadiusArea;
        _cooldownShoot = settings.CooldownShoot;

        _cannonState = CannonState.Shooting;
    }

    private async UniTaskVoid ActiveWork()
    {
        await UniTask.WaitUntil(() => IsFetchedSettings, cancellationToken: destroyCancellationToken);

        while (_cannonState == CannonState.Shooting)
        {
            await UniTask.WhenAll(
                AimAndShoot(_landingPointSelector.Select(_pivotScene.position, _radiusArea)),
                UniTask.WaitForSeconds(_cooldownShoot, cancellationToken: destroyCancellationToken));
        }
    }

    private async UniTask AimAndShoot(Vector3 target)
    {
        var offset = target - _pivotGun.position;
        var barrelLength = Vector3.Distance(_pivotGun.position, _pointSpawnProjectile.position);
        var horizontalDistance = new Vector2(offset.x, offset.z).magnitude;
        var minimumAimHeight = Mathf.Max(horizontalDistance, barrelLength);
        var fallDistance = Mathf.Max(0f, minimumAimHeight - offset.y) + _arcHeight;
        var flightTime = Mathf.Sqrt(2f * fallDistance / _gravityForce);
        var gravityCorrection = Vector3.up * fallDistance;
        var gravity = Vector3.down * _gravityForce;

        var direction = (offset + gravityCorrection).normalized;
        var rotation = Quaternion.FromToRotation(_pivotGun.up, direction) * _pivotGun.rotation;
        
        while (Quaternion.Angle(_pivotGun.rotation, rotation) > 0.1f)
        {
            _pivotGun.rotation = Quaternion.RotateTowards(_pivotGun.rotation, rotation, RotationSpeed * Time.deltaTime);
            await UniTask.Yield(PlayerLoopTiming.Update, destroyCancellationToken);
        }

        _pivotGun.rotation = rotation;
        var spawnPosition = _pointSpawnProjectile.position;
        var velocity = (target - spawnPosition + gravityCorrection) / flightTime;
        var projectile = _objectPool.GetPool(_projectile, spawnPosition, _pointSpawnProjectile.rotation);
        projectile.Initialize(velocity, gravity, flightTime, target, _projectileRegistrar.RegisterLanded);
    }
    
    private void OnDestroy()
    {
        _notifierSettings.Observable.OnChanged -= OnChangeGameSettings;
    }
}
