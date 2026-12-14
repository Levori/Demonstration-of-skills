using System.Collections.Generic;
using Reflex.Attributes;
using UnityEngine;

public class ManagerCollector : MonoBehaviour
{
    [SerializeField] private ProjectileCollector _unitPrefab;
    [SerializeField, Min(1)] private int _unitCount = 3;

    [Inject] private ISettingsChangeNotifier _notifierSettings;
    [Inject] private IProjectileCollection _projectileCollection;
    [Inject] private ObjectPool _objectPool;

    private Transform _center;
    private float _sectorAngle;

    private void Start()
    {
        var settings = _notifierSettings.Observable.Value;
        _center = settings.PivotScene;
        _sectorAngle = 360f / _unitCount;
        var spawnRadius = settings.RadiusArea * 0.5f;

        for (int i = 0; i < _unitCount; i++)
        {
            var angle = (i + 0.5f) * _sectorAngle * Mathf.Deg2Rad;
            var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            var unit = Instantiate(_unitPrefab, _center.position + direction * spawnRadius, Quaternion.LookRotation(direction), transform);
            
            unit.InitializeSector(this, i);
        }
    }

    public IEnumerable<Projectile> GetProjectiles(int sectorIndex)
    {
        foreach (var projectile in _projectileCollection.GetCollectibleProjectiles())
        {
            var offset = projectile.transform.position - _center.position;
            var angle = Mathf.Repeat(Mathf.Atan2(offset.z, offset.x) * Mathf.Rad2Deg, 360f);
            var index = Mathf.Min(Mathf.FloorToInt(angle / _sectorAngle), _unitCount - 1);
            
            if (index == sectorIndex)
                yield return projectile;
        }
    }

    public void OnProjectileCollected(Projectile projectile)
    {
        if (_projectileCollection.TryCollect(projectile))
            _objectPool.SetPool(projectile);
    }
}
