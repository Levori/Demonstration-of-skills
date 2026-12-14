using UnityEngine;
using UtilityAI;

[RequireComponent(typeof(MovementExample))]
public class ProjectileCollector : Brain
{
    private const float PickupDistance = 0.25f;

    private MovementExample _movement;
    private ManagerCollector _controller;
    private Projectile _target;
    private int _sectorIndex;

    public float TargetUtility { get; private set; }

    public void InitializeSector(ManagerCollector controller, int sectorIndex)
    {
        _controller = controller;
        _sectorIndex = sectorIndex;
    }

    protected override void Initialize()
    {
        _movement = GetComponent<MovementExample>();
        Context = new Context(this, _movement);
    }

    protected override void UpdateContext()
    {
        _target = null;
        TargetUtility = 0f;
        var position = transform.position;

        foreach (var projectile in _controller.GetProjectiles(_sectorIndex))
        {
            var distanceSqr = (projectile.transform.position - position).sqrMagnitude;
            var utility = 1f / (1f + distanceSqr);
            if (utility > TargetUtility)
            {
                _target = projectile;
                TargetUtility = utility;
            }
        }
    }

    public void MoveToProjectile()
    {
        var target = _target.transform;
        if ((target.position - transform.position).sqrMagnitude > PickupDistance * PickupDistance)
        {
            _movement.Target = target;
            return;
        }

        _movement.Target = null;
        _controller.OnProjectileCollected(_target);
    }
}
